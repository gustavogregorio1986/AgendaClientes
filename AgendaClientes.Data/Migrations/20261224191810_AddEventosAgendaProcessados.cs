using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgendaClientes.Data.Migrations
{
    public partial class AddEventosAgendaProcessados : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Agendamentos_DataHoraInicio_DataHoraFim_Status",
                table: "Agendamentos");

            migrationBuilder.AlterColumn<string>(
                name: "TipoAtendimento",
                table: "Agendamentos",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120);

            migrationBuilder.CreateTable(
                name: "EventosAgendaProcessados",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AgendamentoId = table.Column<int>(type: "int", nullable: false),
                    TipoEvento = table.Column<int>(type: "int", nullable: false),
                    OcorridoEmUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessadoEmUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MotivoCancelamento = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventosAgendaProcessados", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventosAgendaProcessados_AgendamentoId",
                table: "EventosAgendaProcessados",
                column: "AgendamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_EventosAgendaProcessados_EventoId",
                table: "EventosAgendaProcessados",
                column: "EventoId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventosAgendaProcessados");

            migrationBuilder.AlterColumn<string>(
                name: "TipoAtendimento",
                table: "Agendamentos",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_DataHoraInicio",
                table: "Agendamentos",
                column: "DataHoraInicio",
                unique: true,
                filter: "[Status] <> 4");

            migrationBuilder.CreateIndex(
                name: "IX_Agendamentos_DataHoraInicio_DataHoraFim_Status",
                table: "Agendamentos",
                columns: new[] { "DataHoraInicio", "DataHoraFim", "Status" });
        }
    }
}
