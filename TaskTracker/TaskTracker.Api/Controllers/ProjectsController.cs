using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.Project;
using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Api.Controllers
{
    /// <summary>
    /// Manages projects and their members.
    /// JWT Bearer is part of the API contract; the token is not validated in this assignment.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public class ProjectsController : ControllerBase
    {
        /// <summary>
        /// Returns all projects.
        /// </summary>
        /// <returns>A list of projects.</returns>
        /// <response code="200">The list of projects.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<ProjectDto>), StatusCodes.Status200OK)]
        public ActionResult<IReadOnlyList<ProjectDto>> GetAll()
        {
            return Ok(new[] { StubProject() });
        }

        /// <summary>
        /// Returns a project by identifier.
        /// </summary>
        /// <param name="id">Project identifier.</param>
        /// <returns>The requested project.</returns>
        /// <response code="200">The project was found.</response>
        /// <response code="404">The project was not found.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<ProjectDto> GetById(Guid id)
        {
            return Ok(StubProject(id));
        }

        /// <summary>
        /// Creates a new project.
        /// </summary>
        /// <param name="dto">Project data to create.</param>
        /// <returns>The created project.</returns>
        /// <response code="201">The project was created.</response>
        /// <response code="400">The request body is invalid.</response>
        [HttpPost]
        [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public ActionResult<ProjectDto> Create([FromBody] CreateProjectDto dto)
        {
            var created = StubProject();
            created.Name = dto.Name;
            created.Description = dto.Description;
            created.CreatedById = dto.CreatedById;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Updates an existing project.
        /// </summary>
        /// <param name="id">Project identifier.</param>
        /// <param name="dto">Updated project data.</param>
        /// <returns>The updated project.</returns>
        /// <response code="200">The project was updated.</response>
        /// <response code="400">The request body is invalid.</response>
        /// <response code="404">The project was not found.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<ProjectDto> Update(Guid id, [FromBody] UpdateProjectDto dto)
        {
            var updated = StubProject(id);
            updated.Name = dto.Name;
            updated.Description = dto.Description;
            return Ok(updated);
        }

        /// <summary>
        /// Deletes a project.
        /// </summary>
        /// <param name="id">Project identifier.</param>
        /// <response code="204">The project was deleted.</response>
        /// <response code="404">The project was not found.</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public IActionResult Delete(Guid id)
        {
            return NoContent();
        }

        private static ProjectDto StubProject(Guid? id = null)
        {
            var user = new UserDto
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Stub User",
                Email = "stub.user@example.com",
                CreatedAt = DateTimeOffset.UnixEpoch
            };

            return new ProjectDto
            {
                Id = id ?? Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Stub Project",
                Description = "Stub project description",
                CreatedAt = DateTimeOffset.UnixEpoch,
                UpdatedAt = DateTimeOffset.UnixEpoch,
                CreatedById = user.Id,
                CreatedBy = user,
                Members = new List<UserDto> { user }
            };
        }
    }
}
