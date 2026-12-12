using SmartQueue.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartQueue.Application.Repository
{
    public interface IQueueTicketRepository
    {
        Task AddAsync(QueueTicket ticket, CancellationToken ct);

        Task<QueueTicket?> GetByIdAsync(int id, CancellationToken ct);

        Task<List<QueueTicket>> GetWaitingTicketsAsync(CancellationToken ct);

        Task<QueueTicket?> DequeueNextWaitingAsync(CancellationToken ct);

        Task DeleteAsync(int id, CancellationToken ct);

        Task SaveChangesAsync(CancellationToken ct);
    }
}
