using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Application.DTOs.TaskAttachment
{
    /// <summary>
    /// Task attachment returned by the API.
    /// </summary>
    public class TaskAttachmentDto
    {
        /// <summary>
        /// Unique attachment identifier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Identifier of the work task this attachment belongs to.
        /// </summary>
        public Guid WorkTaskId { get; set; }

        /// <summary>
        /// Identifier of the user who uploaded the attachment.
        /// </summary>
        public Guid UploadedById { get; set; }

        /// <summary>
        /// Original file name.
        /// </summary>
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// MIME type of the file.
        /// </summary>
        public string ContentType { get; set; } = string.Empty;

        /// <summary>
        /// File size in bytes.
        /// </summary>
        public long FileSize { get; set; }

        /// <summary>
        /// UTC timestamp when the attachment was created.
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; }

        /// <summary>
        /// User who uploaded the attachment.
        /// </summary>
        public UserDto UploadedBy { get; set; } = null!;
    }
}
