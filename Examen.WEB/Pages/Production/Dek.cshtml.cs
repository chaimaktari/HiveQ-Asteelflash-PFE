using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;

namespace Examen.WEB.Pages.Production
{
    [Authorize(Roles = "TECHNICIENNE")]
    public class DekModel : PageModel
    {
        private readonly IDekService _dekService;

        public DekModel(IDekService dekService)
        {
            _dekService = dekService;
        }

        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        [BindProperty]
        public AddDekDto DekForm { get; set; } = new();

        public string? Message { get; set; } = null;

        public void OnGet(string refProduit)
        {
            RefProduit = refProduit;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
            {
                ModelState.AddModelError("", "❌ Utilisateur non identifié.");
                return Page();
            }

            var (success, message) = await _dekService.AjouterDekAsync(RefProduit, DekForm, matricule);

            if (!success)
            {
                ModelState.AddModelError("", message);
                return Page();
            }

            Message = message;
            return Page(); // frontend modale affichera message et fera redirection
        }
    }
}
