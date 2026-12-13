using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Application.DTOs.Project
{
    public class ProjectDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
        public Guid CreatedById { get; set; }
        public UserDto CreatedBy { get; set; } = null!;
        public ICollection<UserDto> Members { get; set; } = new List<UserDto>();
    }
}
