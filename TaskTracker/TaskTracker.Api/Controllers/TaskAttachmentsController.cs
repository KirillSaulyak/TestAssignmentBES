using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.TaskAttachment;
using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Api.Controllers
{
    /// <summary>
    /// Manages file attachment metadata on work tasks. Physical file upload is out of scope.
    /// JWT Bearer is part of the API contract; the token is not validated in this assignment.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public class TaskAttachmentsController : ControllerBase
    {
        /// <summary>
        /// Returns all task attachments.
        /// </summary>
        /// <returns>A list of attachments.</returns>
        /// <response code="200">The list of attachments.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<TaskAttachmentDto>), StatusCodes.Status200OK)]
        public ActionResult<IReadOnlyList<TaskAttachmentDto>> GetAll()
        {
            return Ok(new[] { StubAttachment() });
        }

        /// <summary>
        /// Returns an attachment by identifier.
        /// </summary>
        /// <param name="id">Attachment identifier.</param>
        /// <returns>The requested attachment.</returns>
        /// <response code="200">The attachment was found.</response>
        /// <response code="404">The attachment was not found.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(TaskAttachmentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<TaskAttachmentDto> GetById(Guid id)
        {
            return Ok(StubAttachment(id));
        }

        /// <summary>
        /// Returns attachment metadata that belongs to a work task.
        /// </summary>
        /// <param name="workTaskId">Task identifier.</param>
        /// <returns>A list of attachments for the task.</returns>
        /// <response code="200">The list of attachments for the task.</response>
        [HttpGet("by-task/{workTaskId:guid}")]
        [ProducesResponseType(typeof(IReadOnlyList<TaskAttachmentDto>), StatusCodes.Status200OK)]
        public ActionResult<IReadOnlyList<TaskAttachmentDto>> GetByWorkTaskId(Guid workTaskId)
        {
            var attachment = StubAttachment();
            attachment.WorkTaskId = workTaskId;
            return Ok(new[] { attachment });
        }

        /// <summary>
        /// Creates a new attachment metadata record.
        /// </summary>
        /// <param name="dto">Attachment data to create.</param>
        /// <returns>The created attachment.</returns>
        /// <response code="201">The attachment was created.</response>
        /// <response code="400">The request body is invalid.</response>
        [HttpPost]
        [ProducesResponseType(typeof(TaskAttachmentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public ActionResult<TaskAttachmentDto> Create([FromBody] CreateTaskAttachmentDto dto)
        {
            var created = StubAttachment();
            created.WorkTaskId = dto.WorkTaskId;
            created.FileName = dto.FileName;
            created.ContentType = dto.ContentType;
            created.FileSize = dto.FileSize;
            created.UploadedById = dto.UploadedById;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Deletes an attachment.
        /// </summary>
        /// <param name="id">Attachment identifier.</param>
        /// <response code="204">The attachment was deleted.</response>
        /// <response code="404">The attachment was not found.</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public IActionResult Delete(Guid id)
        {
            return NoContent();
        }

        private static TaskAttachmentDto StubAttachment(Guid? id = null)
        {
            var user = new UserDto
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Stub User",
                Email = "stub.user@example.com",
                CreatedAt = DateTimeOffset.UnixEpoch
            };

            return new TaskAttachmentDto
            {
                Id = id ?? Guid.Parse("66666666-6666-6666-6666-666666666666"),
                WorkTaskId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                UploadedById = user.Id,
                FileName = "stub.txt",
                ContentType = "text/plain",
                FileSize = 248_832,
                CreatedAt = DateTimeOffset.UnixEpoch,
                UploadedBy = user
            };
        }
    }
}
