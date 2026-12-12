using SmartQueue.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartQueue.Domain.Entity
{
    public class QueueTicket
    {
        public QueueTicket(int id, string customerName, Status status, DateTime createdAt)
        {
            Id = id;
            CustomerName = customerName;
            Status = status;
            CreatedAt = createdAt;
        }
        public int Id { get; private set; }

        public string CustomerName { get; private set; } = string.Empty;

        public Status Status { get; private set; } = Status.waiting;

        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        public void MarkAsServing()
        {
            if (Status != Status.waiting)
                throw new InvalidOperationException("Yalnız gözləyən (Waiting) bilet çağırıla bilər.");

            Status = Status.serving;
        }
    }
}
