namespace TaskTracker.Domain.Entities
{
    public class WorkTask
    {
        public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public Guid StatusId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTimeOffset DueDate { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
        public Guid CreatedById { get; set; }

        public WorkTaskStatus Status { get; set; } = null!;

        public Project Project { get; set; } = null!;
        public User CreatedBy { get; set; } = null!;
        public ICollection<User> Assignees { get; set; } = new List<User>();
        public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
        public ICollection<TaskAttachment> Attachments { get; set; } = new List<TaskAttachment>();
    }
}
