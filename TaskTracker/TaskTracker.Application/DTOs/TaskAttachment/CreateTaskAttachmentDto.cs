using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.TaskAttachment
{
    public class CreateTaskAttachmentDto
    {
        [Required]
        public Guid WorkTaskId { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string ContentType { get; set; } = string.Empty;

        [Required]
        public long FileSize { get; set; }
    }
}
