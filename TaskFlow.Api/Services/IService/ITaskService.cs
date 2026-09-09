using static TaskFlow.Api.DTOs.TaskDtos;

namespace TaskFlow.Api.Services.IService
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskResponse>> GetAllAsync(int projectId, int userId);
        Task<TaskResponse?> GetByIdAsync(int taskId, int userId);
        Task<TaskResponse?> CreateAsync(int projectId, CreateTaskRequest request, int userId);
        Task<bool> UpdateAsync(int taskId, UpdateTaskRequest request, int userId);
        Task<bool> DeleteAsync(int taskId, int userId);
    }
}
