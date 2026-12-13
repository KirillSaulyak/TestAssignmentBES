using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.Project
{
    public class UpdateProjectDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        public ICollection<Guid> MemberIds { get; set; } = new List<Guid>();
    }
}
