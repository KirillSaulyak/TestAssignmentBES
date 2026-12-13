using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.Project;
using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IReadOnlyList<ProjectDto>> GetAll()
        {
            return Ok(new[] { StubProject() });
        }

        [HttpGet("{id:guid}")]
        public ActionResult<ProjectDto> GetById(Guid id)
        {
            return Ok(StubProject(id));
        }

        [HttpPost]
        public ActionResult<ProjectDto> Create([FromBody] CreateProjectDto dto)
        {
            var created = StubProject();
            created.Name = dto.Name;
            created.Description = dto.Description;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public ActionResult<ProjectDto> Update(Guid id, [FromBody] UpdateProjectDto dto)
        {
            var updated = StubProject(id);
            updated.Name = dto.Name;
            updated.Description = dto.Description;
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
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
