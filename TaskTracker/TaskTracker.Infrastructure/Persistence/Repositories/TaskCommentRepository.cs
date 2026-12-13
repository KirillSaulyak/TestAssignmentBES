using Microsoft.EntityFrameworkCore;
using TaskTracker.Application.Interfaces.Repositories;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Repositories
{
    public class TaskCommentRepository(TaskTrackerDbContext dbContext) : ITaskCommentRepository
    {
        public async Task<IReadOnlyList<TaskComment>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await Query()
                .AsNoTracking()
                .OrderBy(comment => comment.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<TaskComment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Query()
                .FirstOrDefaultAsync(comment => comment.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyList<TaskComment>> GetByWorkTaskIdAsync(Guid workTaskId, CancellationToken cancellationToken = default)
        {
            return await Query()
                .AsNoTracking()
                .Where(comment => comment.WorkTaskId == workTaskId)
                .OrderBy(comment => comment.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(TaskComment comment, CancellationToken cancellationToken = default)
        {
            await dbContext.TaskComments.AddAsync(comment, cancellationToken);
        }

        public void Update(TaskComment comment)
        {
            dbContext.TaskComments.Update(comment);
        }

        public void Remove(TaskComment comment)
        {
            dbContext.TaskComments.Remove(comment);
        }

        private IQueryable<TaskComment> Query()
        {
            return dbContext.TaskComments.Include(comment => comment.Author);
        }
    }
}
