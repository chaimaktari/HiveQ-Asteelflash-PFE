using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Domain.Entite;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur
{
    [Authorize(Policy = "JwtPolicy")]
    [Route("api/four")]
    [ApiController]
  
    public class FourController : ControllerBase
    {
        private readonly IFourService _fourService;

        public FourController(IFourService fourService)
        {
            _fourService = fourService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _fourService.GetAll();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var four = await _fourService.GetById(id);
            if (four == null)
                return NotFound(new { success = false, message = "❌ Enregistrement non trouvé." });

            return Ok(four);
        }

        [HttpPost("ajouter/{refProduit}")]
        public async Task<IActionResult> Ajouter(string refProduit, [FromBody] AddFourDto dto)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized("❌ Utilisateur non identifié.");

            var result = await _fourService.Add(dto, userMatricule, refProduit);
            return result
                ? Ok(new { success = true, message = "✅ Four ajouté avec succès." })
                : BadRequest(new { success = false, message = "❌ Erreur lors de l'ajout." });
        }

        [HttpPut("modifier")]
        public async Task<IActionResult> Modifier([FromBody] Four four)
        {
            var result = await _fourService.Update(four);
            return result
                ? Ok(new { success = true, message = "✅ Mise à jour réussie." })
                : NotFound(new { success = false, message = "❌ Four introuvable." });
        }

        [HttpDelete("supprimer/{id}")]
        public async Task<IActionResult> Supprimer(int id)
        {
            var result = await _fourService.Delete(id);
            return result
                ? Ok(new { success = true, message = "🗑️ Supprimé avec succès." })
                : NotFound(new { success = false, message = "❌ Introuvable." });
        }


        [HttpGet("getfour/{refProduit}")]
        public async Task<IActionResult> GetFourByRefProduit(string refProduit)
        {
            var response = await _fourService.GetFourAvecNomByRefAsync(refProduit);
            if (response == null)
                return NotFound(new { message = "Aucun enregistrement trouvé pour ce prototype." });

            return Ok(response);
        
    }
}
}
