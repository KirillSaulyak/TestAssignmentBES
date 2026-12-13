using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.WorkTaskStatus;

namespace TaskTracker.Api.Controllers
{
    /// <summary>
    /// Manages work task statuses.
    /// JWT Bearer is part of the API contract; the token is not validated in this assignment.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public class WorkTaskStatusesController : ControllerBase
    {
        /// <summary>
        /// Returns all task statuses.
        /// </summary>
        /// <returns>A list of task statuses.</returns>
        /// <response code="200">The list of task statuses.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<WorkTaskStatusDto>), StatusCodes.Status200OK)]
        public ActionResult<IReadOnlyList<WorkTaskStatusDto>> GetAll()
        {
            return Ok(new[] { StubStatus() });
        }

        /// <summary>
        /// Returns a task status by identifier.
        /// </summary>
        /// <param name="id">Status identifier.</param>
        /// <returns>The requested status.</returns>
        /// <response code="200">The status was found.</response>
        /// <response code="404">The status was not found.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(WorkTaskStatusDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<WorkTaskStatusDto> GetById(Guid id)
        {
            return Ok(StubStatus(id));
        }

        /// <summary>
        /// Creates a new task status.
        /// </summary>
        /// <param name="dto">Status data to create.</param>
        /// <returns>The created status.</returns>
        /// <response code="201">The status was created.</response>
        /// <response code="400">The request body is invalid.</response>
        [HttpPost]
        [ProducesResponseType(typeof(WorkTaskStatusDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public ActionResult<WorkTaskStatusDto> Create([FromBody] CreateWorkTaskStatusDto dto)
        {
            var created = StubStatus();
            created.Name = dto.Name;
            created.Description = dto.Description;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Updates an existing task status.
        /// </summary>
        /// <param name="id">Status identifier.</param>
        /// <param name="dto">Updated status data.</param>
        /// <returns>The updated status.</returns>
        /// <response code="200">The status was updated.</response>
        /// <response code="400">The request body is invalid.</response>
        /// <response code="404">The status was not found.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(WorkTaskStatusDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<WorkTaskStatusDto> Update(Guid id, [FromBody] UpdateWorkTaskStatusDto dto)
        {
            var updated = StubStatus(id);
            updated.Name = dto.Name;
            updated.Description = dto.Description;
            return Ok(updated);
        }

        /// <summary>
        /// Deletes a task status.
        /// </summary>
        /// <param name="id">Status identifier.</param>
        /// <response code="204">The status was deleted.</response>
        /// <response code="404">The status was not found.</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public IActionResult Delete(Guid id)
        {
            return NoContent();
        }

        private static WorkTaskStatusDto StubStatus(Guid? id = null) => new()
        {
            Id = id ?? Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Name = "To Do",
            Description = "Stub status"
        };
    }
}
