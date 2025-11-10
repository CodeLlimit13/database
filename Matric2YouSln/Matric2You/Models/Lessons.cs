namespace Matric2You.Models

{
    public class Lesson
    {
        public int LessonId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public int TopicId { get; set; }
        public Topic? Topic { get; set; }
    }
}
