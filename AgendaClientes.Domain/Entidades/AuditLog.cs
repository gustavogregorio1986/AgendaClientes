using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaClientes.Domain.Entidades
{
    public sealed class AuditLog
    {
        public int Id { get; set; } // ou long se o volume de logs for muito alto
        public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string Action { get; set; } = default!;
        public string EntityName { get; set; } = default!;
        public string EntityId { get; set; } = default!; // continua string para aceitar int, Guid ou chave composta
        public string? OldValuesJson { get; set; }
        public string? NewValuesJson { get; set; }
        public string? CorrelationId { get; set; }
    }
}
