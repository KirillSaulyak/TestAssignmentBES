using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.User;

namespace TaskTracker.Api.Controllers
{
    /// <summary>
    /// Manages application users.
    /// JWT Bearer is part of the API contract; the token is not validated in this assignment.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public class UsersController : ControllerBase
    {
        /// <summary>
        /// Returns all users.
        /// </summary>
        /// <returns>A list of users.</returns>
        /// <response code="200">The list of users.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<UserDto>), StatusCodes.Status200OK)]
        public ActionResult<IReadOnlyList<UserDto>> GetAll()
        {
            return Ok(new[] { StubUser() });
        }

        /// <summary>
        /// Returns a user by identifier.
        /// </summary>
        /// <param name="id">User identifier.</param>
        /// <returns>The requested user.</returns>
        /// <response code="200">The user was found.</response>
        /// <response code="404">The user was not found.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<UserDto> GetById(Guid id)
        {
            return Ok(StubUser(id));
        }

        /// <summary>
        /// Creates a new user.
        /// </summary>
        /// <param name="dto">User data to create.</param>
        /// <returns>The created user.</returns>
        /// <response code="201">The user was created.</response>
        /// <response code="400">The request body is invalid.</response>
        [HttpPost]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public ActionResult<UserDto> Create([FromBody] CreateUserDto dto)
        {
            var created = StubUser();
            created.Name = dto.Name;
            created.Email = dto.Email;
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Updates an existing user.
        /// </summary>
        /// <param name="id">User identifier.</param>
        /// <param name="dto">Updated user data.</param>
        /// <returns>The updated user.</returns>
        /// <response code="200">The user was updated.</response>
        /// <response code="400">The request body is invalid.</response>
        /// <response code="404">The user was not found.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public ActionResult<UserDto> Update(Guid id, [FromBody] UpdateUserDto dto)
        {
            var updated = StubUser(id);
            updated.Name = dto.Name;
            updated.Email = dto.Email;
            return Ok(updated);
        }

        /// <summary>
        /// Deletes a user.
        /// </summary>
        /// <param name="id">User identifier.</param>
        /// <response code="204">The user was deleted.</response>
        /// <response code="404">The user was not found.</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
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
