using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.User;
using TaskTracker.Application.DTOs.WorkTask;
using TaskTracker.Application.DTOs.WorkTaskStatus;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkTasksController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IReadOnlyList<WorkTaskDto>> GetAll()
        {
            return Ok(new[] { StubTask() });
        }

        [HttpGet("{id:guid}")]
        public ActionResult<WorkTaskDto> GetById(Guid id)
        {
            return Ok(StubTask(id));
        }

        [HttpGet("by-project/{projectId:guid}")]
        public ActionResult<IReadOnlyList<WorkTaskDto>> GetByProjectId(Guid projectId)
        {
            var task = StubTask();
            task.ProjectId = projectId;
            return Ok(new[] { task });
        }

        [HttpPost]
        public ActionResult<WorkTaskDto> Create([FromBody] CreateWorkTaskDto dto)
        {
            var created = StubTask();
            created.ProjectId = dto.ProjectId;
            created.StatusId = dto.StatusId;
            created.Title = dto.Title;
            created.Description = dto.Description;
            created.DueDate = dto.DueDate;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public ActionResult<WorkTaskDto> Update(Guid id, [FromBody] UpdateWorkTaskDto dto)
        {
            var updated = StubTask(id);
            updated.StatusId = dto.StatusId;
            updated.Title = dto.Title;
            updated.Description = dto.Description;
            updated.DueDate = dto.DueDate;
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public IActionResult Delete(Guid id)
        {
            return NoContent();
        }

        private static WorkTaskDto StubTask(Guid? id = null)
        {
            var user = new UserDto
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Stub User",
                Email = "stub.user@example.com",
                CreatedAt = DateTimeOffset.UnixEpoch
            };

            var status = new WorkTaskStatusDto
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "To Do",
                Description = "Stub status"
            };

            return new WorkTaskDto
            {
                Id = id ?? Guid.Parse("44444444-4444-4444-4444-444444444444"),
                ProjectId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                StatusId = status.Id,
                Title = "Stub Task",
                Description = "Stub task description",
                DueDate = DateTimeOffset.UnixEpoch,
                CreatedAt = DateTimeOffset.UnixEpoch,
                UpdatedAt = DateTimeOffset.UnixEpoch,
                CreatedById = user.Id,
                Status = status,
                CreatedBy = user,
                Assignees = new List<UserDto> { user }
            };
        }
    }
}
