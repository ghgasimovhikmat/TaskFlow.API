namespace TaskFlow.Api.Models
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string TokenValue { get; set; } = string.Empty;

        // Shared across every token born from the same login, via rotation.
        // Lets us revoke a whole session chain at once if reuse is detected.
        public string JwtId { get; set; } = string.Empty;

        public bool IsValid { get; set; } = true;
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
