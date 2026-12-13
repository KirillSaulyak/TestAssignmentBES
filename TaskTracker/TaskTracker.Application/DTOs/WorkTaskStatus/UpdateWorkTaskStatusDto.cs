using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.WorkTaskStatus
{
    /// <summary>
    /// Payload for updating a work task status.
    /// </summary>
    public class UpdateWorkTaskStatusDto
    {
        /// <summary>
        /// Status name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Optional status description.
        /// </summary>
        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
