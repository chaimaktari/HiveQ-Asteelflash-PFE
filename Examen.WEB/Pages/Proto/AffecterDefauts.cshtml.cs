
using Asteel.ApplicationCore.Interfaces.IProto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Asteel.ApplicationCore.Record.Proto;

namespace Examen.WEB.Pages.GestionNpi
{
    [Authorize(Roles = "ING_QUALITE")]
    public class AffecterDefautsModel : PageModel
    {
        private readonly IAoiService _aoiService;

        public AffecterDefautsModel(IAoiService aoiService)
        {
            _aoiService = aoiService;
        }

        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        [BindProperty]
        public List<DefautModeleDto> Defauts { get; set; } = new();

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
                Message = "❌ Utilisateur non authentifié.";
                return Page();
            }

            var dto = new AffecterDefautDto
            {
                Defauts = Defauts,
                Etape = "AOI"
            };

            var success = await _aoiService.AffecterDefautsModeleAsync(RefProduit, dto, matricule);
            Message = success
                ? "✅ Défauts affectés avec succès."
                : "❌ Échec de l'affectation.";

            return Page();
        }
    }
}
