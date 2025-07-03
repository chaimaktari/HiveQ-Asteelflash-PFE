using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Asteel.ApplicationCore.Interfaces.IProto;
using ProtoEntity = Asteel.ApplicationCore.Domain.Entite.Proto;
using Asteel.ApplicationCore.Services.ProtoService;
using Azure.Core;
using Asteel.ApplicationCore.Record.Proto;
using System.Security.Claims;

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

        public GestionNpiModel(IProtoService protoService)
        {
            _protoService = protoService;
        }

        public IActionResult OnGet()
        {
            var liste = _protoService.ObtenirTousLesProtos();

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

            // 🔁 Si c’est un appel AJAX, retourner juste la page (le script va remplacer uniquement le HTML)
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Page();
            }

            return Page();
        }

        public IActionResult OnPostDelete(string refProduit)
        {
            if (string.IsNullOrWhiteSpace(refProduit))
                return BadRequest("Référence manquante.");

            var proto = _protoService.ObtenirProtoParRef(refProduit);
            if (proto == null)
                return NotFound("Prototype introuvable.");

            _protoService.SupprimerProtoAsync(refProduit).Wait(); // ou utiliser async Task et await
            return RedirectToPage();
        }


        /*update sans log
                public async Task<IActionResult> OnPostUpdateAsync()
                {
                    var form = Request.Form;

                    var refProduit = form["RefProduit"];
                    var client = form["Client"];
                    var dateStr = form["Date"];
                    var ligneProd = form["LigneProduction"];
                    var ligneCms = form["LigneProductionCms"];
                    var pcb = form["PCB"];
                    var contenuLaser = form["ContenueLaser"];
                    var plm = form["PLM"];
                    var reunion = form["Reunion"];
                    var statut = form["Statut"];

                    // 🛡 Vérification basique
                    if (string.IsNullOrEmpty(refProduit)) return Page();

                    var proto = _protoService.ObtenirProtoParRef(refProduit);
                    if (proto == null) return NotFound();

                    // ✏️ Mise à jour des champs
                    proto.Client = client;
                    proto.Date = DateTime.TryParse(dateStr, out var parsedDate) ? parsedDate : DateTime.UtcNow;
                    proto.LigneProduction = ligneProd;
                    proto.LigneProductionCms = ligneCms;
                    proto.PCB = pcb;
                    proto.ContenueLaser = contenuLaser;
                    proto.PLM = bool.TryParse(plm, out var bPlm) ? bPlm : false;
                    proto.Reunion = bool.TryParse(reunion, out var bReunion) ? bReunion : false;
                    proto.Statut = statut;

                      _protoService.MettreAJourProto(proto);

                    TempData["SuccessMessage"] = " Prototype mis à jour avec succès.";
                    return RedirectToPage();
                } */
        public async Task<IActionResult> OnPostUpdateAsync()
        {
            var form = Request.Form;

            var refProduit = form["RefProduit"];
            if (string.IsNullOrWhiteSpace(refProduit))
                return BadRequest("Référence manquante.");

            // ✅ Lecture sécurisée du matricule à partir de plusieurs types possibles
            var claim = User.FindFirst("matricule") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out var userMatricule))
                return Unauthorized(); // renvoie 401 si token sans info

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
