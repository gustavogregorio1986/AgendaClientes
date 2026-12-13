using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgendaClientes.Data.Migrations
{
    public partial class CraiarTablesBloqueio : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BloqueiosAgendaData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Data = table.Column<DateTime>(type: "date", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DiaInteiro = table.Column<bool>(type: "bit", nullable: false),
                    HoraInicio = table.Column<TimeSpan>(type: "time", nullable: true),
                    HoraFim = table.Column<TimeSpan>(type: "time", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BloqueiosAgendaData", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConfiguracoesAgendaDia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiaSemana = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AtendeNoDia = table.Column<bool>(type: "bit", nullable: false),
                    HoraAbertura = table.Column<TimeSpan>(type: "time", nullable: false),
                    HoraFechamento = table.Column<TimeSpan>(type: "time", nullable: false),
                    InicioAlmoco = table.Column<TimeSpan>(type: "time", nullable: true),
                    FimAlmoco = table.Column<TimeSpan>(type: "time", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfiguracoesAgendaDia", x => x.Id);
                    table.CheckConstraint("CK_ConfiguracoesAgendaDia_AlmocoValido", "([InicioAlmoco] IS NULL AND [FimAlmoco] IS NULL) OR ([InicioAlmoco] IS NOT NULL AND [FimAlmoco] IS NOT NULL AND [FimAlmoco] > [InicioAlmoco])");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BloqueiosAgendaData_Data",
                table: "BloqueiosAgendaData",
                column: "Data");

            migrationBuilder.CreateIndex(
                name: "IX_ConfiguracoesAgendaDia_DiaSemana",
                table: "ConfiguracoesAgendaDia",
                column: "DiaSemana",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BloqueiosAgendaData");

            migrationBuilder.DropTable(
                name: "ConfiguracoesAgendaDia");
        }
    }
}
