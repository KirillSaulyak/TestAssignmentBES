using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.WorkTask
{
    /// <summary>
    /// Payload for updating a work task.
    /// </summary>
    public class UpdateWorkTaskDto
    {
        /// <summary>
        /// Identifier of the task status.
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
        /// Identifiers of users assigned to the task after the update.
        /// </summary>
        public ICollection<Guid> AssigneeIds { get; set; } = new List<Guid>();
    }
}
