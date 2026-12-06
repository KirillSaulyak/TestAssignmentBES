using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Domain.Entities
{
    public class TaskComment
    {
        public Guid Id { get; set; }
        public Guid WorkTaskId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public Guid CreatedById { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }

        public WorkTask Task { get; set; } = null!;
        public User Author { get; set; } = null!;
    }
}
