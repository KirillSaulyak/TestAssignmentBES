using Microsoft.EntityFrameworkCore;
using TaskTracker.Application.Interfaces.Repositories;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Repositories
{
    public class ProjectRepository(TaskTrackerDbContext dbContext) : IProjectRepository
    {
        public async Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await dbContext.Projects
                .AsNoTracking()
                .Include(project => project.CreatedBy)
                .Include(project => project.Members)
                .OrderBy(project => project.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await dbContext.Projects
                .Include(project => project.CreatedBy)
                .Include(project => project.Members)
                .FirstOrDefaultAsync(project => project.Id == id, cancellationToken);
        }

        public async Task AddAsync(Project project, CancellationToken cancellationToken = default)
        {
            await dbContext.Projects.AddAsync(project, cancellationToken);
        }

        public void Update(Project project)
        {
            dbContext.Projects.Update(project);
        }

        public void Remove(Project project)
        {
            dbContext.Projects.Remove(project);
        }
    }
}
