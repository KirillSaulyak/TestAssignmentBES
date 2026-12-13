using TaskTracker.Application.DTOs.TaskAttachment;
using TaskTracker.Application.DTOs.TaskComment;
using TaskTracker.Application.DTOs.User;
using TaskTracker.Application.DTOs.WorkTaskStatus;

namespace TaskTracker.Application.DTOs.WorkTask
{
    /// <summary>
    /// Work task returned by the API.
    /// </summary>
    public class WorkTaskDto
    {
        /// <summary>
        /// Unique task identifier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Identifier of the project this task belongs to.
        /// </summary>
        public Guid ProjectId { get; set; }

        /// <summary>
        /// Identifier of the current task status.
        /// </summary>
        public Guid StatusId { get; set; }

        /// <summary>
        /// Task title.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Task description.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// UTC due date of the task.
        /// </summary>
        public DateTimeOffset DueDate { get; set; }

        /// <summary>
        /// UTC timestamp when the task was created.
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// UTC timestamp when the task was last updated.
        /// </summary>
        public DateTimeOffset UpdatedAt { get; set; }

        /// <summary>
        /// Identifier of the user who created the task.
        /// </summary>
        public Guid CreatedById { get; set; }

        /// <summary>
        /// Current task status.
        /// </summary>
        public WorkTaskStatusDto Status { get; set; } = null!;

        /// <summary>
        /// User who created the task.
        /// </summary>
        public UserDto CreatedBy { get; set; } = null!;

        /// <summary>
        /// Users assigned to the task.
        /// </summary>
        public ICollection<UserDto> Assignees { get; set; } = new List<UserDto>();

        /// <summary>
        /// Comments on the task.
        /// </summary>
        public ICollection<TaskCommentDto> Comments { get; set; } = new List<TaskCommentDto>();

        /// <summary>
        /// Attachments of the task.
        /// </summary>
        public ICollection<TaskAttachmentDto> Attachments { get; set; } = new List<TaskAttachmentDto>();
    }
}
