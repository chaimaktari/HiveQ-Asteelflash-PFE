using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur
{
   
    [Authorize(Policy = "JwtPolicy")]

    [ApiController]
    [Route("api/vpp")]
    public class VppController : ControllerBase
    {
        private readonly IVppService _vppService;

        public VppController(IVppService vppService)
        {
            _vppService = vppService;
        }

        // ✅ Vérifie si toutes les bobines attendues sont présentes
        [HttpGet("{refProduit}/Complets")]
        //[Authorize(Roles = "TECHNICIENNE")]
        public async Task<IActionResult> Complet(string refProduit)
        {
            var (success, complet) = await _vppService.EstComplet(refProduit);

            if (!success)
                return BadRequest(new { success = false, message = "❌ Erreur lors de la vérification de complétude." });

            return Ok(new { success = true, complet });
        }
        //C BN 

        [HttpPost("valider/{refProduit}")]
        [Authorize(Roles = "TECHNICIENNE")]

        public async Task<IActionResult> ValiderBobine(string refProduit, [FromBody] VerificationVpp dto)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
                return Unauthorized("❌ Utilisateur non identifié.");

            // 🔍 Vérification dans le nouveau fichier PLM_<refProduit>.xlsx
            var result = _vppService.ValiderEtExtraireDepuisPlm(refProduit, dto.PartNumber);
            if (result == null)
                return NotFound("❌ PartNumber introuvable dans le fichier PLM.");

            // ✅ Vérifie si la bobine a déjà été scannée
            var dejaExistant = await _vppService.ExisteDansVppAsync(refProduit, dto.PartNumber);
            if (!dejaExistant)
            {
                await _vppService.AjouterSansValeurAsync(refProduit, dto.PartNumber, result.Description, matricule);
            }

            return Ok(result);
        }

        // C BN
        [HttpPut("ajouter/{refProduit}/{refBobine}")]
        [Authorize(Roles = "TECHNICIENNE")]
        public async Task<IActionResult> AjouterValeurEtCommentaire(
     string refProduit,
     string refBobine,
     [FromBody] UpdateVppValeurDto dto)
        {
            var (success, message) = await _vppService.AjouterValeurEtCommentaireAsync(
                refProduit, refBobine, dto.Valeur, dto.Commentaire, dto.Test);

            return success
                ? Ok(new { success = true, message })
                : BadRequest(new { success = false, message });
        }


        [HttpDelete("{refProduit}/{codeArticle}")]
      //  [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> SupprimerVpp(string refProduit, string codeArticle)
        {
            var (success, message) = await _vppService.SupprimerVpp(refProduit, codeArticle);

            return success
                ? Ok(new { success = true, message })
                : NotFound(new { success = false, message });
        }


        [HttpGet("by-ref/{refProduit}")]
        public async Task<IActionResult> GetByRefProduit(string refProduit)
        {
            var vpps = await _vppService.GetAllAvecNomAsync(refProduit);
            return Ok(vpps);
        }
    }
}


