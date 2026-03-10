using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AprovacaoFichasTecnicasWeb.Migrations
{
    /// <inheritdoc />
    public partial class FakeData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Artigo",
                columns: new[] { "Artigo", "CodBarras", "Descricao", "EstadoPrimavera", "UnidadeBase" },
                values: new object[,]
                {
                    { "ARMARIO-002", "333000001", "Armário de 3 Portas Branco", 1, "UN" },
                    { "CADEIRA-001", "222000001", "Cadeira de Escritório Ergonómica", 1, "UN" },
                    { "CALHA-CORR", "333000004", "Calha Corrediça 45cm", 0, "UN" },
                    { "DOBRAD-IN", "333000003", "Dobradiça Interna 35mm", 0, "CX" },
                    { "ESPUMA-50", "222000003", "Espuma de Alta Densidade 50mm", 0, "UN" },
                    { "ESTRUT-ALU", "222000004", "Estrutura Alumínio Cromado", 0, "UN" },
                    { "PAI-MDF18", "333000002", "Painel MDF 18mm Branco", 0, "UN" },
                    { "PARAF-5MM", "222000005", "Parafuso 5mm", 0, "CX" },
                    { "PUXADOR-C", "333000005", "Puxador Cromado", 0, "UN" },
                    { "TECIDO-AZ", "222000002", "Tecido Azul Respirável", 0, "MT" }
                });

            migrationBuilder.InsertData(
                table: "GPR_ArtigoComponentes",
                columns: new[] { "IDComponente", "Artigo", "Componente", "Consumo", "ConsumoPor", "IDOperacao" },
                values: new object[,]
                {
                    { new Guid("bbbb0001-0000-0000-0000-000000000001"), "CADEIRA-001", "TECIDO-AZ", 1.5m, 1.0m, new Guid("aaaa0001-0000-0000-0000-000000000001") },
                    { new Guid("bbbb0001-0000-0000-0000-000000000002"), "CADEIRA-001", "ESPUMA-50", 1.0m, 1.0m, new Guid("aaaa0001-0000-0000-0000-000000000001") },
                    { new Guid("bbbb0001-0000-0000-0000-000000000003"), "CADEIRA-001", "ESTRUT-ALU", 1.0m, 1.0m, new Guid("aaaa0001-0000-0000-0000-000000000002") },
                    { new Guid("bbbb0001-0000-0000-0000-000000000004"), "CADEIRA-001", "PARAF-5MM", 0.3m, 1.0m, new Guid("aaaa0001-0000-0000-0000-000000000002") },
                    { new Guid("dddd0001-0000-0000-0000-000000000001"), "ARMARIO-002", "PAI-MDF18", 6.0m, 1.0m, new Guid("cccc0001-0000-0000-0000-000000000001") },
                    { new Guid("dddd0001-0000-0000-0000-000000000002"), "ARMARIO-002", "DOBRAD-IN", 0.6m, 1.0m, new Guid("cccc0001-0000-0000-0000-000000000002") },
                    { new Guid("dddd0001-0000-0000-0000-000000000003"), "ARMARIO-002", "CALHA-CORR", 3.0m, 1.0m, new Guid("cccc0001-0000-0000-0000-000000000002") },
                    { new Guid("dddd0001-0000-0000-0000-000000000004"), "ARMARIO-002", "PUXADOR-C", 3.0m, 1.0m, new Guid("cccc0001-0000-0000-0000-000000000002") }
                });

            migrationBuilder.InsertData(
                table: "GPR_ArtigoOperacoes",
                columns: new[] { "IDOperacao", "Alternativa", "Artigo", "Descricao", "Operacao", "OperacaoProducao", "TempoOperacao" },
                values: new object[,]
                {
                    { new Guid("aaaa0001-0000-0000-0000-000000000001"), "Principal", "CADEIRA-001", "Cortar e coser tecido com espuma", "OP01", "Estofagem", 2.0m },
                    { new Guid("aaaa0001-0000-0000-0000-000000000002"), "Principal", "CADEIRA-001", "Montar estrutura e fixar estofamento", "OP02", "Montagem", 1.0m },
                    { new Guid("cccc0001-0000-0000-0000-000000000001"), "Principal", "ARMARIO-002", "Cortar painéis MDF em medida", "OP01", "Corte CNC", 1.5m },
                    { new Guid("cccc0001-0000-0000-0000-000000000002"), "Principal", "ARMARIO-002", "Montar corpo, portas e acessórios", "OP02", "Assemblagem", 2.5m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Artigo",
                keyColumn: "Artigo",
                keyValue: "ARMARIO-002");

            migrationBuilder.DeleteData(
                table: "Artigo",
                keyColumn: "Artigo",
                keyValue: "CADEIRA-001");

            migrationBuilder.DeleteData(
                table: "Artigo",
                keyColumn: "Artigo",
                keyValue: "CALHA-CORR");

            migrationBuilder.DeleteData(
                table: "Artigo",
                keyColumn: "Artigo",
                keyValue: "DOBRAD-IN");

            migrationBuilder.DeleteData(
                table: "Artigo",
                keyColumn: "Artigo",
                keyValue: "ESPUMA-50");

            migrationBuilder.DeleteData(
                table: "Artigo",
                keyColumn: "Artigo",
                keyValue: "ESTRUT-ALU");

            migrationBuilder.DeleteData(
                table: "Artigo",
                keyColumn: "Artigo",
                keyValue: "PAI-MDF18");

            migrationBuilder.DeleteData(
                table: "Artigo",
                keyColumn: "Artigo",
                keyValue: "PARAF-5MM");

            migrationBuilder.DeleteData(
                table: "Artigo",
                keyColumn: "Artigo",
                keyValue: "PUXADOR-C");

            migrationBuilder.DeleteData(
                table: "Artigo",
                keyColumn: "Artigo",
                keyValue: "TECIDO-AZ");

            migrationBuilder.DeleteData(
                table: "GPR_ArtigoComponentes",
                keyColumn: "IDComponente",
                keyValue: new Guid("bbbb0001-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "GPR_ArtigoComponentes",
                keyColumn: "IDComponente",
                keyValue: new Guid("bbbb0001-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "GPR_ArtigoComponentes",
                keyColumn: "IDComponente",
                keyValue: new Guid("bbbb0001-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "GPR_ArtigoComponentes",
                keyColumn: "IDComponente",
                keyValue: new Guid("bbbb0001-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "GPR_ArtigoComponentes",
                keyColumn: "IDComponente",
                keyValue: new Guid("dddd0001-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "GPR_ArtigoComponentes",
                keyColumn: "IDComponente",
                keyValue: new Guid("dddd0001-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "GPR_ArtigoComponentes",
                keyColumn: "IDComponente",
                keyValue: new Guid("dddd0001-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "GPR_ArtigoComponentes",
                keyColumn: "IDComponente",
                keyValue: new Guid("dddd0001-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "GPR_ArtigoOperacoes",
                keyColumn: "IDOperacao",
                keyValue: new Guid("aaaa0001-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "GPR_ArtigoOperacoes",
                keyColumn: "IDOperacao",
                keyValue: new Guid("aaaa0001-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "GPR_ArtigoOperacoes",
                keyColumn: "IDOperacao",
                keyValue: new Guid("cccc0001-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "GPR_ArtigoOperacoes",
                keyColumn: "IDOperacao",
                keyValue: new Guid("cccc0001-0000-0000-0000-000000000002"));
        }
    }
}
