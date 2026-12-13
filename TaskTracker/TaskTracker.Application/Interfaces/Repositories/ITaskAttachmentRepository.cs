using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces.Repositories
{
    public interface ITaskAttachmentRepository
    {
        Task<IReadOnlyList<TaskAttachment>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<TaskAttachment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TaskAttachment>> GetByWorkTaskIdAsync(Guid workTaskId, CancellationToken cancellationToken = default);
        Task AddAsync(TaskAttachment attachment, CancellationToken cancellationToken = default);
        void Remove(TaskAttachment attachment);
    }
}
