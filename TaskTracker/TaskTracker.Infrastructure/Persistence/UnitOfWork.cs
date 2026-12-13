using TaskTracker.Application.Interfaces.Repositories;

namespace TaskTracker.Infrastructure.Persistence
{
    public class UnitOfWork(TaskTrackerDbContext dbContext) : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
