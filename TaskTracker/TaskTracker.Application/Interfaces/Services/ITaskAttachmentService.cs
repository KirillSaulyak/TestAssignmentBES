using TaskTracker.Application.DTOs.TaskAttachment;

namespace TaskTracker.Application.Interfaces.Services
{
    public interface ITaskAttachmentService
    {
        Task<IReadOnlyList<TaskAttachmentDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<TaskAttachmentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TaskAttachmentDto>> GetByWorkTaskIdAsync(Guid workTaskId, CancellationToken cancellationToken = default);
        Task<TaskAttachmentDto> CreateAsync(CreateTaskAttachmentDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
