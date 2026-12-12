using SmartQueue.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartQueue.Application.Interface
{
    public interface IQueueTicketService
    {
       
        
            Task<ResponseTicketDTO> EnqueueAsync(CreateTicketDTO dto, CancellationToken ct);

            Task<List<ResponseTicketDTO>> GetQueueAsync(CancellationToken ct);

            Task<ResponseTicketDTO> GetPositionAsync(int id, CancellationToken ct);

            Task<ResponseTicketDTO> CallNextAsync(CancellationToken ct);

            Task DeleteTicketAsync(int id, CancellationToken ct);
        
    }
}
