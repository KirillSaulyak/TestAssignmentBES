namespace TaskTracker.Application.DTOs.User
{
    /// <summary>
    /// User returned by the API.
    /// </summary>
    public class UserDto
    {
        /// <summary>
        /// Unique user identifier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Display name of the user.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Unique email address of the user.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// UTC timestamp when the user was created.
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; }
    }
}
