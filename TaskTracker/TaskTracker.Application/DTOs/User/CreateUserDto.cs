using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.User
{
    /// <summary>
    /// Payload for creating a user.
    /// </summary>
    public class CreateUserDto
    {
        /// <summary>
        /// Display name of the user.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Unique email address of the user.
        /// </summary>
        [Required]
        [EmailAddress]
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;
    }
}
