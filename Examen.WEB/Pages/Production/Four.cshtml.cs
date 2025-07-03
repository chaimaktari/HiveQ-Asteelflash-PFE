using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace Examen.WEB.Pages.Production
{
    [Authorize(Roles = "TECHNICIENNE")]
    public class FourModel : PageModel
    {
        private readonly IFourService _fourService;

        public FourModel(IFourService fourService)
        {
            _fourService = fourService;
        }

        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        [BindProperty]
        public AddFourDto Form { get; set; } = new AddFourDto();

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

            var success = await _fourService.Add(Form, matricule, RefProduit);

            if (!success)
            {
                ModelState.AddModelError("", "❌ Échec de l'ajout Four.");
                return Page();
            }

            Message = "✅ Paramètres Four ajoutés avec succès.";
            return Page();
        }

        // Méthode pour récupérer dynamiquement la valeur de zone
        public float GetZone(int i)
        {
            return i switch
            {
                1 => Form.Zone1,
                2 => Form.Zone2,
                3 => Form.Zone3,
                4 => Form.Zone4,
                5 => Form.Zone5,
                6 => Form.Zone6,
                7 => Form.Zone7,
                8 => Form.Zone8,
                9 => Form.Zone9,
                10 => Form.Zone10,
                _ => 0
            };
        }
    }
}
