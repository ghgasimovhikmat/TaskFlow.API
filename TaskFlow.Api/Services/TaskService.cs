using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.Models;
using TaskFlow.Api.Services.IService;
using static TaskFlow.Api.DTOs.TaskDtos;

namespace TaskFlow.Api.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _db;

        public TaskService(AppDbContext db)
        {
            _db = db;
        }

        // Every method verifies the task lives in a project owned by userId —
        // same ownership rule as ProjectService, just one join deeper.
        public async Task<IEnumerable<TaskResponse>> GetAllAsync(int projectId, int userId)
        {
            return await _db.Tasks
                .Include(t => t.Assignee)
                .Where(t => t.ProjectId == projectId && t.Project.OwnerId == userId)
                .OrderBy(t => t.DueDate ?? DateTime.MaxValue)
                .Select(t => ToResponse(t))
                .ToListAsync();
        }

        public async Task<TaskResponse?> GetByIdAsync(int taskId, int userId)
        {
            var task = await FindOwnedTaskAsync(taskId, userId);
            return task is null ? null : ToResponse(task);
        }

        public async Task<TaskResponse?> CreateAsync(int projectId, CreateTaskRequest request, int userId)
        {
            // ProjectId comes from the URL, not the body — and the project must be
            // owned by the caller, exactly like ProjectService's ownership checks.
            var projectExists = await _db.Projects
                .AnyAsync(p => p.Id == projectId && p.OwnerId == userId);

            if (!projectExists) return null;

            var task = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                Priority = request.Priority,
                DueDate = request.DueDate,
                AssigneeId = request.AssigneeId,
                ProjectId = projectId
                // Status stays TaskState.Todo — the entity's own default, never client-supplied
            };

            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();

            var assigneeName = await _db.Users
                .Where(u => u.Id == request.AssigneeId)
                .Select(u => u.Name)
                .FirstOrDefaultAsync();

            return new TaskResponse(task.Id, task.Title, task.Description, task.Status,
                task.Priority, task.DueDate, task.ProjectId, task.AssigneeId, assigneeName, task.CreatedAt);
        }

        public async Task<bool> UpdateAsync(int taskId, UpdateTaskRequest request, int userId)
        {
            var task = await FindOwnedTaskAsync(taskId, userId);
            if (task is null) return false;

            // request.Status is TaskState — the fix you just made is what makes
            // this line compile (TaskItem -> TaskState).
            task.Title = request.Title;
            task.Description = request.Description;
            task.Status = request.Status;
            task.Priority = request.Priority;
            task.DueDate = request.DueDate;
            task.AssigneeId = request.AssigneeId;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int taskId, int userId)
        {
            var task = await FindOwnedTaskAsync(taskId, userId);
            if (task is null) return false;

            _db.Tasks.Remove(task);
            await _db.SaveChangesAsync();
            return true;
        }

        private async Task<TaskItem?> FindOwnedTaskAsync(int taskId, int userId)
        {
            return await _db.Tasks
                .Include(t => t.Assignee)
                .FirstOrDefaultAsync(t => t.Id == taskId && t.Project.OwnerId == userId);
        }

        private static TaskResponse ToResponse(TaskItem t) =>
            new(t.Id, t.Title, t.Description, t.Status, t.Priority, t.DueDate,
                t.ProjectId, t.AssigneeId, t.Assignee?.Name, t.CreatedAt);
    }
}
