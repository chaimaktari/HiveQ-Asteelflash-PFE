using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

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
             if (TempData.ContainsKey("LogoutMessage"))
            {
                return Page();
            }
            return RedirectToPage("/Auth/Login");
        }
    }
}