using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.TaskAttachment;
using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskAttachmentsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IReadOnlyList<TaskAttachmentDto>> GetAll()
        {
            return Ok(new[] { StubAttachment() });
        }

        [HttpGet("{id:guid}")]
        public ActionResult<TaskAttachmentDto> GetById(Guid id)
        {
            return Ok(StubAttachment(id));
        }

        [HttpPost]
        public ActionResult<TaskAttachmentDto> Create([FromBody] CreateTaskAttachmentDto dto)
        {
            var created = StubAttachment();
            created.WorkTaskId = dto.WorkTaskId;
            created.FileName = dto.FileName;
            created.ContentType = dto.ContentType;
            created.FileSize = dto.FileSize;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpDelete("{id:guid}")]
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
                FileSize = 0,
                CreatedAt = DateTimeOffset.UnixEpoch,
                UploadedBy = user
            };
        }
    }
}
