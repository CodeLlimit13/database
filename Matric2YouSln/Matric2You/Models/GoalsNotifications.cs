namespace Matric2You.Models

{
    public class GoalsNotification
    {
        public int NotificationId { get; set; }
        public int UserId { get; set; }
        public string Goal { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }
    }
}
