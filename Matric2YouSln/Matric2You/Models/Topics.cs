namespace Matric2You.Models

{
    public class Topic
    {
        public int TopicId { get; set; }  // PK
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }

        public ICollection<Lesson>? Lessons { get; set; }
    }
}
