using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Services.IService;
using static TaskFlow.Api.DTOs.ProjectDtos;

namespace TaskFlow.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {


        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProjectResponse>>), StatusCodes.Status200OK)]

        public async Task<ActionResult<ApiResponse<IEnumerable<ProjectResponse>>>> GetAllAsync()
        {
            var projects = await _projectService.GetAllAsync(CurrentUserId);

            return Ok(ApiResponse<IEnumerable<ProjectResponse>>.Ok(projects, "Projects retrieved successfully."));
        }


        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ProjectResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ProjectResponse>>> GetById(int id)
        {
            var project = await _projectService.GetByIdAsync(id, CurrentUserId);
            if (project == null)
            {
                return NotFound(ApiResponse<ProjectResponse>.NotFound($"Project with ID {id} was not found."));
            }
            return Ok(ApiResponse<ProjectResponse>.Ok(project, "Project retrieved successfully."));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ProjectResponse>), StatusCodes.Status201Created)]
        public async Task<ActionResult<ApiResponse<ProjectResponse>>> Create(CreateProjectRequest request)
        {
            var project = await _projectService.CreateAsync(request, CurrentUserId);
            return CreatedAtAction(nameof(GetById), new { id = project.Id }, ApiResponse<ProjectResponse>.Created(project, "Project created successfully."));

        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> Update(int id, UpdateProjectRequest request)
        {
            var success =await _projectService.UpdateAsync(id, request, CurrentUserId);
            if (!success)
                return NotFound(ApiResponse<object>.NotFound($"Project with ID {id} was not found."));

            return Ok(ApiResponse<object>.NoContent("Project updated successfully."));
        }
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            var success = await _projectService.DeleteAsync(id, CurrentUserId);
            if (!success)
                return NotFound(ApiResponse<object>.NotFound($"Project with ID {id} was not found."));

            return Ok(ApiResponse<object>.NoContent("Project deleted successfully."));
        }

    }

}