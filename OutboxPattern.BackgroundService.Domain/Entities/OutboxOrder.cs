using System;
using System.Collections.Generic;
using System.Text;

namespace OutboxPattern.BackgroundService.Domain.Entities
{
    public class OutboxOrder
    {
        public OutboxOrder()
        {
            Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsFailed { get; set; }
        public string FailedMessage { get; set; } = default!;
        public string SuccessMessage { get; set; } = default!;
        public DateTimeOffset? CreateAt { get; set; }
        public DateTimeOffset? UpdateDate { get; set; }
        public int TryCount { get; set; }
    }
}
