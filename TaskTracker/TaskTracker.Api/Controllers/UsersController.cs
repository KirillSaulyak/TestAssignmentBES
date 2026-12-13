using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IReadOnlyList<UserDto>> GetAll()
        {
            return Ok(new[] { StubUser() });
        }

        [HttpGet("{id:guid}")]
        public ActionResult<UserDto> GetById(Guid id)
        {
            return Ok(StubUser(id));
        }

        [HttpPost]
        public ActionResult<UserDto> Create([FromBody] CreateUserDto dto)
        {
            var created = StubUser();
            created.Name = dto.Name;
            created.Email = dto.Email;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public ActionResult<UserDto> Update(Guid id, [FromBody] UpdateUserDto dto)
        {
            var updated = StubUser(id);
            updated.Name = dto.Name;
            updated.Email = dto.Email;
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        public IActionResult Delete(Guid id)
        {
            return NoContent();
        }

        private static UserDto StubUser(Guid? id = null) => new()
        {
            Id = id ?? Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Stub User",
            Email = "stub.user@example.com",
            CreatedAt = DateTimeOffset.UnixEpoch
        };
    }
}
