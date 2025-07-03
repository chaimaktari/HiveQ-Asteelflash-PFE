using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace Examen.WEB.Pages.Production
{
    [Authorize(Roles = "TECHNICIENNE")]
    public class FaiModel : PageModel
    {
        private readonly IFaiService _faiService;

        public FaiModel(IFaiService faiService)
        {
            _faiService = faiService;
        }

        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        [BindProperty]
        public AddFaiDto DonneesFai { get; set; } = new();

        public string? Message { get; set; }

        public void OnGet(string refProduit)
        {
            RefProduit = refProduit;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
            {
                ModelState.AddModelError("", "❌ Utilisateur non identifié.");
                return Page();
            }

            if (!DonneesFai.EtatCarte && (DonneesFai.Defauts == null || !DonneesFai.Defauts.Any()))
            {
                ModelState.AddModelError("", "❌ En cas de carte 'NOT OK', veuillez ajouter au moins un défaut.");
                return Page();
            }

            var success = await _faiService.AjouterFaiAsync(DonneesFai, userMatricule, RefProduit);

            if (!success)
            {
                ModelState.AddModelError("", "❌ Erreur lors de l'ajout du FAI.");
                return Page();
            }

            Message = "✅ Étape FAI enregistrée avec succès.";
            return Page();
        }
    }
}
