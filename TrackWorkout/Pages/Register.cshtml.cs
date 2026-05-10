using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace TrackWorkout.Pages
{
    public class RegisterModel : PageModel
    {
        [BindProperty] public string Username { get; set; } = string.Empty;
        [BindProperty] public string Password { get; set; } = string.Empty;

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
                return Page();

            string connStr = "server=localhost;port=1108;database=workoutdb;user=root;password=";
            using var conn = new MySqlConnection(connStr);
            conn.Open();

            string query = "INSERT INTO users (username, password, created_at) VALUES (@username, @password, NOW())";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@username", Username);
            cmd.Parameters.AddWithValue("@password", Password);
            cmd.ExecuteNonQuery();

            SessionData.currentUser = Username; // log them in immediately

            return RedirectToPage("/Workouts");
        }
    }
}
