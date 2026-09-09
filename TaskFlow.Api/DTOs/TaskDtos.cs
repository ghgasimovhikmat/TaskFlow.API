using TaskFlow.Api.Models;

namespace TaskFlow.Api.DTOs
{
    public class TaskDtos
    {
        public record CreateTaskRequest(
            string Title,
            string? Description,
            TaskPriority Priority,
            DateTime? DueDate,
            int? AssigneeId);

        public record UpdateTaskRequest(
            string Title,
            string? Description,
            TaskState Status,
            TaskPriority Priority,
            DateTime? DueDate,
            int? AssigneeId);

        public record TaskResponse(
            int Id,
            string Title,
            string? Description,
            TaskState Status,
            TaskPriority Priority,
            DateTime? DueDate,
            int ProjectId,
            int? AssigneeId,
            string? AssigneeName,
            DateTime CreatedAt);
    }
}