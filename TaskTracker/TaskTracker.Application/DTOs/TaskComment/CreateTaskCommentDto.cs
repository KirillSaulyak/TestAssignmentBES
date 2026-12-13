using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.TaskComment
{
    public class CreateTaskCommentDto
    {
        [Required]
        public Guid WorkTaskId { get; set; }

        [Required]
        [MaxLength(5000)]
        public string Content { get; set; } = string.Empty;
    }
}
