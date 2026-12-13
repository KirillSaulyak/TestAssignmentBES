using TaskTracker.Application.DTOs.TaskComment;

namespace TaskTracker.Application.Interfaces.Services
{
    public interface ITaskCommentService
    {
        Task<IReadOnlyList<TaskCommentDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<TaskCommentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TaskCommentDto>> GetByWorkTaskIdAsync(Guid workTaskId, CancellationToken cancellationToken = default);
        Task<TaskCommentDto> CreateAsync(CreateTaskCommentDto dto, CancellationToken cancellationToken = default);
        Task<TaskCommentDto> UpdateAsync(Guid id, UpdateTaskCommentDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
