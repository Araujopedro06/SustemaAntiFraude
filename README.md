# Antifraude

Sistema Antifraude em **C# / .NET 8**, estruturado em **DDD Hexagonal (Ports & Adapters)**.

## O que este projeto faz (em linguagem simples)

Imagine que você faz uma compra com seu cartão. Antes de aprovar essa compra, os bancos e empresas de pagamento precisam decidir, em uma fração de segundo, se aquela transação parece legítima ou se pode ser uma fraude (por exemplo, alguém usando seu cartão sem autorização). Esse projeto é um sistema que automatiza essa decisão.

Ele funciona como um "fiscal" que analisa cada transação e aplica um conjunto de regras de suspeita, como:

- **Valor muito acima do normal** para aquele cliente;
- **Muitas transações em pouco tempo** (possível ataque automatizado);
- **Mudança geográfica implausível** (ex.: uma compra em São Paulo e, minutos depois, outra em outro país — fisicamente impossível de viajar tão rápido);
- **Uso de um dispositivo novo**, nunca visto antes para aquele cliente;
- **Horário fora do padrão** de uso daquele cliente.

Cada regra que "dispara" soma pontos a uma nota de risco (o **score**). No final, o sistema toma uma decisão automática:

- **Aprovada** — score baixo, tudo indica que é legítima;
- **Revisão manual** — score intermediário, uma pessoa deveria olhar com mais atenção;
- **Negada** — score alto, forte indício de fraude, transação bloqueada.

Esses limites de pontuação e o peso de cada regra são configuráveis, ou seja, dá para ajustar o quão rígido ou permissivo o sistema é sem precisar mexer no código.

O projeto também guarda um **histórico de comportamento de cada cliente** (o "perfil de risco"), que é o que permite comparar uma nova transação com o que é normal para aquela pessoa especificamente, em vez de aplicar a mesma régua para todo mundo.

## Arquitetura

A solução é dividida em projetos com uma regra de dependência única: **as camadas internas nunca conhecem as externas**.

```
Antifraude.Domain            -> não referencia nada
Antifraude.Application       -> referencia Domain
Antifraude.Infrastructure.*  -> referencia Application + Domain
Antifraude.Api               -> referencia tudo (composition root)
```

### Domain (`src/Antifraude.Domain`)

O núcleo do negócio, sem nenhuma dependência externa.

- **Entidades**: `TransacaoAnalisada` (aggregate root) e `PerfilRisco`.
- **Value Objects**: `ScoreRisco`, `Dispositivo`, `Localizacao` (com cálculo de distância via Haversine), `RegraDisparada`.
- **Domain Events**: `TransacaoSinalizadaComoSuspeitaEvent`, `LimiteDeVelocidadeExcedidoEvent`, `NovoDispositivoDetectadoEvent`.
- **Regras antifraude** (`IRegraAntifraude`): `RegraLimiteValor`, `RegraVelocidadeTransacoes`, `RegraMudancaGeografica`, `RegraNovoDispositivo`, `RegraHorarioAtipico`.
- **Motor de regras** (`MotorDeRegras`/`IMotorDeRegras`): executa todas as regras, soma os pesos das que dispararam e decide (`Aprovada` / `RevisaoManual` / `Negada`) com base em `LimiaresDecisao` (thresholds configuráveis via `appsettings.json`, seção `Regras`; padrão `>=70` negada, `40-69` revisão manual, `<40` aprovada).
- **Portas** (`Portas/`): `IRepositorioTransacao`, `IRepositorioPerfilRisco`, `IMotorDeRegras`, `IVelocityChecker`.

### Application (`src/Antifraude.Application`)

Orquestra os casos de uso usando apenas interfaces do Domain e portas de saída próprias.

- **Casos de uso**: `AnalisarTransacaoUseCase`, `ConsultarHistoricoTransacaoUseCase`, `AtualizarPerfilRiscoUseCase`.
- **Portas de saída**: `IServicoGeolocalizacao`, `IProvedorScoreExterno`, `INotificadorFraude`.
- **DTOs**: requests/responses dos casos de uso.

### Infrastructure

- **`Infrastructure.Persistence`**: EF Core 8 Code First (`AntifraudeDbContext`), mapeamento fluente via `IEntityTypeConfiguration<T>`, repositórios concretos. `Dispositivo`/`Localizacao`/`Score` são mapeados como *owned types*; as coleções de `PerfilRisco` usam o recurso de *primitive collections* (JSON) do EF Core 8.
- **`Infrastructure.Cache`**: `RedisVelocityChecker` (StackExchange.Redis) implementa `IVelocityChecker` usando `INCR` + `EXPIRE` para contar transações em uma janela de tempo.
- **`Infrastructure.ExternalServices`**: `GeolocalizacaoMock` e `ProvedorScoreExternoMock` (clients HTTP via `IHttpClientFactory`, hoje retornando dados fake — prontos para trocar por integrações reais) e `NotificadorFraudeMock` (loga o alerta).

