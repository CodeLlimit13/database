namespace Matric2You.Models

{
    public class TestResult
    {
        public int TestResultId { get; set; }
        public int UserId { get; set; }
        public int TestId { get; set; }
        public double Score { get; set; }
        public DateTime TakenAt { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }
        public Test? Test { get; set; }
    }
}
