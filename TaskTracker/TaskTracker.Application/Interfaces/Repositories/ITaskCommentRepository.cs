using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces.Repositories
{
    public interface ITaskCommentRepository
    {
        Task<IReadOnlyList<TaskComment>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<TaskComment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TaskComment>> GetByWorkTaskIdAsync(Guid workTaskId, CancellationToken cancellationToken = default);
        Task AddAsync(TaskComment comment, CancellationToken cancellationToken = default);
        void Update(TaskComment comment);
        void Remove(TaskComment comment);
    }
}
