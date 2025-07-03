using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using System.Security.Claims;

namespace Examen.WEB.Pages.Production
{
    [Authorize(Roles = "TECHNICIENNE")]
    public class SpiModel : PageModel
    {
        private readonly ISpiService _spiService;

        public SpiModel(ISpiService spiService)
        {
            _spiService = spiService;
        }

        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        [BindProperty] public bool Etat_Carte { get; set; }
        [BindProperty] public bool Tracabilite { get; set; }

        public string? Message { get; set; }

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

            var dto = new AddSpiDto(Etat_Carte, Tracabilite);

            (bool success, string message) = await _spiService.AjouterSpi(RefProduit, dto, matricule);

            if (!success)
            {
                ModelState.AddModelError("", message);
                return Page();
            }

            Message = message;
            return Page();
        }
    }
}
