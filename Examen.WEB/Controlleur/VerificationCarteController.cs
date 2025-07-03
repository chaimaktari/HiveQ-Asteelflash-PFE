using Asteel.ApplicationCore.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur
{
    [Route("api/carte")]
    [ApiController]
    // [Authorize(Policy = "JwtPolicy")]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class VerificationCarteController : ControllerBase
    {
        private readonly IVerificationCarteService _service;

        public VerificationCarteController(IVerificationCarteService service)
        {
            _service = service;
        }
        

        [HttpPost("ajouter/{refProduit}")]
        public async Task<IActionResult> AjouterVerification(string refProduit, [FromBody] string imageBase64)
        {
            // 🔐 Récupération du user connecté
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized("❌ Utilisateur non authentifié.");

            var success = await _service.AddVerificationAsync(imageBase64, userMatricule, refProduit);

            if (!success)
                return BadRequest(new { message = "❌ Données invalides ou incomplètes." });

            return Ok(new { message = "✅ Vérification ajoutée avec succès." });
        }
    


    [HttpGet("{refProduit}")]
        public async Task<IActionResult> GetByRefProduit(string refProduit)
        {
            var data = await _service.GetDetailsByRefProduitAsync(refProduit);
            if (data == null || !data.Any())
                return NotFound(new { message = "Aucune vérification trouvée pour cette référence." });

            return Ok(data);
        }
    }
}
