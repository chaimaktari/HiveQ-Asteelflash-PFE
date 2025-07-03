using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Derogation;
using Examen.ApplicationCore.Domain.Entite;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur
{
    [Route("/derogations")]
    [ApiController]
    
    public class DerogationController : ControllerBase
    {
        private readonly IDerogationService _derogationService;

        public DerogationController(IDerogationService derogationService)
        {
            _derogationService = derogationService;
        }

        // 🔽 Ajouter une dérogation
        [HttpPost("{refProduit}/AddDerogation/{etape}")]
        public async Task<IActionResult> Ajouter(string refProduit, string etape, [FromForm] AddDerogationDto dto)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized("Utilisateur non authentifié.");

            dto.RefProduit = refProduit;
            dto.Etape = etape;
            dto.DateDerogation = DateTime.UtcNow;

            var success = await _derogationService.AjouterDerogationAsync(userMatricule, dto);
            if (!success)
                return BadRequest("❌ Échec lors de l'ajout de la dérogation.");

            return Ok(new { message = "✅ Dérogation ajoutée avec succès." });
        }

        // 🔽 Modifier une dérogation
        [HttpPut("reference/{refDerog}")]
        public async Task<IActionResult> Modifier(int refDerog, [FromBody] UpdateDerogationDto dto)
        {
            var success = await _derogationService.MettreAJourDerogationAsync(refDerog, dto);
            if (!success)
                return NotFound("❌ Dérogation introuvable ou erreur de mise à jour.");

            return Ok(new { message = "✅ Dérogation mise à jour avec succès." });
        }

        // 🔽 Supprimer une dérogation
        [HttpDelete("{refProduit}/reference/{refDerog}")]
        public async Task<IActionResult> Supprimer(int DerogationReference)
        {
            var success = await _derogationService.SupprimerDerogationAsync(DerogationReference);
            if (!success)
                return NotFound("❌ Dérogation non trouvée.");

            return Ok(new { message = "✅ Dérogation supprimée." });
        }

        // 🔽 Liste des dérogations par prototype
        [HttpGet("{refProduit}")]
        public async Task<IActionResult> GetByProto(string refProduit)
        {
            var result = await _derogationService.ObtenirParRefProduitAsync(refProduit);
            return Ok(result);
        }

        // 🔽 Liste des dérogations par prototype + étape
        [HttpGet("{refProduit}/etape/{etape}")]
        public async Task<IActionResult> GetByEtape(string refProduit, string etape)
        {
            var result = await _derogationService.ObtenirParEtapeAsync(refProduit, etape);
            return Ok(result);
        }
    }
}
