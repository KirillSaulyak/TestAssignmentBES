using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces.Repositories
{
    public interface IProjectRepository
    {
        Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(Project project, CancellationToken cancellationToken = default);
        void Update(Project project);
        void Remove(Project project);
    }
}
