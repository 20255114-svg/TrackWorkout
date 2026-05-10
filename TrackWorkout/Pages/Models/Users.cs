namespace TrackWorkout.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? Username { get; set; }   // nullable to avoid warning
        public string? Password { get; set; }   // nullable to avoid warning
        public DateTime CreatedAt { get; set; }
    }
}
