using TaskTracker.Application.DTOs.WorkTask;

namespace TaskTracker.Application.Interfaces.Services
{
    public interface IWorkTaskService
    {
        Task<IReadOnlyList<WorkTaskDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<WorkTaskDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<WorkTaskDto>> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default);
        Task<WorkTaskDto> CreateAsync(CreateWorkTaskDto dto, CancellationToken cancellationToken = default);
        Task<WorkTaskDto> UpdateAsync(Guid id, UpdateWorkTaskDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
