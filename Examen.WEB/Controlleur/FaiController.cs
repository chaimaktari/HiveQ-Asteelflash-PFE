using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Services.ProtoService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
namespace Examen.WEB.Controlleur
{

    [Authorize(Policy = "JwtPolicy")]
    [Route("api/fai")]
        [ApiController]
        public class FaiController : ControllerBase
        {
            private readonly IFaiService _faiService;

            public FaiController(IFaiService faiService)
            {
                _faiService = faiService;
            }


        [Authorize]
        [HttpPost("ajouter/{refProduit}")]
            public async Task<IActionResult> AjouterFai(string refProduit, [FromBody] AddFaiDto dto)
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                    return Unauthorized("❌ Utilisateur non identifié.");

                var success = await _faiService.AjouterFaiAsync(dto, userMatricule, refProduit);

                if (!success)
                {
                    return BadRequest("❌ Si EtatCarte est Not OK, les défauts sont requis.");
                }

                return Ok(new { success = true, message = "✅ FAI ajouté avec succès." });
            }




            [Authorize]
            [HttpGet("all")]
            public async Task<IActionResult> GetAllFai()
            {
                var fais = await _faiService.GetAllAsync();
                return Ok(fais);
            }

            [Authorize]
            [HttpGet("{id}")]
            public async Task<IActionResult> GetFaiById(int id)
            {
                var fai = await _faiService.GetByIdAsync(id);
                if (fai == null)
                    return NotFound(new { success = false, message = "❌ FAI introuvable." });

                return Ok(fai);
            }

            [Authorize]
            [HttpPut("modifier")]
            public async Task<IActionResult> UpdateFai([FromBody] Fai fai)
            {
                var success = await _faiService.UpdateFaiAsync(fai);
                if (!success)
                    return NotFound(new { success = false, message = "❌ FAI introuvable." });

                return Ok(new { success = true, message = "✅ FAI mis à jour avec succès." });
            }

            [Authorize]
            [HttpDelete("supprimer/{id}")]
            public async Task<IActionResult> DeleteFai(int id)
            {
                var success = await _faiService.DeleteFaiAsync(id);
                if (!success)
                    return NotFound(new { success = false, message = "❌ FAI introuvable." });

                return Ok(new { success = true, message = "✅ FAI supprimé avec succès." });
            }

        [HttpGet("getfai/{refProduit}")]
        public async Task<IActionResult> GetFaiFull(string refProduit)
        {
            var response = await _faiService.GetFaiFullByRefAsync(refProduit);
            if (response == null)
                return NotFound(new { message = "Aucun enregistrement FAI trouvé pour ce prototype." });

            return Ok(response);
        }

        [HttpGet("{refProduit}/complet")]
       
        public async Task<IActionResult> EstCompletRx(string refProduit)
        {
            var (success, complet) = await _faiService.EstCompletFais(refProduit);

            if (!success)
                return BadRequest(new { success = false, message = "❌ Erreur lors de la vérification DEK." });

            return Ok(new { success = true, complet });
        }

    }
}