namespace Matric2You.Models

{
    public class TeacherAssignment
    {
        public int AssignmentId { get; set; }
        public int TeacherId { get; set; } // UserId of teacher
        public int SubjectId { get; set; }

        public User? Teacher { get; set; }
        public Subject? Subject { get; set; }
    }
}
