using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using TrackWorkout.Models;

namespace TrackWorkout.Pages
{
    public class WorkoutsModel : PageModel
    {
        [BindProperty] public string? WorkoutName { get; set; }
        [BindProperty] public int Duration { get; set; }
        [BindProperty] public int Calories { get; set; }
        [BindProperty] public DateTime WorkoutDate { get; set; }

        public List<Workout> UserWorkouts { get; set; } = new List<Workout>();

        public void OnGet()
        {
            if (!string.IsNullOrEmpty(SessionData.currentUser))
            {
                string connStr = "server=localhost;port=1108;database=workoutdb;user=root;password=";
                using var conn = new MySqlConnection(connStr);
                conn.Open();

                string query = "SELECT id, workoutname, duration, calories, workoutdate FROM workouts WHERE username=@user";
                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", SessionData.currentUser);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    UserWorkouts.Add(new Workout
                    {
                        Id = reader.GetInt32(0),
                        WorkoutName = reader.GetString(1),
                        Duration = reader.GetInt32(2),
                        Calories = reader.GetInt32(3),
                        WorkoutDate = reader.GetDateTime(4),
                        Username = SessionData.currentUser
                    });
                }
            }
        }

        public IActionResult OnPost()
        {
            string connStr = "server=localhost;port=1108;database=workoutdb;user=root;password=";
            using var conn = new MySqlConnection(connStr);
            conn.Open();

            string query = "INSERT INTO workouts (workoutname, duration, calories, workoutdate, username) VALUES (@name, @duration, @calories, @date, @user)";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", WorkoutName);
            cmd.Parameters.AddWithValue("@duration", Duration);
            cmd.Parameters.AddWithValue("@calories", Calories);
            cmd.Parameters.AddWithValue("@date", WorkoutDate);
            cmd.Parameters.AddWithValue("@user", SessionData.currentUser ?? "guest");
            cmd.ExecuteNonQuery();

            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int id)
        {
            string connStr = "server=localhost;port=1108;database=workoutdb;user=root;password=";
            using var conn = new MySqlConnection(connStr);
            conn.Open();

            string query = "DELETE FROM workouts WHERE id=@id AND username=@user";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@user", SessionData.currentUser);
            cmd.ExecuteNonQuery();

            return RedirectToPage();
        }
    }
}
