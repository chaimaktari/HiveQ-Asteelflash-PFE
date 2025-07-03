using Asteel.ApplicationCore.Interfaces.IPserie;
using Asteel.ApplicationCore.Record.Presserie;
using Examen.ApplicationCore.Domain.Entite;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur.Preserie
{
    [Route("api/preserie")]
    [ApiController]
    [Authorize(Policy = "JwtPolicy")]
    public class PreserieController : ControllerBase
    {
        private readonly IPreserieService _preserieService;

        public PreserieController(IPreserieService preserieService)
        {
            _preserieService = preserieService;
        }
        /*
        [HttpPost("add/{refProduit}")]
        [Authorize(Roles = "ADMIN,ING_QUALITE")]
        public async Task<IActionResult> AddPreserie([FromBody] AddPreserieDto dto)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
                return Unauthorized("Utilisateur non authentifié.");

            var success = await _preserieService.CreerPreserieAsync(dto, matricule);
            if (!success)
                return BadRequest(new { message = "❌ Échec de la création de la présérie." });

            return Ok(new { message = "✅ Présérie créée avec succès." });
        } */
    }

}
