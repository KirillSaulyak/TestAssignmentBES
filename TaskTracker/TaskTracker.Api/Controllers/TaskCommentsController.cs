using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.TaskComment;
using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Api.Controllers
{
    /// <summary>
    /// Manages comments on work tasks.
    /// JWT Bearer is part of the API contract; the token is not validated in this assignment.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public class TaskCommentsController : ControllerBase
    {
        /// <summary>
        /// Returns all task comments.
        /// </summary>
        /// <returns>A list of comments.</returns>
        /// <response code="200">The list of comments.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<TaskCommentDto>), StatusCodes.Status200OK)]
        public ActionResult<IReadOnlyList<TaskCommentDto>> GetAll()
        {
            return Ok(new[] { StubComment() });
        }

        /// <summary>
        /// Returns a comment by identifier.
        /// </summary>
        /// <param name="id">Comment identifier.</param>
        /// <returns>The requested comment.</returns>
        /// <response code="200">The comment was found.</response>
        /// <response code="404">The comment was not found.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(TaskCommentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<TaskCommentDto> GetById(Guid id)
        {
            return Ok(StubComment(id));
        }

        /// <summary>
        /// Returns comments that belong to a work task.
        /// </summary>
        /// <param name="workTaskId">Task identifier.</param>
        /// <returns>A list of comments for the task.</returns>
        /// <response code="200">The list of comments for the task.</response>
        [HttpGet("by-task/{workTaskId:guid}")]
        [ProducesResponseType(typeof(IReadOnlyList<TaskCommentDto>), StatusCodes.Status200OK)]
        public ActionResult<IReadOnlyList<TaskCommentDto>> GetByWorkTaskId(Guid workTaskId)
        {
            var comment = StubComment();
            comment.WorkTaskId = workTaskId;
            return Ok(new[] { comment });
        }

        /// <summary>
        /// Creates a new comment on a work task.
        /// </summary>
        /// <param name="dto">Comment data to create.</param>
        /// <returns>The created comment.</returns>
        /// <response code="201">The comment was created.</response>
        /// <response code="400">The request body is invalid.</response>
        [HttpPost]
        [ProducesResponseType(typeof(TaskCommentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public ActionResult<TaskCommentDto> Create([FromBody] CreateTaskCommentDto dto)
        {
            var created = StubComment();
            created.WorkTaskId = dto.WorkTaskId;
            created.Content = dto.Content;
            created.CreatedById = dto.CreatedById;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Updates an existing comment.
        /// </summary>
        /// <param name="id">Comment identifier.</param>
        /// <param name="dto">Updated comment data.</param>
        /// <returns>The updated comment.</returns>
        /// <response code="200">The comment was updated.</response>
        /// <response code="400">The request body is invalid.</response>
        /// <response code="404">The comment was not found.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(TaskCommentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<TaskCommentDto> Update(Guid id, [FromBody] UpdateTaskCommentDto dto)
        {
            var updated = StubComment(id);
            updated.Content = dto.Content;
            return Ok(updated);
        }

        /// <summary>
        /// Deletes a comment.
        /// </summary>
        /// <param name="id">Comment identifier.</param>
        /// <response code="204">The comment was deleted.</response>
        /// <response code="404">The comment was not found.</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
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
