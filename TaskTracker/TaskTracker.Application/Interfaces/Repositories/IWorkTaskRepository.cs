using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces.Repositories
{
    public interface IWorkTaskRepository
    {
        Task<IReadOnlyList<WorkTask>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<WorkTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<WorkTask>> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default);
        Task AddAsync(WorkTask task, CancellationToken cancellationToken = default);
        void Update(WorkTask task);
        void Remove(WorkTask task);
    }
}
