using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur
{
    [Authorize(Policy = "JwtPolicy")]
    [ApiController]
    [Route("api/Dek")]
    public class DekController : ControllerBase
    {
        private readonly IDekService _dekService;
        private readonly ILogger<DekController> _logger;

        public DekController(IDekService dekService, ILogger<DekController> logger)
        {
            _dekService = dekService;
            _logger = logger;
        }
        [HttpPost("{refProduit}")]
       // [Authorize(Roles = "TECHNICIENNE")]

        public async Task<IActionResult> AjouterDek(string refProduit, [FromBody] AddDekDto dto)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
                return Unauthorized("❌ Utilisateur non identifié.");

            var (success, message) = await _dekService.AjouterDekAsync(refProduit, dto, matricule);

            return success
                ? Ok(new { success = true, message })
                : BadRequest(new { success = false, message });
        }

        [HttpDelete("{refProduit}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> SupprimerDek(string refProduit)
        {
            var (success, message) = await _dekService.SupprimerDekAsync(refProduit);

            return success
                ? Ok(new { success = true, message })
                : BadRequest(new { success = false, message });
        }


        [HttpGet("getdek/{refProduit}")]
        public async Task<IActionResult> GetDekByRefProduit(string refProduit)
        {
            var dek = await _dekService.GetDekAvecNomByRefAsync(refProduit);
            if (dek == null)
                return NotFound(new { message = "Aucun enregistrement trouvé pour ce prototype." });

            return Ok(dek);
        }

        [HttpGet("{refProduit}/complet")]
       //[Authorize(Roles = "TECHNICIENNE")]
        public async Task<IActionResult> EstCompletDek(string refProduit)
        {
            var (success, complet) = await _dekService.EstCompletDek(refProduit);

            if (!success)
                return BadRequest(new { success = false, message = "❌ Erreur lors de la vérification DEK." });

            return Ok(new { success = true, complet });
        }

    }
}