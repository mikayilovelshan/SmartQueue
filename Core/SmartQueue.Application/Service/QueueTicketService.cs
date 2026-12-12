using SmartQueue.Application.DTOs;
using SmartQueue.Application.Interface;
using SmartQueue.Application.Repository;
using SmartQueue.Domain.Entity;
using SmartQueue.Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartQueue.Application.Service
{
    public class QueueTicketService(IQueueTicketRepository _repository) : IQueueTicketService
    {
        public async Task<ResponseTicketDTO> CallNextAsync(CancellationToken ct)
        {
            var nextTicket = await _repository.DequeueNextWaitingAsync(ct);
            if (nextTicket is null)
            {
                throw new KeyNotFoundException("Növbədə gözləyən müştəri yoxdur.");
            }

            return MapToResponseDto(nextTicket, position: null);
        }

        public async Task DeleteTicketAsync(int id, CancellationToken ct)
        {
            var ticket = await _repository.GetByIdAsync(id, ct);
            if (ticket is null)
            {
                throw new KeyNotFoundException($"Silinəcək bilet tapılmadı (Id: {id}).");
            }

            await _repository.DeleteAsync(id, ct);
            await _repository.SaveChangesAsync(ct);
        }

        public async Task<ResponseTicketDTO> EnqueueAsync(CreateTicketDTO dto, CancellationToken ct)
        {
            var ticket = new QueueTicket(0, dto.Name, Status.waiting, DateTime.UtcNow);

            await _repository.AddAsync(ticket, ct);
            await _repository.SaveChangesAsync(ct);

            var waitingTickets = await _repository.GetWaitingTicketsAsync(ct);
            var index = waitingTickets.FindIndex(t => t.Id == ticket.Id);
            int? position = index >= 0 ? index + 1 : null;

            return MapToResponseDto(ticket, position);
        }

        public async Task<ResponseTicketDTO> GetPositionAsync(int id, CancellationToken ct)
        {
            var ticket = await _repository.GetByIdAsync(id, ct);
            if (ticket is null)
            {
                throw new KeyNotFoundException($"Bilet tapılmadı (Id: {id}).");
            }

            int? position = null;
            if (ticket.Status == Status.waiting)
            {
                var waitingTickets = await _repository.GetWaitingTicketsAsync(ct);
                var index = waitingTickets.FindIndex(x => x.Id == ticket.Id);
                position = index >= 0 ? index + 1 : null;
            }

            return MapToResponseDto(ticket, position);
        }

        public async Task<List<ResponseTicketDTO>> GetQueueAsync(CancellationToken ct)
        {
            var waitingTickets = await _repository.GetWaitingTicketsAsync(ct);

            var result = new List<ResponseTicketDTO>(waitingTickets.Count);
            for (int i = 0; i < waitingTickets.Count; i++)
            {
                result.Add(MapToResponseDto(waitingTickets[i], i + 1));
            }

            return result;
        }

        private static ResponseTicketDTO MapToResponseDto(QueueTicket ticket, int? position)
        {
            return new ResponseTicketDTO
            {
                Id = ticket.Id,
                Name = ticket.CustomerName,
                Status = ticket.Status.ToString(),
                CreatedAt = ticket.CreatedAt,
                Position = position
            };
        }
    }
}
