namespace TaskFlow.Api.DTOs
{
    public class ProjectDtos
    {
        public record CreateProjectRequest(string Name, string? Description);

        public record UpdateProjectRequest(string Name, string? Description);

        public record ProjectResponse(
            int Id,
            string Name,
            string? Description,
            DateTime CreatedAt,
            int OwnerId,
            string OwnerName,
            int TaskCount);
    }
}
