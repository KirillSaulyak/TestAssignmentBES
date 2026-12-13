using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Application.DTOs.TaskAttachment
{
    public class TaskAttachmentDto
    {
        public Guid Id { get; set; }
        public Guid WorkTaskId { get; set; }
        public Guid UploadedById { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public UserDto UploadedBy { get; set; } = null!;
    }
}
