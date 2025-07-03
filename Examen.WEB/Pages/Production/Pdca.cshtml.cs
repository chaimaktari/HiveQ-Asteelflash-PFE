using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace Examen.WEB.Pages.Production
{
    [Authorize]
    public class PdcaModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string Etape { get; set; } = string.Empty;

        public IActionResult OnGet(string refProduit, string etape)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
            {
                ModelState.AddModelError("", "❌ Utilisateur non identifié.");
               
            }

            if (string.IsNullOrWhiteSpace(refProduit) || string.IsNullOrWhiteSpace(etape))
            {
                return RedirectToPage("/Erreur/PageNonTrouvee");
            }

            RefProduit = refProduit;
            Etape = etape;
            return Page(); // indispensable si tu modifies OnGet avec IActionResult
        }

    }
}
