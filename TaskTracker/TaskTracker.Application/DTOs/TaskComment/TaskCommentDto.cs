using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Application.DTOs.TaskComment
{
    public class TaskCommentDto
    {
        public Guid Id { get; set; }
        public Guid WorkTaskId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
        public Guid CreatedById { get; set; }
        public UserDto Author { get; set; } = null!;
    }
}
