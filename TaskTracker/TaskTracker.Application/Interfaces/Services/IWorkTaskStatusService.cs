using TaskTracker.Application.DTOs.WorkTaskStatus;

namespace TaskTracker.Application.Interfaces.Services
{
    public interface IWorkTaskStatusService
    {
        Task<IReadOnlyList<WorkTaskStatusDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<WorkTaskStatusDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<WorkTaskStatusDto> CreateAsync(CreateWorkTaskStatusDto dto, CancellationToken cancellationToken = default);
        Task<WorkTaskStatusDto> UpdateAsync(Guid id, UpdateWorkTaskStatusDto dto, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
