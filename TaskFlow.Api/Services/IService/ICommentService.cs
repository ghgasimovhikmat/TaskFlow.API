using static TaskFlow.Api.DTOs.CommentDtos;

namespace TaskFlow.Api.Services.IService
{
    public interface ICommentService
    {
        Task<IEnumerable<CommentResponse>> GetAllAsync(int taskId, int userId);
        Task<CommentResponse?> CreateAsync(int taskId, CreateCommentRequest request, int userId);
        Task<bool> DeleteAsync(int commentId, int userId);
    }
}
