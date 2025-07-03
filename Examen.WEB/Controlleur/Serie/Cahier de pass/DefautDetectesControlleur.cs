using Asteel.ApplicationCore.Interfaces.ISerie.ICahier_de_Passasion;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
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
    
     

    }
}
