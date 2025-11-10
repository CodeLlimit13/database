namespace Matric2You.Models

{
    public class Location
    {
        public int LocationId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? Address { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
