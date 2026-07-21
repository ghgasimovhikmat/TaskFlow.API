namespace TaskFlow.Api.DTOs
{
    public class CommentDtos
    {
        public record CreateCommentRequest(string Content);

        public record CommentResponse(int Id, string Content, DateTime CreatedAt, int UserId, string UserName);
    }
}
