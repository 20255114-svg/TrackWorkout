namespace TrackWorkout.Models
{
    public class Workout
    {
        public int Id { get; set; }
        public string? WorkoutName { get; set; }   // nullable to avoid warning
        public int Duration { get; set; }
        public int Calories { get; set; }
        public DateTime WorkoutDate { get; set; }
        public string? Username { get; set; }      // nullable to avoid warning
    }
}
