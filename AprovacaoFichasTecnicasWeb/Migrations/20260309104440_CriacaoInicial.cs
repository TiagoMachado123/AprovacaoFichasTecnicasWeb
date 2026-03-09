using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AprovacaoFichasTecnicasWeb.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FichasTecnicasWeb",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArtigoPrincipal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescricaoArtigo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Alternativa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstadoWeb = table.Column<int>(type: "int", nullable: false),
                    NotasGerais = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataImportacao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FichasTecnicasWeb", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Utilizadores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Perfil = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OperacoesPermitidas = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilizadores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LinhasAprovacaoWeb",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FichaTecnicaWebId = table.Column<int>(type: "int", nullable: false),
                    Operacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Componente = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescricaoComponente = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantidade = table.Column<double>(type: "float", nullable: false),
                    Unidade = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstadoAprovacao = table.Column<int>(type: "int", nullable: false),
                    JustificacaoRejeicao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UtilizadorAprovacao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataHoraAprovacao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinhasAprovacaoWeb", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LinhasAprovacaoWeb_FichasTecnicasWeb_FichaTecnicaWebId",
                        column: x => x.FichaTecnicaWebId,
                        principalTable: "FichasTecnicasWeb",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LinhasAprovacaoWeb_FichaTecnicaWebId",
                table: "LinhasAprovacaoWeb",
                column: "FichaTecnicaWebId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LinhasAprovacaoWeb");

            migrationBuilder.DropTable(
                name: "Utilizadores");

            migrationBuilder.DropTable(
                name: "FichasTecnicasWeb");
        }
    }
}
