using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Examen.WEB.Pages
{
    [Authorize(Roles = "ADMIN,ING_QUALITE")]
    public class FrontOfficeModel : PageModel
    {
        public void OnGet()
        {
            // Log optionnel
            var nom = User.FindFirst("Nom")?.Value;
            var prenom = User.FindFirst("Prenom")?.Value;
            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            Console.WriteLine($"🔐 Accès FrontOffice : {nom} {prenom} ({role})");
        }


    }
}
