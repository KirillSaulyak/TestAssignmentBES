using Microsoft.EntityFrameworkCore;
using TaskTracker.Application.Interfaces.Repositories;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Repositories
{
    public class WorkTaskStatusRepository(TaskTrackerDbContext dbContext) : IWorkTaskStatusRepository
    {
        public async Task<IReadOnlyList<WorkTaskStatus>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await dbContext.WorkTaskStatuses
                .AsNoTracking()
                .OrderBy(status => status.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<WorkTaskStatus?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await dbContext.WorkTaskStatuses
                .FirstOrDefaultAsync(status => status.Id == id, cancellationToken);
        }

        public async Task AddAsync(WorkTaskStatus status, CancellationToken cancellationToken = default)
        {
            await dbContext.WorkTaskStatuses.AddAsync(status, cancellationToken);
        }

        public void Update(WorkTaskStatus status)
        {
            dbContext.WorkTaskStatuses.Update(status);
        }

        public void Remove(WorkTaskStatus status)
        {
            dbContext.WorkTaskStatuses.Remove(status);
        }
    }
}
