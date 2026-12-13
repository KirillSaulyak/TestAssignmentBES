namespace TaskTracker.Application.DTOs.WorkTaskStatus
{
    public class WorkTaskStatusDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
