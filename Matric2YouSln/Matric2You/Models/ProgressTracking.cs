namespace Matric2You.Models

{
    public class ProgressTracking
    {
        public int ProgressTrackingId { get; set; }
        public int UserId { get; set; }
        public int LessonId { get; set; }
        public double CompletionPercent { get; set; }
        public TimeSpan TimeSpent { get; set; }
        public bool IsCompleted { get; set; }

        public User? User { get; set; }
        public Lesson? Lesson { get; set; }
    }
}
