using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Application.DTOs.Project
{
    /// <summary>
    /// Project returned by the API.
    /// </summary>
    public class ProjectDto
    {
        /// <summary>
        /// Unique project identifier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Project name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Project description.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// UTC timestamp when the project was created.
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// UTC timestamp when the project was last updated.
        /// </summary>
        public DateTimeOffset UpdatedAt { get; set; }

        /// <summary>
        /// Identifier of the user who created the project.
        /// </summary>
        public Guid CreatedById { get; set; }

        /// <summary>
        /// User who created the project.
        /// </summary>
        public UserDto CreatedBy { get; set; } = null!;

        /// <summary>
        /// Users who are members of the project.
        /// </summary>
        public ICollection<UserDto> Members { get; set; } = new List<UserDto>();
    }
}