### Api (`src/Antifraude.Api`)

Web API ASP.NET Core 8 com **Controllers** (escolhido em vez de Minimal APIs por já existirem múltiplos endpoints relacionados a dois recursos — transações e perfis de risco — o que se organiza melhor em controllers do que em um único arquivo de mapeamentos). Composition root em `Program.cs`, usando `Microsoft.Extensions.DependencyInjection` nativo.

**Endpoints:**

| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/api/transacoes/analisar` | Analisa uma transação e retorna decisão, score e regras disparadas |
| `GET`  | `/api/transacoes/historico/{clienteId}` | Histórico de transações analisadas de um cliente |
| `POST` | `/api/perfis-risco/{clienteId}/reconstruir` | Reconstrói o perfil de risco a partir do histórico |

### Fluxo hexagonal

```
                         ┌─────────────────────────────┐
                         │           Api                │
                         │  Controllers (adapters IN)    │
                         └───────────────┬──────────────┘
                                         │ chama casos de uso
                         ┌───────────────▼──────────────┐
                         │        Application            │
                         │  UseCases + Portas de saída    │
                         └───────────────┬──────────────┘
                                         │ usa
                         ┌───────────────▼──────────────┐
                         │           Domain               │
                         │  Entidades, VOs, Regras,        │
                         │  MotorDeRegras, Portas (interfaces) │
                         └───────────────┬──────────────┘
                                         │ implementado por (adapters OUT)
        ┌────────────────────────────────┼────────────────────────────────┐
        ▼                                ▼                                ▼
┌───────────────┐              ┌───────────────────┐            ┌─────────────────────┐
│ Infrastructure  │              │ Infrastructure      │            │ Infrastructure        │
│ .Persistence     │              │ .Cache               │            │ .ExternalServices      │
│ (EF Core / SQL)  │              │ (Redis)              │            │ (HTTP mocks)           │
└───────────────┘              └───────────────────┘            └─────────────────────┘
```

## Como rodar

### Pré-requisitos

- .NET SDK 8 (ou superior, com runtime 8.0 instalado)
- SQL Server (ou LocalDB) para persistência
- Redis (para o velocity checker)

### Configuração

Ajuste `src/Antifraude.Api/appsettings.json` (ou `appsettings.Development.json` / variáveis de ambiente) com as connection strings:

```json
{
  "ConnectionStrings": {
    "AntifraudeDb": "Server=(localdb)\\mssqllocaldb;Database=Antifraude;Trusted_Connection=True;TrustServerCertificate=True;",
    "Redis": "localhost:6379"
  }
}
```

Os pesos de cada regra e os thresholds de decisão (`ScoreMinimoNegacao`/`ScoreMinimoRevisaoManual`) são configuráveis via `appsettings.json`, seção `Regras` — veja `OpcoesRegras` em `Antifraude.Api/Configuracao`:

```json
{
  "Regras": {
    "LimiaresDecisao": { "ScoreMinimoNegacao": 70, "ScoreMinimoRevisaoManual": 40 },
    "LimiteValor": { "Peso": 30, "MultiplicadorLimite": 3.0 },
    "VelocidadeTransacoes": { "Peso": 40, "LimiteTransacoes": 5, "JanelaMinutos": 10 },
    "MudancaGeografica": { "Peso": 50, "VelocidadeMaximaPlausivelKmH": 900.0 },
    "NovoDispositivo": { "Peso": 20 },
    "HorarioAtipico": { "Peso": 15, "MinimoAmostrasParaPadrao": 5 }
  }
}
```

### Aplicar as migrations

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --project src/Antifraude.Infrastructure.Persistence --startup-project src/Antifraude.Infrastructure.Persistence
```

### Rodar a Api

```bash
dotnet run --project src/Antifraude.Api
```

A documentação Swagger fica disponível em `/swagger` no ambiente de desenvolvimento.

### Exemplo de chamada

```bash
curl -X POST https://localhost:<porta>/api/transacoes/analisar \
  -H "Content-Type: application/json" \
  -d '{
        "clienteId": "11111111-1111-1111-1111-111111111111",
        "valor": 250.00,
        "moeda": "BRL",
        "dispositivoFingerprint": "fp-abc123",
        "dispositivoIp": "203.0.113.10",
        "dispositivoUserAgent": "Mozilla/5.0",
        "dataHora": null
      }'
```

## Rodar os testes

```bash
dotnet test tests/Antifraude.Tests
```

Os testes (xUnit + Moq) cobrem:

- Cada regra antifraude isoladamente (casos que disparam e que não disparam);
- `MotorDeRegras` somando pesos e aplicando os thresholds de decisão;
- `AnalisarTransacaoUseCase` orquestrando as portas via mocks (perfil novo, notificação em transações suspeitas, resposta com score/regras).
