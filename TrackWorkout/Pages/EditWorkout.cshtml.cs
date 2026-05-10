using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using TrackWorkout.Models;

namespace TrackWorkout.Pages
{
    public class EditWorkoutModel : PageModel
    {
        [BindProperty]
        public Workout Workout { get; set; } = new Workout();   // initialized to avoid null warning

        public void OnGet(int id)
        {
            string connStr = "server=localhost;port=1108;database=workoutdb;user=root;password=";
            using var conn = new MySqlConnection(connStr);
            conn.Open();

            string query = "SELECT id, workoutname, duration, calories, workoutdate FROM workouts WHERE id=@id AND username=@user";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@user", SessionData.currentUser);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                Workout = new Workout
                {
                    Id = reader.GetInt32(0),
                    WorkoutName = reader.GetString(1),
                    Duration = reader.GetInt32(2),
                    Calories = reader.GetInt32(3),
                    WorkoutDate = reader.GetDateTime(4),
                    Username = SessionData.currentUser
                };
            }
        }

        public IActionResult OnPost()
        {
            string connStr = "server=localhost;port=1108;database=workoutdb;user=root;password=";
            using var conn = new MySqlConnection(connStr);
            conn.Open();

            string query = "UPDATE workouts SET workoutname=@name, duration=@duration, calories=@calories, workoutdate=@date WHERE id=@id AND username=@user";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", Workout.WorkoutName);
            cmd.Parameters.AddWithValue("@duration", Workout.Duration);
            cmd.Parameters.AddWithValue("@calories", Workout.Calories);
            cmd.Parameters.AddWithValue("@date", Workout.WorkoutDate);
            cmd.Parameters.AddWithValue("@id", Workout.Id);
            cmd.Parameters.AddWithValue("@user", SessionData.currentUser);
            cmd.ExecuteNonQuery();

            return RedirectToPage("/Workouts");
        }
    }
}
