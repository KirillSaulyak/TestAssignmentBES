using Microsoft.EntityFrameworkCore;
using TaskTracker.Application.Interfaces.Repositories;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Repositories
{
    public class UserRepository(TaskTrackerDbContext dbContext) : IUserRepository
    {
        public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await dbContext.Users
                .AsNoTracking()
                .OrderBy(user => user.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await dbContext.Users
                .FirstOrDefaultAsync(user => user.Id == id, cancellationToken);
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await dbContext.Users
                .FirstOrDefaultAsync(user => user.Email == email, cancellationToken);
        }

        public async Task AddAsync(User user, CancellationToken cancellationToken = default)
        {
            await dbContext.Users.AddAsync(user, cancellationToken);
        }

        public void Update(User user)
        {
            dbContext.Users.Update(user);
        }

        public void Remove(User user)
        {
            dbContext.Users.Remove(user);
        }
    }
}
