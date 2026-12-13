using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.WorkTaskStatus
{
    public class CreateWorkTaskStatusDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
