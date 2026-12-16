using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Asteel.ApplicationCore.Interfaces.IProto;
using ProtoEntity = Asteel.ApplicationCore.Domain.Entite.Proto;
using Asteel.ApplicationCore.Record.Proto;
using System.Security.Claims;
using Asteel.ApplicationCore.Domain.Entite;
using System.ComponentModel.DataAnnotations.Schema;

namespace Examen.WEB.Pages.BackOfficeAdmin
{
    [Authorize(Roles = "ADMIN,ING_QUALITE")]
    public class GestionNpiModel : PageModel
    {
        private readonly IProtoService _protoService;

        public List<ProtoEntity> Protos { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string SelectedStatut { get; set; } = string.Empty;
        public string? AffectePar { get; set; }

        public GestionNpiModel(IProtoService protoService)
        {
            _protoService = protoService;
        }
        public Dictionary<string, string> AbsenceParProto { get; set; } = new();

        public StatutAffectation? StatutPourUserConnecte { get; set; }


       public async Task<IActionResult> OnGetAsync()
{
    var matricule = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    var liste = await _protoService.ObtenirTousAvecStatutPour(matricule);

    if (!string.IsNullOrWhiteSpace(SearchTerm))
    {
        var lower = SearchTerm.Trim().ToLower();
        liste = liste.Where(p =>
            (!string.IsNullOrEmpty(p.RefProduit) && p.RefProduit.ToLower().Contains(lower)) ||
            (!string.IsNullOrEmpty(p.Client) && p.Client.ToLower().Contains(lower)) ||
            (!string.IsNullOrEmpty(p.LigneProduction) && p.LigneProduction.ToLower().Contains(lower))
        ).ToList();
    }

    if (!string.IsNullOrEmpty(SelectedStatut))
    {
        liste = liste
            .Where(p => !string.IsNullOrEmpty(p.Statut) && p.Statut.Equals(SelectedStatut, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    Protos = liste.OrderByDescending(p => p.Date).ToList();

    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
    {
        return Page(); // pour AJAX
    }

    return Page(); // affichage classique
}
    


        public IActionResult OnPostDelete(string refProduit)
        {
            if (string.IsNullOrWhiteSpace(refProduit))
                return BadRequest("Référence manquante.");

            var proto = _protoService.ObtenirProtoParRef(refProduit);
            if (proto == null)
                return NotFound("Prototype introuvable.");

            _protoService.SupprimerProtoAsync(refProduit).Wait(); 
            return RedirectToPage();
        }


        public async Task<IActionResult> OnPostUpdateAsync()
        {
            var form = Request.Form;

            var refProduit = form["RefProduit"];
            if (string.IsNullOrWhiteSpace(refProduit))
                return BadRequest("Référence manquante.");

            var claim = User.FindFirst("matricule") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out var userMatricule))
                return Unauthorized();

            var dto = new UpdateProtoDto
            {
                Client = form["Client"],
                Date = DateTime.TryParse(form["Date"], out var d) ? d : null,
                LigneProduction = form["LigneProduction"],
                LigneProductionCms = form["LigneProductionCms"],
                PCB = form["PCB"],
                ContenueLaser = form["ContenueLaser"],
               
                Reunion = bool.TryParse(form["Reunion"], out var bReunion) ? bReunion : null,
                Commentaire = form["Commentaire"],
                Statut = form["Statut"]

            };

            await _protoService.UpdateProtoAsync(refProduit, dto, userMatricule);
            TempData["SuccessMessage"] = "✅ Prototype mis à jour avec succès.";

            return RedirectToPage();
        }

    }
}
