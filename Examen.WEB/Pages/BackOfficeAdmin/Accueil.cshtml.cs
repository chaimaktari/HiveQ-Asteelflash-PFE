using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Asteel.ApplicationCore.Domain.Entite;
using ProtoEntity = Asteel.ApplicationCore.Domain.Entite.Proto;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Interfaces.IAuthentication;
using Examen.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.AuthentificationRecord;

namespace Examen.WEB.Pages.BackOfficeAdmin
{
    [Authorize(Roles = "ADMIN,ING_QUALITE")]
    public class AccueilModel : PageModel
    {
        private readonly IProtoService _protoService;
        private readonly IUserService _userService;

        public List<ProtoEntity> Protos { get; set; } = new();
        public List<User> Utilisateurs { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SelectedStatut { get; set; }

        public AccueilModel(IProtoService protoService, IUserService userService)
        {
            _protoService = protoService;
            _userService = userService;
        }

        public async Task<IActionResult> OnPostDeleteAsync(string refProduit)
        {
            if (string.IsNullOrWhiteSpace(refProduit))
                return BadRequest("Référence manquante.");

            var proto = _protoService.ObtenirProtoParRef(refProduit);
            if (proto == null)
                return NotFound("Prototype introuvable.");

            await _protoService.SupprimerProtoAsync(refProduit);
            return RedirectToPage();
        }
        public async Task<IActionResult> OnGetUtilisateursAsync()
        {
            var users = await _userService.GetAllUsersAsync(); // méthode du UserService
            return Partial("Partials/GestionUtilisateur", users); // ✅ la vue attend List<User>
        }


        [IgnoreAntiforgeryToken] // requis si pas de token antiforgery
        public async Task<IActionResult> OnPostUpdateUserAsync([FromBody] User updatedUser)
        {
            if (updatedUser == null || updatedUser.Matricule == 0)
                return BadRequest(new { success = false, message = "❌ Données utilisateur invalides." });

            var success = await _userService.UpdateUserAsync(
                updatedUser.Matricule,
                updatedUser.Nom,
                updatedUser.Prenom,
                updatedUser.Role
            );

            if (!success)
                return BadRequest(new { success = false, message = "❌ Échec de la mise à jour." });

            return new JsonResult(new { success = true });
        }






    }
}
