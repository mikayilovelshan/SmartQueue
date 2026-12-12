using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartQueue.Application.DTOs;
using SmartQueue.Application.Interface;
using SmartQueue.Application.Service;

namespace SmartQueue.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QueueController(IQueueTicketService _queueService) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<ResponseTicketDTO>> Enqueue(
        [FromBody] CreateTicketDTO dto,
        CancellationToken ct)
        {
            var created = await _queueService.EnqueueAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpGet]
        public async Task<ActionResult<List<ResponseTicketDTO>>> GetQueue(CancellationToken ct)
        {
            var tickets = await _queueService.GetQueueAsync(ct);
            return Ok(tickets);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResponseTicketDTO>> GetById(
            [FromRoute] int id,
            CancellationToken ct)
        {
            var ticket = await _queueService.GetPositionAsync(id, ct);
            return Ok(ticket);
        }

        [HttpPost("next")]
        public async Task<ActionResult<ResponseTicketDTO>> CallNext(CancellationToken ct)
        {
            var nextTicket = await _queueService.CallNextAsync(ct);
            return Ok(nextTicket);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int id,
            CancellationToken ct)
        {
            await _queueService.DeleteTicketAsync(id, ct);
            return NoContent();
        }
    }
}
