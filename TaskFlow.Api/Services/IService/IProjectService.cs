using static TaskFlow.Api.DTOs.ProjectDtos;

namespace TaskFlow.Api.Services.IService
{
    public interface IProjectService
    {
        Task<IEnumerable<ProjectResponse>> GetAllAsync(int userId);
        Task<ProjectResponse?> GetByIdAsync(int id, int userId);

        Task<ProjectResponse> CreateAsync(CreateProjectRequest request, int userId);
        Task<bool> UpdateAsync(int id, UpdateProjectRequest request, int userId);
        Task<bool> DeleteAsync(int id, int userId);
    }
}
