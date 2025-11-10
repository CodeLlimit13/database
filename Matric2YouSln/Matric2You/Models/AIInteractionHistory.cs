namespace Matric2You.Models
{
    public class AIInteractionHistory
    {
        public int InteractionId { get; set; }
        public int UserId { get; set; }
        public string Prompt { get; set; } = string.Empty;
        public string Response { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }
    }
}
