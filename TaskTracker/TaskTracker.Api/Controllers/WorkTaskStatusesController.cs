using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.WorkTaskStatus;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkTaskStatusesController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IReadOnlyList<WorkTaskStatusDto>> GetAll()
        {
            return Ok(new[] { StubStatus() });
        }

        [HttpGet("{id:guid}")]
        public ActionResult<WorkTaskStatusDto> GetById(Guid id)
        {
            return Ok(StubStatus(id));
        }

        [HttpPost]
        public ActionResult<WorkTaskStatusDto> Create([FromBody] CreateWorkTaskStatusDto dto)
        {
            var created = StubStatus();
            created.Name = dto.Name;
            created.Description = dto.Description;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public ActionResult<WorkTaskStatusDto> Update(Guid id, [FromBody] UpdateWorkTaskStatusDto dto)
        {
            var updated = StubStatus(id);
            updated.Name = dto.Name;
            updated.Description = dto.Description;
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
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
