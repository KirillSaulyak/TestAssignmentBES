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
        /// File size in bytes. Must be greater than or equal to 0.
        /// </summary>
        [Required]
        [Range(0, long.MaxValue)]
        public long FileSize { get; set; }

        /// <summary>
        /// Identifier of the user who uploads the file.
        /// Until JWT is implemented, the client must send this value explicitly.
        /// After JWT is added, this value is expected to come from the token.
        /// </summary>
        public Guid UploadedById { get; set; }
    }
}
