using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.TaskComment
{
    /// <summary>
    /// Payload for creating a task comment.
    /// </summary>
    public class CreateTaskCommentDto
    {
        /// <summary>
        /// Identifier of the work task this comment belongs to.
        /// </summary>
        [Required]
        public Guid WorkTaskId { get; set; }

        /// <summary>
        /// Comment text.
        /// </summary>
        [Required]
        [MaxLength(5000)]
        public string Content { get; set; } = string.Empty;
    }
}
