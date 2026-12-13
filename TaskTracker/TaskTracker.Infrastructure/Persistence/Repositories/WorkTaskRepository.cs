using Microsoft.EntityFrameworkCore;
using TaskTracker.Application.Interfaces.Repositories;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Repositories
{
    public class WorkTaskRepository(TaskTrackerDbContext dbContext) : IWorkTaskRepository
    {
        public async Task<IReadOnlyList<WorkTask>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await Query()
                .AsNoTracking()
                .OrderBy(task => task.DueDate)
                .ToListAsync(cancellationToken);
        }

        public async Task<WorkTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Query()
                .FirstOrDefaultAsync(task => task.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyList<WorkTask>> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default)
        {
            return await Query()
                .AsNoTracking()
                .Where(task => task.ProjectId == projectId)
                .OrderBy(task => task.DueDate)
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(WorkTask task, CancellationToken cancellationToken = default)
        {
            await dbContext.WorkTasks.AddAsync(task, cancellationToken);
        }

        public void Update(WorkTask task)
        {
            dbContext.WorkTasks.Update(task);
        }

        public void Remove(WorkTask task)
        {
            dbContext.WorkTasks.Remove(task);
        }

        private IQueryable<WorkTask> Query()
        {
            return dbContext.WorkTasks
                .Include(task => task.Status)
                .Include(task => task.CreatedBy)
                .Include(task => task.Assignees)
                .Include(task => task.Comments)
                    .ThenInclude(comment => comment.Author)
                .Include(task => task.Attachments)
                    .ThenInclude(attachment => attachment.UploadedBy);
        }
    }
}
