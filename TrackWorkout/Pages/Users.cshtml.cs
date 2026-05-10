using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using TrackWorkout.Models;

namespace TrackWorkout.Pages
{
    public class UsersModel : PageModel
    {
        public List<User> Users { get; set; } = new List<User>();

        public void OnGet()
        {
            string connStr = "server=localhost;port=1108;database=workoutdb;user=root;password=";
            using var conn = new MySqlConnection(connStr);
            conn.Open();

            string query = "SELECT id, username, created_at FROM users";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Users.Add(new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    CreatedAt = reader.GetDateTime(2)
                });
            }
        }

        public IActionResult OnPostDelete(int id)
        {
            string connStr = "server=localhost;port=1108;database=workoutdb;user=root;password=";
            using var conn = new MySqlConnection(connStr);
            conn.Open();

            string query = "DELETE FROM users WHERE id=@id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            return RedirectToPage();
        }
    }
}
