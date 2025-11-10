namespace Matric2You.Models

{
    public class AudioFile
    {
        public int AudioId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int LessonId { get; set; }
        public Lesson? Lesson { get; set; }
    }
}
