namespace Matric2You.Models

{
    public class Rewards
    {
        public int RewardId { get; set; }
        public int UserId { get; set; }
        public string RewardName { get; set; } = string.Empty;
        public DateTime EarnedDate { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }
    }
}
