using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.Project
{
    /// <summary>
    /// Payload for creating a project.
    /// </summary>
    public class CreateProjectDto
    {
        /// <summary>
        /// Project name.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Project description.
        /// </summary>
        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Identifiers of users to add as project members.
        /// </summary>
        public ICollection<Guid> MemberIds { get; set; } = new List<Guid>();
    }
}
