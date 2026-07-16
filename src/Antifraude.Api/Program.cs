using Antifraude.Api.Configuracao;
using Antifraude.Application.UseCases;
using Antifraude.Domain.Portas;
using Antifraude.Domain.Regras;
using Antifraude.Infrastructure.Cache;
using Antifraude.Infrastructure.ExternalServices;
using Antifraude.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuração das regras antifraude (pesos e thresholds), lida de appsettings.json ("Regras").
var opcoesRegras = builder.Configuration.GetSection("Regras").Get<OpcoesRegras>() ?? new OpcoesRegras();

// Domínio: regras antifraude e motor de regras.
builder.Services.AddScoped<IRegraAntifraude>(_ => new RegraLimiteValor(
    peso: opcoesRegras.LimiteValor.Peso,
    multiplicadorLimite: opcoesRegras.LimiteValor.MultiplicadorLimite));
builder.Services.AddScoped<IRegraAntifraude>(sp => new RegraVelocidadeTransacoes(
    sp.GetRequiredService<IVelocityChecker>(),
    limiteTransacoes: opcoesRegras.VelocidadeTransacoes.LimiteTransacoes,
    janela: TimeSpan.FromMinutes(opcoesRegras.VelocidadeTransacoes.JanelaMinutos),
    peso: opcoesRegras.VelocidadeTransacoes.Peso));
builder.Services.AddScoped<IRegraAntifraude>(_ => new RegraMudancaGeografica(
    peso: opcoesRegras.MudancaGeografica.Peso,
    velocidadeMaximaPlausivelKmH: opcoesRegras.MudancaGeografica.VelocidadeMaximaPlausivelKmH));
builder.Services.AddScoped<IRegraAntifraude>(_ => new RegraNovoDispositivo(
    peso: opcoesRegras.NovoDispositivo.Peso));
builder.Services.AddScoped<IRegraAntifraude>(_ => new RegraHorarioAtipico(
    peso: opcoesRegras.HorarioAtipico.Peso,
    minimoAmostrasParaPadrao: opcoesRegras.HorarioAtipico.MinimoAmostrasParaPadrao));
builder.Services.AddSingleton(opcoesRegras.LimiaresDecisao);
builder.Services.AddScoped<IMotorDeRegras, MotorDeRegras>();

// Application: casos de uso.
builder.Services.AddScoped<AnalisarTransacaoUseCase>();
builder.Services.AddScoped<ConsultarHistoricoTransacaoUseCase>();
builder.Services.AddScoped<AtualizarPerfilRiscoUseCase>();

// Infrastructure: adapters concretos das portas de saída.
builder.Services.AdicionarPersistence(builder.Configuration);
builder.Services.AdicionarCache(builder.Configuration);
builder.Services.AdicionarExternalServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
