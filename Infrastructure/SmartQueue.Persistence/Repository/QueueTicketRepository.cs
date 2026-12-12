using Microsoft.EntityFrameworkCore;
using SmartQueue.Application.Repository;
using SmartQueue.Domain.Entity;
using SmartQueue.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace SmartQueue.Persistence.Repository
{
    public class QueueTicketRepository(SmartQueueDbContext _context) : IQueueTicketRepository
    {
        public async Task AddAsync(QueueTicket ticket, CancellationToken ct)
        {
            await _context.QueueTickets.AddAsync(ticket, ct);
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var ticket = await _context.QueueTickets
            .FirstOrDefaultAsync(x => x.Id == id, ct);

            if (ticket is not null)
            {
                _context.QueueTickets.Remove(ticket);
            }
        }

        public async Task<QueueTicket?> DequeueNextWaitingAsync(CancellationToken ct)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);

            try
            {
                var nextTicket = await _context.QueueTickets
                    .FromSqlRaw(@"
                SELECT TOP 1 *
                FROM QueueTickets WITH (UPDLOCK, ROWLOCK, READPAST)
                WHERE Status = {0}
                ORDER BY CreatedAt ASC, Id ASC",
                        (int)Status.waiting)
                    .FirstOrDefaultAsync(ct);

                if (nextTicket is null)
                {
                    await transaction.CommitAsync(ct);
                    return null;
                }

                nextTicket.MarkAsServing();

                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                return nextTicket;
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        
        }

        public async Task<QueueTicket?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.QueueTickets
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, ct);
        }

        public async Task<List<QueueTicket>> GetWaitingTicketsAsync(CancellationToken ct)
        {
            return await _context.QueueTickets
                .AsNoTracking()
                .Where(x => x.Status == Domain.Enum.Status.waiting)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task SaveChangesAsync(CancellationToken ct)
        {
            await _context.SaveChangesAsync(ct);
        }


    }
}
