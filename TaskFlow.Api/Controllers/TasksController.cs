using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Services.IService;
using static TaskFlow.Api.DTOs.TaskDtos;

namespace TaskFlow.Api.Controllers
{
    // /api/projects/5/tasks reads as "the tasks inside project 5".
    [Route("api/projects/{projectId}/tasks")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<IEnumerable<TaskResponse>>>> GetAll(int projectId)
        {
            var tasks = await _taskService.GetAllAsync(projectId, CurrentUserId);
            return Ok(ApiResponse<IEnumerable<TaskResponse>>.Ok(tasks, "Tasks retrieved successfully."));
        }

        [HttpGet("{taskId}")]
        [ProducesResponseType(typeof(ApiResponse<TaskResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<TaskResponse>>> GetById(int projectId, int taskId)
        {
            var task = await _taskService.GetByIdAsync(taskId, CurrentUserId);
            if (task is null || task.ProjectId != projectId)
                return NotFound(ApiResponse<object>.NotFound($"Task with ID {taskId} was not found."));

            return Ok(ApiResponse<TaskResponse>.Ok(task, "Task retrieved successfully."));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<TaskResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<TaskResponse>>> Create(int projectId, CreateTaskRequest request)
        {
            var task = await _taskService.CreateAsync(projectId, request, CurrentUserId);
            if (task is null)
                return NotFound(ApiResponse<object>.NotFound($"Project with ID {projectId} was not found."));

            return CreatedAtAction(nameof(GetById), new { projectId, taskId = task.Id },
                ApiResponse<TaskResponse>.Created(task, "Task created successfully."));
        }

        [HttpPut("{taskId}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> Update(int projectId, int taskId, UpdateTaskRequest request)
        {
            var success = await _taskService.UpdateAsync(taskId, request, CurrentUserId);
            if (!success)
                return NotFound(ApiResponse<object>.NotFound($"Task with ID {taskId} was not found."));

            return Ok(ApiResponse<object>.NoContent("Task updated successfully."));
        }

        [HttpDelete("{taskId}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int projectId, int taskId)
        {
            var success = await _taskService.DeleteAsync(taskId, CurrentUserId);
            if (!success)
                return NotFound(ApiResponse<object>.NotFound($"Task with ID {taskId} was not found."));

            return Ok(ApiResponse<object>.NoContent("Task deleted successfully."));
        }
    }
}
