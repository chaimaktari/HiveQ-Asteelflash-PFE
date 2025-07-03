using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Services.ProtoService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Asteel.ApplicationCore.Record.Proto
{
    [ApiController]
    [Authorize(Policy = "JwtPolicy")]
    [Route("api/spi")]

    public class SpiController : ControllerBase
    {
        private readonly ISpiService _spiService;

        public SpiController(ISpiService spiService)
        {
            _spiService = spiService;
        }

        [HttpPost("{refProduit}")]
        [Authorize(Roles = "TECHNICIENNE")]
        public async Task<IActionResult> AjouterSpi(string refProduit, [FromBody] AddSpiDto dto)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
                return Unauthorized("Utilisateur non identifié.");

            var (success, message) = await _spiService.AjouterSpi(refProduit, dto, matricule);
            return success ? Ok(new { success = true, message }) : BadRequest(new { success = false, message });
        }


        [HttpGet("getSpi/{refProduit}")]
        public async Task<IActionResult> GetSpi(string refProduit)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
                return Unauthorized("❌ Utilisateur non identifié.");

            var spi = await _spiService.GetSpiAvecNomByRefAsync(refProduit);
            if (spi == null)
                return NotFound(new { message = "Aucun enregistrement trouvé pour ce prototype." });

            return Ok(spi);
        }


        [HttpGet("{refProduit}/complet")]
        public async Task<IActionResult> EstCompletSpi(string refProduit)
        {
            var (success, complet) = await _spiService.EstCompletSpi(refProduit);

            if (!success)
                return BadRequest(new { success = false, message = "❌ Erreur lors de la vérification AOI." });

            return Ok(new { success = true, complet });
        }



    }
}