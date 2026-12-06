using System;
using System.Collections.Generic;
using System.Text;

namespace TaskTracker.Domain.Entities
{
    public class Project
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset UpdatedAt { get; set; }
        public Guid CreatedById { get; set; }

        public User CreatedBy { get; set; } = null!;
        public ICollection<User> Members { get; set; } = new List<User>();
        public ICollection<WorkTask> Tasks { get; set; } = new List<WorkTask>();
    }
}
