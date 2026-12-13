using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.TaskComment;
using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskCommentsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IReadOnlyList<TaskCommentDto>> GetAll()
        {
            return Ok(new[] { StubComment() });
        }

        [HttpGet("{id:guid}")]
        public ActionResult<TaskCommentDto> GetById(Guid id)
        {
            return Ok(StubComment(id));
        }

        [HttpPost]
        public ActionResult<TaskCommentDto> Create([FromBody] CreateTaskCommentDto dto)
        {
            var created = StubComment();
            created.WorkTaskId = dto.WorkTaskId;
            created.Content = dto.Content;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public ActionResult<TaskCommentDto> Update(Guid id, [FromBody] UpdateTaskCommentDto dto)
        {
            var updated = StubComment(id);
            updated.Content = dto.Content;
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public IActionResult Delete(Guid id)
        {
            return NoContent();
        }

        private static TaskCommentDto StubComment(Guid? id = null)
        {
            var user = new UserDto
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Stub User",
                Email = "stub.user@example.com",
                CreatedAt = DateTimeOffset.UnixEpoch
            };

            return new TaskCommentDto
            {
                Id = id ?? Guid.Parse("55555555-5555-5555-5555-555555555555"),
                WorkTaskId = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                Content = "Stub comment",
                CreatedAt = DateTimeOffset.UnixEpoch,
                UpdatedAt = DateTimeOffset.UnixEpoch,
                CreatedById = user.Id,
                Author = user
            };
        }
    }
}
