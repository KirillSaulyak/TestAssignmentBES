using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.WorkTask
{
    /// <summary>
    /// Payload for creating a work task.
    /// </summary>
    public class CreateWorkTaskDto
    {
        /// <summary>
        /// Identifier of the project this task belongs to.
        /// </summary>
        [Required]
        public Guid ProjectId { get; set; }

        /// <summary>
        /// Identifier of the initial task status.
        /// </summary>
        [Required]
        public Guid StatusId { get; set; }

        /// <summary>
        /// Task title.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Task description.
        /// </summary>
        [Required]
        [MaxLength(4000)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// UTC due date of the task.
        /// </summary>
        [Required]
        public DateTimeOffset DueDate { get; set; }

        /// <summary>
        /// Identifier of the user who creates the task.
        /// Until JWT is implemented, the client must send this value explicitly.
        /// </summary>
        public Guid CreatedById { get; set; }

        /// <summary>
        /// Identifiers of users assigned to the task.
        /// </summary>
        public ICollection<Guid> AssigneeIds { get; set; } = new List<Guid>();
    }
}
