using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CamarasFrias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CamarasFrias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Funcionarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Matricula = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Cargo = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Funcionarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SalasContraProva",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Tipo = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalasContraProva", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CaixasCamaraFria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    CamaraFriaId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaixasCamaraFria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaixasCamaraFria_CamarasFrias_CamaraFriaId",
                        column: x => x.CamaraFriaId,
                        principalTable: "CamarasFrias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PedidosRetirada",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SolicitanteId = table.Column<int>(type: "integer", nullable: false),
                    FuncionarioQueRetirouId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidosRetirada", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PedidosRetirada_Funcionarios_FuncionarioQueRetirouId",
                        column: x => x.FuncionarioQueRetirouId,
                        principalTable: "Funcionarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PedidosRetirada_Funcionarios_SolicitanteId",
                        column: x => x.SolicitanteId,
                        principalTable: "Funcionarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Prateleiras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Numero = table.Column<int>(type: "integer", nullable: false),
                    SalaContraProvaId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prateleiras", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prateleiras_SalasContraProva_SalaContraProvaId",
                        column: x => x.SalaContraProvaId,
                        principalTable: "SalasContraProva",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CaixasContraProva",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    PrateleiraId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaixasContraProva", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaixasContraProva_Prateleiras_PrateleiraId",
                        column: x => x.PrateleiraId,
                        principalTable: "Prateleiras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Amostras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Lote = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Validade = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Quantidade = table.Column<int>(type: "integer", nullable: false),
                    FuncionarioQueGuardouId = table.Column<int>(type: "integer", nullable: false),
                    TipoAmostra = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    PrateleiraId = table.Column<int>(type: "integer", nullable: true),
                    CaixaContraProvaId = table.Column<int>(type: "integer", nullable: true),
                    CaixaCamaraFriaId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Amostras", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Amostras_CaixasCamaraFria_CaixaCamaraFriaId",
                        column: x => x.CaixaCamaraFriaId,
                        principalTable: "CaixasCamaraFria",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Amostras_CaixasContraProva_CaixaContraProvaId",
                        column: x => x.CaixaContraProvaId,
                        principalTable: "CaixasContraProva",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Amostras_Funcionarios_FuncionarioQueGuardouId",
                        column: x => x.FuncionarioQueGuardouId,
                        principalTable: "Funcionarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Amostras_Prateleiras_PrateleiraId",
                        column: x => x.PrateleiraId,
                        principalTable: "Prateleiras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EtiquetasAnalise",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Brix = table.Column<decimal>(type: "numeric", nullable: false),
                    Ratio = table.Column<decimal>(type: "numeric", nullable: false),
                    Ph = table.Column<decimal>(type: "numeric", nullable: false),
                    Acidez = table.Column<decimal>(type: "numeric", nullable: false),
                    AmostraExtracaoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EtiquetasAnalise", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EtiquetasAnalise_Amostras_AmostraExtracaoId",
                        column: x => x.AmostraExtracaoId,
                        principalTable: "Amostras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PedidoItens",
                columns: table => new
                {
                    PedidoRetiradaId = table.Column<int>(type: "integer", nullable: false),
                    AmostraId = table.Column<int>(type: "integer", nullable: false),
                    Quantidade = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidoItens", x => new { x.PedidoRetiradaId, x.AmostraId });
                    table.ForeignKey(
                        name: "FK_PedidoItens_Amostras_AmostraId",
                        column: x => x.AmostraId,
                        principalTable: "Amostras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PedidoItens_PedidosRetirada_PedidoRetiradaId",
                        column: x => x.PedidoRetiradaId,
                        principalTable: "PedidosRetirada",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Amostras_CaixaCamaraFriaId",
                table: "Amostras",
                column: "CaixaCamaraFriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Amostras_CaixaContraProvaId",
                table: "Amostras",
                column: "CaixaContraProvaId");

            migrationBuilder.CreateIndex(
                name: "IX_Amostras_FuncionarioQueGuardouId",
                table: "Amostras",
                column: "FuncionarioQueGuardouId");

            migrationBuilder.CreateIndex(
                name: "IX_Amostras_PrateleiraId",
                table: "Amostras",
                column: "PrateleiraId");

            migrationBuilder.CreateIndex(
                name: "IX_CaixasCamaraFria_CamaraFriaId",
                table: "CaixasCamaraFria",
                column: "CamaraFriaId");

            migrationBuilder.CreateIndex(
                name: "IX_CaixasContraProva_PrateleiraId",
                table: "CaixasContraProva",
                column: "PrateleiraId");

            migrationBuilder.CreateIndex(
                name: "IX_EtiquetasAnalise_AmostraExtracaoId",
                table: "EtiquetasAnalise",
                column: "AmostraExtracaoId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Funcionarios_Email",
                table: "Funcionarios",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Funcionarios_Matricula",
                table: "Funcionarios",
                column: "Matricula",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PedidoItens_AmostraId",
                table: "PedidoItens",
                column: "AmostraId");

            migrationBuilder.CreateIndex(
                name: "IX_PedidosRetirada_FuncionarioQueRetirouId",
                table: "PedidosRetirada",
                column: "FuncionarioQueRetirouId");

            migrationBuilder.CreateIndex(
                name: "IX_PedidosRetirada_SolicitanteId",
                table: "PedidosRetirada",
                column: "SolicitanteId");

            migrationBuilder.CreateIndex(
                name: "IX_Prateleiras_SalaContraProvaId",
                table: "Prateleiras",
                column: "SalaContraProvaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EtiquetasAnalise");

            migrationBuilder.DropTable(
                name: "PedidoItens");

            migrationBuilder.DropTable(
                name: "Amostras");

            migrationBuilder.DropTable(
                name: "PedidosRetirada");

            migrationBuilder.DropTable(
                name: "CaixasCamaraFria");

            migrationBuilder.DropTable(
                name: "CaixasContraProva");

            migrationBuilder.DropTable(
                name: "Funcionarios");

            migrationBuilder.DropTable(
                name: "CamarasFrias");

            migrationBuilder.DropTable(
                name: "Prateleiras");

            migrationBuilder.DropTable(
                name: "SalasContraProva");
        }
    }
}
