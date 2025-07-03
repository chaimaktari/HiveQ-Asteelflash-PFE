using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur
{
    [Authorize(Policy = "JwtPolicy")]

    [Route("api/laser")]
    [ApiController]

    public class LaserController : ControllerBase
    {
        private readonly ILaserService _laserService;

        public LaserController(ILaserService laserService)
        {
            _laserService = laserService;
        }

        // 1️⃣ Vérifier un contenu scanné
        [HttpPost("{refProduit}/verifier")]
        public async Task<IActionResult> VerifierContenu(string refProduit, [FromBody] AddLaserDto dto)
        {
            var (success, message) = await _laserService.VerifierContenuLaserAsync(refProduit, dto.Contenue);
            return success
                ? Ok(new { success = true, message })
                : BadRequest(new { success = false, message });
        }



        //  [Authorize(Roles = "TECHNICIENNE")]
        // 📤 Ajouter un Laser (scan + image)
        [HttpPost("{refProduit}")]
        public async Task<IActionResult> AjouterLaser(string refProduit, [FromBody] AddLaserDto dto)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
                return Unauthorized("❌ Utilisateur non authentifié.");

            var (success, message) = await _laserService.AjouterLaser(refProduit, dto.Contenue, matricule, dto.ImageBase64);

            return success
                ? Ok(new { success = true, message })
                : BadRequest(new { success = false, message });
        }

        // ✅ Vérifie si toutes les bobines ont été scannées
        [HttpGet("{refProduit}/complet")]
       
        public async Task<IActionResult> EstCompletLaser(string refProduit)
        {
            var (success, complet) = await _laserService.EstCompletLaser(refProduit);

            if (!success)
                return BadRequest(new { success = false, message = "❌ Erreur lors de la vérification Laser." });

            return Ok(new { success = true, complet });
        }


        [HttpDelete("{refProduit}/{contenue}")]
        // [Authorize(Roles = "ADMIN")]

        public async Task<IActionResult> SupprimerLaser(string refProduit, string contenue)
        {
            var (success, message) = await _laserService.SupprimerContenueLaser(refProduit, contenue);

            return success
                ? Ok(new { success = true, message })
                : BadRequest(new { success = false, message });
        }

        //getAllLaser
        [HttpGet("getAllLaser/{refProduit}")]
        [Authorize(Roles = "ADMIN,ING_QUALITE")]
        public async Task<IActionResult> GetAllLaserByRefProduit(string refProduit)
        {
            var result = await _laserService.GetAllLaserByRefProduit(refProduit);
            return Ok(result);
        }
     
    

}
}
