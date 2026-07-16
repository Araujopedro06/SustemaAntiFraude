using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Antifraude.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MigracaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PerfisRisco",
                columns: table => new
                {
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ValorMedioTransacoes = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UltimaLatitude = table.Column<double>(type: "float", nullable: true),
                    UltimaLongitude = table.Column<double>(type: "float", nullable: true),
                    UltimoPais = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    UltimaTransacaoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DispositivosConhecidos = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaisesUsuais = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HorariosUsuais = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerfisRisco", x => x.ClienteId);
                });

            migrationBuilder.CreateTable(
                name: "Transacoes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClienteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Moeda = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    DispositivoFingerprint = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DispositivoIp = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    DispositivoUserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    Pais = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    DataHora = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: true),
                    Decisao = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transacoes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransacaoRegrasDisparadas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tipo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Peso = table.Column<int>(type: "int", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TransacaoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransacaoRegrasDisparadas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransacaoRegrasDisparadas_Transacoes_TransacaoId",
                        column: x => x.TransacaoId,
                        principalTable: "Transacoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransacaoRegrasDisparadas_TransacaoId",
                table: "TransacaoRegrasDisparadas",
                column: "TransacaoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PerfisRisco");

            migrationBuilder.DropTable(
                name: "TransacaoRegrasDisparadas");

            migrationBuilder.DropTable(
                name: "Transacoes");
        }
    }
}
