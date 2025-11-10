namespace Matric2You.Models

{
    public class TestQuestion
    {
        public int QuestionId { get; set; }
        public int TestId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string CorrectAnswer { get; set; } = string.Empty;
        public string? OptionsJson { get; set; } // Store multiple choices as JSON

        public Test? Test { get; set; }
    }
}
