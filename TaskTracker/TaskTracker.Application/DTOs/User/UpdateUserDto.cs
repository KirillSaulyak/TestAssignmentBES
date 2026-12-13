using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Application.DTOs.User
{
    /// <summary>
    /// Payload for updating a user.
    /// </summary>
    public class UpdateUserDto
    {
        /// <summary>
        /// Display name of the user.
        /// </summary>
        [Required]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Unique email address of the user.
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
