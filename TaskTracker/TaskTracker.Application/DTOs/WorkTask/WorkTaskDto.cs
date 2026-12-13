using TaskTracker.Application.DTOs.TaskAttachment;
using TaskTracker.Application.DTOs.TaskComment;
using TaskTracker.Application.DTOs.User;
using TaskTracker.Application.DTOs.WorkTaskStatus;

namespace TaskTracker.Application.DTOs.WorkTask
{
    public class WorkTaskDto
    {
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public Guid StatusId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTimeOffset DueDate { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
        public Guid CreatedById { get; set; }
        public WorkTaskStatusDto Status { get; set; } = null!;
        public UserDto CreatedBy { get; set; } = null!;
        public ICollection<UserDto> Assignees { get; set; } = new List<UserDto>();
        public ICollection<TaskCommentDto> Comments { get; set; } = new List<TaskCommentDto>();
        public ICollection<TaskAttachmentDto> Attachments { get; set; } = new List<TaskAttachmentDto>();
    }
}
