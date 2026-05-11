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
            // Basic validation
            if (string.IsNullOrWhiteSpace(Username) ||
                string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError("", "Username and password are required.");
                return Page();
            }

            string connStr = "server=localhost;port=1108;database=workoutdb;user=root;password=";

            using var conn = new MySqlConnection(connStr);
            conn.Open();

            // CHECK IF USERNAME ALREADY EXISTS
            string checkQuery = "SELECT COUNT(*) FROM users WHERE username=@username";

            using var checkCmd = new MySqlCommand(checkQuery, conn);
            checkCmd.Parameters.AddWithValue("@username", Username);

            int userExists = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (userExists > 0)
            {
                ModelState.AddModelError("", "Username is already taken.");
                return Page();
            }

            // INSERT NEW USER
            string query = @"INSERT INTO users
    (username, password, created_at)
    VALUES
    (@username, @password, NOW())";

            using var cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@username", Username);
            cmd.Parameters.AddWithValue("@password", Password);

            cmd.ExecuteNonQuery();

            // Auto login after register
            SessionData.currentUser = Username;

            return RedirectToPage("/Workouts");
        }
    }
}
