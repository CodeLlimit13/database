namespace Matric2You.Models

{
    public class Subject
    {
        public int SubjectId { get; set; }  // PK
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public ICollection<Topic>? Topics { get; set; }
    }
}
