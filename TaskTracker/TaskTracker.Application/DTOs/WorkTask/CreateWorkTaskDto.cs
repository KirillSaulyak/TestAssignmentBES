using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.WorkTask
{
    public class CreateWorkTaskDto
    {
        [Required]
        public Guid ProjectId { get; set; }

        [Required]
        public Guid StatusId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(4000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTimeOffset DueDate { get; set; }

        public ICollection<Guid> AssigneeIds { get; set; } = new List<Guid>();
    }
}
