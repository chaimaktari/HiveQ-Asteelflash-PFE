using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace Examen.WEB.Pages.BackOfficeAdmin
//https://localhost:7176/BackOfficeAdmin/PdcaDetails/ACC574D1801P0S*/
{
    [Authorize(Roles = "ADMIN,ING_QUALITE")]
    public class PdcaDetailsModel : PageModel
    {
        private readonly IPdcaService _pdcaService;

        public PdcaDetailsModel(IPdcaService pdcaService)
        {
            _pdcaService = pdcaService;
        }

        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        public List<PdcaGroupByEtapeDto> PdcasGrouped { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(string refProduit)
        {
            if (string.IsNullOrWhiteSpace(refProduit))
                return RedirectToPage("/Erreur/PageNonTrouvee");

            RefProduit = refProduit;

            // 🔵 Vérification via claim si connecté
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
            {
                ModelState.AddModelError("", "❌ Utilisateur non identifié. Merci de vous reconnecter.");
                return Page();
            }

            try
            {
                var pdcas = await _pdcaService.GetPdcasGroupesParEtapeAsync(refProduit);

                if (pdcas != null && pdcas.Any(g => g.Pdcas.Any()))
                {
                    PdcasGrouped = pdcas;
                }
                else
                {
                    PdcasGrouped = new List<PdcaGroupByEtapeDto>();
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"❌ Erreur lors du chargement : {ex.Message}");
            }

            return Page();
        }
    }
}
