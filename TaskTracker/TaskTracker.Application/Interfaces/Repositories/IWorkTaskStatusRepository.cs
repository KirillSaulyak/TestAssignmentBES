using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces.Repositories
{
    public interface IWorkTaskStatusRepository
    {
        Task<IReadOnlyList<WorkTaskStatus>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<WorkTaskStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(WorkTaskStatus status, CancellationToken cancellationToken = default);
        void Update(WorkTaskStatus status);
        void Remove(WorkTaskStatus status);
    }
}
