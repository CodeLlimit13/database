namespace Matric2You.Models

{
    public class User
    {
        public int UserId { get; set; }  // PK
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Preferences { get; set; } // JSON: learning style, etc.
    }
}
