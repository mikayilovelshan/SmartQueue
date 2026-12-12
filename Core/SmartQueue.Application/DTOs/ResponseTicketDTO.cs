using System;
using System.Collections.Generic;
using System.Text;

namespace SmartQueue.Application.DTOs
{
    public class ResponseTicketDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } 

        public int? Position { get; set; }
    }
}
