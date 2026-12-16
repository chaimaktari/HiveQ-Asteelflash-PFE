using Asteel.ApplicationCore.Interfaces.ISerie.ICahier_de_Passasion;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Services.ProtoService;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur.Serie.Cahier_de_pass
{
    // [Authorize(Policy = "JwtPolicy")]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    [Route("api/DefautDetectes")]
    public class DefautDetectesControlleur : ControllerBase
    {

        private readonly IDefautDetecteSerieService _defautService;

        public DefautDetectesControlleur(IDefautDetecteSerieService service)
        {
            _defautService = service;
        }
        [HttpPost("affecter/{refCarte}")]
        public async Task<IActionResult> ImporterDefauts(string refCarte, [FromBody] List<FlashImportDefautDto> dtos)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized("❌ Utilisateur non identifié.");

            try
            {
                if (dtos == null || !dtos.Any())
                    return BadRequest("❌ La liste des défauts est vide.");

                await _defautService.AjouterDefautsAsync(refCarte, dtos, userMatricule);
                return Ok(new { message = "✅ Défaut(s) enregistré(s) avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { erreur = ex.Message });
            }
        }

        [HttpGet("{refCarte}")]
        public async Task<IActionResult> GetByRefCarte(string refCarte)
        {
            try
            {
                var resultats = await _defautService.GetByReferanceCartesAsync(refCarte);
                return Ok(resultats);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("par-reference/{referenceCarte}")]
        public async Task<IActionResult> GetDefautsPourCarte(string referenceCarte)
        {
            var resultats = await _defautService.GetDefautsParReferenceCarteAsync(referenceCarte);
            if (resultats == null || !resultats.Any())
                return NoContent();

            return Ok(resultats);
        }


        [HttpDelete("supprimer/{id}")]
        public async Task<IActionResult> Supprimer(int id)
        {
            try
            {
                await _defautService.SupprimerDefautAsync(id);
                return Ok("🗑️ Défaut supprimé avec succès.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
