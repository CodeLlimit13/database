namespace Matric2You.Models

{
    public class Leaderboard
    {
        public int LeaderboardId { get; set; }
        public int UserId { get; set; }
        public int Score { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }
    }
}
