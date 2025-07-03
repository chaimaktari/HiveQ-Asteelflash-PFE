using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace Examen.WEB.Pages.Auth
{
    public class LogoutModel : PageModel
    {
        public async Task<IActionResult> OnPostAsync()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["LogoutMessage"] = "✓ Vous avez été déconnecté avec succès.";
            return RedirectToPage("/Auth/Logout");
        }

        public IActionResult OnGet()
        {
            // Juste une redirection vers login avec un message si on arrive ici par GET (rare)
            if (TempData.ContainsKey("LogoutMessage"))
            {
                return Page();
            }
            return RedirectToPage("/Auth/Login");
        }
    }
}