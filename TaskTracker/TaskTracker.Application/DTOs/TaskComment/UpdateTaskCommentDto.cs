using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.TaskComment
{
    public class UpdateTaskCommentDto
    {
        [Required]
        [MaxLength(5000)]
        public string Content { get; set; } = string.Empty;
    }
}
