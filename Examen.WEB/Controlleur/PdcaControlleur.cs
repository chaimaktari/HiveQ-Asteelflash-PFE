using Asteel.ApplicationCore.Interfaces.IAuthentication;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controllers
{
   // [Authorize(Policy = "JwtPolicy")]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    [Route("api/pdca")]
    [ApiController]
    public class PdcaController : ControllerBase
    {
        private readonly IPdcaService _pdcaService;
        private readonly IUserService _userService;
        public PdcaController(IPdcaService pdcaService, IUserService userService)
        {
            _pdcaService = pdcaService;
            _userService = userService;
        }

        //  Modifier uniquement l'état de résolution (réservé à l'ADMIN)
        [Authorize(Roles = "ADMIN,ING_QUALITE")]
        [HttpPut("changer-etat/{id}")]
        public async Task<IActionResult> ChangerEtatPdca(int id, [FromBody] bool estResolue)
        {
            var pdca = await _pdcaService.GetByIdAsync(id);
            if (pdca == null)
                return NotFound(new { success = false, message = "❌ PDCA introuvable." });

            var success = await _pdcaService.ModifierEtatResolutionAsync(id, estResolue);
            if (!success)
                return BadRequest(new { success = false, message = "❌ Mise à jour échouée." });

            return Ok(new { success = true, message = "✅ État du PDCA mis à jour." });
        }


        //  Ajouter un PDCA
        //    [Authorize]
        [HttpPost("ajouter")]
        public async Task<IActionResult> AjouterPdca([FromBody] AddPdcaDto dto)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized("❌ Utilisateur non identifié.");

            await _pdcaService.AjouterPdcaAsync(dto, userMatricule);
            return Ok(new { success = true, message = "✅ Problème déclaré avec succès." });
        }

        // 🔵 Récupérer tous les PDCAs groupés par étape pour un RefProduit
      //  [Authorize]
        [HttpGet("groupe-par-etape/{refProduit}")]
        public async Task<IActionResult> GetPdcasGroupesParEtape(string refProduit)
        {
            if (string.IsNullOrWhiteSpace(refProduit))
                return BadRequest("❌ Référence produit invalide.");

            var result = await _pdcaService.GetPdcasGroupesParEtapeAsync(refProduit);
            return Ok(result);
        }

        // 🔵 Récupérer tous les PDCAs en retard
        [Authorize(Roles = "ADMIN,ING_QUALITE")]
        [HttpGet("en-retard")]
        public async Task<IActionResult> GetPdcasEnRetard()
        {
            var result = await _pdcaService.GetPdcasEnRetardAsync();
            return Ok(result);
        }

        // 🔵 Modifier un PDCA (UPDATE)
        [Authorize]
        [HttpPut("modifier/{id}")]
        public async Task<IActionResult> UpdatePdca(int id, [FromBody] UpdatePdcaDto dto)
        {
            var success = await _pdcaService.UpdatePdcaAsync(id, dto);
            if (!success)
                return NotFound(new { success = false, message = "❌ Problème introuvable." });

            return Ok(new { success = true, message = "✅ Problème mis à jour avec succès." });
        }

        // 🔵 Supprimer un PDCA (DELETE)
        [Authorize]
        [HttpDelete("supprimer/{id}")]
        public async Task<IActionResult> DeletePdca(int id)
        {
            var success = await _pdcaService.DeletePdcaAsync(id);
            if (!success)
                return NotFound(new { success = false, message = "❌ Problème introuvable." });

            return Ok(new { success = true, message = "✅ Problème supprimé avec succès." });
        }

        [HttpGet("envoyer-alertes")]
        public async Task<IActionResult> EnvoyerAlertes()
        {
            await _pdcaService.EnvoyerAlertesPdcasAsync();
            return Ok("✅ Alertes envoyées.");
        }
        [Authorize]
        [HttpGet("responsables/ingenieurs")]
        public async Task<IActionResult> GetIngenieurs()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized("❌ Utilisateur non identifié.");

            var users = await _userService.GetIngenieursAsync();
            var result = users.Select(u => new
            {
                u.Matricule,
                NomComplet = u.nom + " " + u.prenom
            });

            return Ok(result);
        }


    }
}
