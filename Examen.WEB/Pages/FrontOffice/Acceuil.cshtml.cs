using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Examen.WEB.Pages.FrontOffice
{
    [Authorize]
    public class AccueilModel : PageModel
    {
        public string? NomComplet { get; set; }
        public string? Role { get; set; }

        public void OnGet()
        {
            var nom = User.FindFirst("Nom")?.Value;
            var prenom = User.FindFirst("Prenom")?.Value;
            NomComplet = $"{nom} {prenom}";

            Role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
        }

        public IActionResult OnPostLogout()
        {
            return SignOut("Cookies", "Cookies");
        }
    }
}
