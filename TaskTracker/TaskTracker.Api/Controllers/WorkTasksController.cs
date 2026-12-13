using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.User;
using TaskTracker.Application.DTOs.WorkTask;
using TaskTracker.Application.DTOs.WorkTaskStatus;

namespace TaskTracker.Api.Controllers
{
    /// <summary>
    /// Manages work tasks.
    /// JWT Bearer is part of the API contract; the token is not validated in this assignment.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public class WorkTasksController : ControllerBase
    {
        /// <summary>
        /// Returns all work tasks.
        /// </summary>
        /// <returns>A list of work tasks.</returns>
        /// <response code="200">The list of work tasks.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<WorkTaskDto>), StatusCodes.Status200OK)]
        public ActionResult<IReadOnlyList<WorkTaskDto>> GetAll()
        {
            return Ok(new[] { StubTask() });
        }

        /// <summary>
        /// Returns a work task by identifier.
        /// </summary>
        /// <param name="id">Task identifier.</param>
        /// <returns>The requested work task.</returns>
        /// <response code="200">The task was found.</response>
        /// <response code="404">The task was not found.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(WorkTaskDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<WorkTaskDto> GetById(Guid id)
        {
            return Ok(StubTask(id));
        }

        /// <summary>
        /// Returns work tasks that belong to a project.
        /// </summary>
        /// <param name="projectId">Project identifier.</param>
        /// <returns>A list of work tasks in the project.</returns>
        /// <response code="200">The list of work tasks for the project.</response>
        [HttpGet("by-project/{projectId:guid}")]
        [ProducesResponseType(typeof(IReadOnlyList<WorkTaskDto>), StatusCodes.Status200OK)]
        public ActionResult<IReadOnlyList<WorkTaskDto>> GetByProjectId(Guid projectId)
        {
            var task = StubTask();
            task.ProjectId = projectId;
            return Ok(new[] { task });
        }

        /// <summary>
        /// Creates a new work task.
        /// </summary>
        /// <param name="dto">Task data to create.</param>
        /// <returns>The created work task.</returns>
        /// <response code="201">The task was created.</response>
        /// <response code="400">The request body is invalid.</response>
        [HttpPost]
        [ProducesResponseType(typeof(WorkTaskDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public ActionResult<WorkTaskDto> Create([FromBody] CreateWorkTaskDto dto)
        {
            var created = StubTask();
            created.ProjectId = dto.ProjectId;
            created.StatusId = dto.StatusId;
            created.Title = dto.Title;
            created.Description = dto.Description;
            created.DueDate = dto.DueDate;
            created.CreatedById = dto.CreatedById;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Updates an existing work task.
        /// </summary>
        /// <param name="id">Task identifier.</param>
        /// <param name="dto">Updated task data.</param>
        /// <returns>The updated work task.</returns>
        /// <response code="200">The task was updated.</response>
        /// <response code="400">The request body is invalid.</response>
        /// <response code="404">The task was not found.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(WorkTaskDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<WorkTaskDto> Update(Guid id, [FromBody] UpdateWorkTaskDto dto)
        {
            var updated = StubTask(id);
            updated.StatusId = dto.StatusId;
            updated.Title = dto.Title;
            updated.Description = dto.Description;
            updated.DueDate = dto.DueDate;
            return Ok(updated);
        }

        /// <summary>
        /// Deletes a work task.
        /// </summary>
        /// <param name="id">Task identifier.</param>
        /// <response code="204">The task was deleted.</response>
        /// <response code="404">The task was not found.</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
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
