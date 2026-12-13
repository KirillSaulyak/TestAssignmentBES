using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.TaskComment
{
    /// <summary>
    /// Payload for updating a task comment.
    /// </summary>
    public class UpdateTaskCommentDto
    {
        /// <summary>
        /// Comment text.
        /// </summary>
        [Required]
        [MaxLength(5000)]
        public string Content { get; set; } = string.Empty;
    }
}
