namespace TaskTracker.Application.DTOs.WorkTaskStatus
{
    /// <summary>
    /// Work task status returned by the API.
    /// </summary>
    public class WorkTaskStatusDto
    {
        /// <summary>
        /// Unique status identifier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Status name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Optional status description.
        /// </summary>
        public string? Description { get; set; }
    }
}
