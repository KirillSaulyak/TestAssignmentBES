using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.Project
{
    /// <summary>
    /// Payload for updating a project.
    /// </summary>
    public class UpdateProjectDto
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
        /// Identifiers of users who should be project members after the update.
        /// </summary>
        public ICollection<Guid> MemberIds { get; set; } = new List<Guid>();
    }
}
