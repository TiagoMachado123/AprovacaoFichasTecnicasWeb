using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AprovacaoFichasTecnicasWeb.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarPrimaveraFalso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Artigo",
                columns: table => new
                {
                    Artigo = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodBarras = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UnidadeBase = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstadoPrimavera = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artigo", x => x.Artigo);
                });

            migrationBuilder.CreateTable(
                name: "GPR_ArtigoComponentes",
                columns: table => new
                {
                    IDComponente = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Artigo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IDOperacao = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Componente = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Consumo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ConsumoPor = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GPR_ArtigoComponentes", x => x.IDComponente);
                });

            migrationBuilder.CreateTable(
                name: "GPR_ArtigoOperacoes",
                columns: table => new
                {
                    IDOperacao = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Artigo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Alternativa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Operacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OperacaoProducao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TempoOperacao = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GPR_ArtigoOperacoes", x => x.IDOperacao);
                });

            migrationBuilder.InsertData(
                table: "Artigo",
                columns: new[] { "Artigo", "CodBarras", "Descricao", "EstadoPrimavera", "UnidadeBase" },
                values: new object[,]
                {
                    { "MESA-001", "123456789", "Mesa de Jantar Carvalho", 1, "UN" },
                    { "PARAF-8MM", "444555666", "Parafuso 8mm", 0, "CX" },
                    { "PERNA-MET", "111222333", "Perna Metálica Preta", 0, "UN" },
                    { "TAB-CARV", "987654321", "Tábua de Carvalho 2m", 0, "UN" },
                    { "VERNIZ-IN", "777888999", "Verniz Incolor", 0, "LT" }
                });

            migrationBuilder.InsertData(
                table: "GPR_ArtigoComponentes",
                columns: new[] { "IDComponente", "Artigo", "Componente", "Consumo", "ConsumoPor", "IDOperacao" },
                values: new object[,]
                {
                    { new Guid("1b044733-5e8b-4f08-92d7-2e7b60e3f5fa"), "MESA-001", "PARAF-8MM", 0.2m, 1.0m, new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("46097fa6-386c-4612-be27-753f373cccd3"), "MESA-001", "VERNIZ-IN", 0.5m, 1.0m, new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("5e712144-320b-4a2c-b651-9b9adf1d14e5"), "MESA-001", "TAB-CARV", 1.0m, 1.0m, new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("fa4fbda1-a263-4b69-aa48-433486451384"), "MESA-001", "PERNA-MET", 4.0m, 1.0m, new Guid("22222222-2222-2222-2222-222222222222") }
                });

            migrationBuilder.InsertData(
                table: "GPR_ArtigoOperacoes",
                columns: new[] { "IDOperacao", "Alternativa", "Artigo", "Descricao", "Operacao", "OperacaoProducao", "TempoOperacao" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Principal", "MESA-001", "Cortar e envernizar o tampo", "OP01", "Corte", 1.5m },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Principal", "MESA-001", "Aparafusar pernas ao tampo", "OP02", "Montagem", 0.5m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Artigo");

            migrationBuilder.DropTable(
                name: "GPR_ArtigoComponentes");

            migrationBuilder.DropTable(
                name: "GPR_ArtigoOperacoes");
        }
    }
}
