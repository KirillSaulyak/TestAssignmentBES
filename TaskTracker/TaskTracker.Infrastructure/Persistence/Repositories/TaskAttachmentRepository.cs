using Microsoft.EntityFrameworkCore;
using TaskTracker.Application.Interfaces.Repositories;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Repositories
{
    public class TaskAttachmentRepository(TaskTrackerDbContext dbContext) : ITaskAttachmentRepository
    {
        public async Task<IReadOnlyList<TaskAttachment>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await Query()
                .AsNoTracking()
                .OrderBy(attachment => attachment.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<TaskAttachment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Query()
                .FirstOrDefaultAsync(attachment => attachment.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyList<TaskAttachment>> GetByWorkTaskIdAsync(Guid workTaskId, CancellationToken cancellationToken = default)
        {
            return await Query()
                .AsNoTracking()
                .Where(attachment => attachment.WorkTaskId == workTaskId)
                .OrderBy(attachment => attachment.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(TaskAttachment attachment, CancellationToken cancellationToken = default)
        {
            await dbContext.TaskAttachments.AddAsync(attachment, cancellationToken);
        }

        public void Remove(TaskAttachment attachment)
        {
            dbContext.TaskAttachments.Remove(attachment);
        }

        private IQueryable<TaskAttachment> Query()
        {
            return dbContext.TaskAttachments.Include(attachment => attachment.UploadedBy);
        }
    }
}
