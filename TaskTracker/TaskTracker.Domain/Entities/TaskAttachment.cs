using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Domain.Entities
{
    public class TaskAttachment
    {
        public Guid Id { get; set; }
        public Guid WorkTaskId { get; set; }
        public Guid UploadedById { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

        public WorkTask Task { get; set; } = null!;
        public User UploadedBy { get; set; } = null!;
    }
}
