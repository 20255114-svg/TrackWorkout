using Microsoft.AspNetCore.Mvc.RazorPages;

namespace TrackWorkout.Pages
{
    public class LogoutModel : PageModel
    {
        public void OnGet()
        {
            SessionData.currentUser = null;
        }
    }
}
