using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Services.IService;
using static TaskFlow.Api.DTOs.CommentDtos;

namespace TaskFlow.Api.Controllers
{
    // Nested under tasks: a comment never exists without a task.
    [Route("api/tasks/{taskId}/comments")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<CommentResponse>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<IEnumerable<CommentResponse>>>> GetAll(int taskId)
        {
            var comments = await _commentService.GetAllAsync(taskId, CurrentUserId);
            return Ok(ApiResponse<IEnumerable<CommentResponse>>.Ok(comments, "Comments retrieved successfully."));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CommentResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CommentResponse>>> Create(int taskId, CreateCommentRequest request)
        {
            var comment = await _commentService.CreateAsync(taskId, request, CurrentUserId);
            if (comment is null)
                return NotFound(ApiResponse<object>.NotFound($"Task with ID {taskId} was not found."));

            return StatusCode(201, ApiResponse<CommentResponse>.Created(comment, "Comment added successfully."));
        }

        [HttpDelete("{commentId}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int taskId, int commentId)
        {
            var success = await _commentService.DeleteAsync(commentId, CurrentUserId);
            if (!success)
                return NotFound(ApiResponse<object>.NotFound($"Comment with ID {commentId} was not found."));

            return Ok(ApiResponse<object>.NoContent("Comment deleted successfully."));
        }
    }
}
