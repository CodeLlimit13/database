namespace Matric2You.Models

{
    public class Test
    {
        public int TestId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int TopicId { get; set; }

        public Topic? Topic { get; set; }
        public ICollection<TestQuestion>? Questions { get; set; }
    }
}
