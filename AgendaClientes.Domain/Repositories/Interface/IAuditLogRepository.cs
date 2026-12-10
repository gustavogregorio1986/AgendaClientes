using AgendaClientes.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgendaClientes.Domain.Repositories.Interface
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog log, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<AuditLog>> GetByEntityAsync(
            string entityName,
            string entityId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<AuditLog>> GetByUserAsync(
            string userId,
            int take = 50,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<AuditLog>> GetAllAsync(int take = 100, CancellationToken cancellationToken = default);
    }
}
