using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.Models;
using TaskFlow.Api.Services.IService;
using static TaskFlow.Api.DTOs.CommentDtos;

namespace TaskFlow.Api.Services
{
    public class CommentService : ICommentService
    {
        private readonly AppDbContext _db;

        public CommentService(AppDbContext db)
        {
            _db = db;
        }

        // Reading requires owning the project that contains the task —
        // same ownership chain as TaskService: task -> project -> owner.
        public async Task<IEnumerable<CommentResponse>> GetAllAsync(int taskId, int userId)
        {
            return await _db.Comments
                .Include(c => c.User)
                .Where(c => c.TaskItemId == taskId && c.TaskItem.Project.OwnerId == userId)
                .OrderBy(c => c.CreatedAt)
                .Select(c => new CommentResponse(c.Id, c.Content, c.CreatedAt, c.UserId, c.User.Name))
                .ToListAsync();
        }

        public async Task<CommentResponse?> CreateAsync(int taskId, CreateCommentRequest request, int userId)
        {
            // Same rule as TaskService.CreateAsync: the task must exist AND live
            // in a project owned by the caller. UserId comes from the JWT,
            // never from the request body — same principle as no OwnerId / no Status.
            var taskExists = await _db.Tasks
                .AnyAsync(t => t.Id == taskId && t.Project.OwnerId == userId);

            if (!taskExists) return null;

            var comment = new Comment
            {
                Content = request.Content,
                TaskItemId = taskId,
                UserId = userId
            };

            _db.Comments.Add(comment);
            await _db.SaveChangesAsync();

            var userName = await _db.Users
                .Where(u => u.Id == userId)
                .Select(u => u.Name)
                .FirstAsync();

            return new CommentResponse(comment.Id, comment.Content, comment.CreatedAt, userId, userName);
        }

        public async Task<bool> DeleteAsync(int commentId, int userId)
        {
            var comment = await _db.Comments
                .Include(c => c.TaskItem)
                .FirstOrDefaultAsync(c => c.Id == commentId);

            if (comment is null) return false;

            // The real authorization rule: the comment's author can delete it,
            // and so can the owner of the project the task belongs to.
            // Anyone else gets a plain "not found" — we don't reveal the comment exists.
            var isAuthor = comment.UserId == userId;
            var isProjectOwner = comment.TaskItem.Project.OwnerId == userId;

            if (!isAuthor && !isProjectOwner) return false;

            _db.Comments.Remove(comment);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
