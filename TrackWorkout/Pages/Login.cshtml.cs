using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace TrackWorkout.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty] public string Username { get; set; } = string.Empty;
        [BindProperty] public string Password { get; set; } = string.Empty;

        public IActionResult OnPost()
        {
            string connStr = "server=localhost;port=1108;database=workoutdb;user=root;password=";
            using var conn = new MySqlConnection(connStr);
            conn.Open();

            string query = "SELECT COUNT(*) FROM users WHERE username=@username AND password=@password";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@username", Username);
            cmd.Parameters.AddWithValue("@password", Password);

            var count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                SessionData.currentUser = Username;
                return RedirectToPage("/Workouts");
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return Page();
        }
    }
}
