using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.TaskAttachment
{
    /// <summary>
    /// Payload for creating task attachment metadata.
    /// </summary>
    public class CreateTaskAttachmentDto
    {
        /// <summary>
        /// Identifier of the work task this attachment belongs to.
        /// </summary>
        [Required]
        public Guid WorkTaskId { get; set; }

        /// <summary>
        /// Original file name.
        /// </summary>
        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// MIME type of the file.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string ContentType { get; set; } = string.Empty;

        /// <summary>
        /// File size in bytes.
        /// </summary>
        [Required]
        public long FileSize { get; set; }
    }
}
