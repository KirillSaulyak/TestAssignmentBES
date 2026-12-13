using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Application.DTOs.TaskComment
{
    /// <summary>
    /// Task comment returned by the API.
    /// </summary>
    public class TaskCommentDto
    {
        /// <summary>
        /// Unique comment identifier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Identifier of the work task this comment belongs to.
        /// </summary>
        public Guid WorkTaskId { get; set; }

        /// <summary>
        /// Comment text.
        /// </summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// UTC timestamp when the comment was created.
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// UTC timestamp when the comment was last updated.
        /// </summary>
        public DateTimeOffset UpdatedAt { get; set; }

        /// <summary>
        /// Identifier of the user who wrote the comment.
        /// </summary>
        public Guid CreatedById { get; set; }

        /// <summary>
        /// User who wrote the comment.
        /// </summary>
        public UserDto Author { get; set; } = null!;
    }
}
