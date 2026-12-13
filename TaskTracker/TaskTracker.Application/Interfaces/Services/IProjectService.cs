using TaskTracker.Application.DTOs.Project;

namespace TaskTracker.Application.Interfaces.Services
{
    public interface IProjectService
    {
        Task<IReadOnlyList<ProjectDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ProjectDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<ProjectDto> CreateAsync(CreateProjectDto dto, CancellationToken cancellationToken = default);
        Task<ProjectDto> UpdateAsync(Guid id, UpdateProjectDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
