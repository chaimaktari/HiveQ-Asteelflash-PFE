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
    [Route("api/aoi")]
    [ApiController]
    [Authorize]
    public class AoiController : ControllerBase
    {
        private readonly IAoiService _aoiService;

        public AoiController(IAoiService aoiService)
        {
            _aoiService = aoiService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> 
            GetAll() => Ok(await _aoiService.GetAllAoi());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var aoi = await _aoiService.GetAoiById(id);
            if (aoi == null) return NotFound();
            return Ok(aoi);
        }
        //add pr aoi 
        [HttpPost("ajouter/{refProduit}")]
        public async Task<IActionResult> Ajouter(string refProduit, [FromBody] AddAoiDto dto)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized();

            var success = await _aoiService.AjouterAoi(dto, refProduit, userMatricule);

            return success
                ? Ok(new { message = "✅ AOI ajoutée avec succès." })
                : BadRequest(new { message = "❌ Erreur lors de l'ajout de l'AOI." });
        }
        //affecter liste def par ingr 

        [HttpPost("affecter-defauts/{refProduit}")]
        public async Task<IActionResult> AffecterDefautsModele(string refProduit, [FromBody] AffecterDefautDto dto)
        {
            // 🔐 Récupération du matricule utilisateur connecté
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized("Utilisateur non authentifié.");

            var success = await _aoiService.AffecterDefautsModeleAsync(refProduit, dto, userMatricule);

            return success
                ? Ok(new { message = "✅ Liste des défauts affectée avec succès au prototype." })
                : BadRequest(new { message = "❌ Échec lors de l’affectation des défauts." });
        }



        [HttpPut("modifier")]
        public async Task<IActionResult> Modifier([FromBody] Aoi aoi)
        {
            var result = await _aoiService.UpdateAoi(aoi);
            return result ? Ok(new { success = true, message = "🔄 AOI mis à jour." }) : NotFound();
        }

        [HttpDelete("supprimer/{id}")]
        public async Task<IActionResult> Supprimer(int id)
        {
            var result = await _aoiService.DeleteAoi(id);
            return result ? Ok(new { success = true, message = "🗑️ AOI supprimé." }) : NotFound();
        }

        [HttpGet("getAll/{refProduit}")]
        //get details 
        public async Task<IActionResult> GetAll(string refProduit)
        {
            var result = await _aoiService.GetAllAoiAvecNomByRefAsync(refProduit);
            if (result == null)
                return NotFound("Aucun enregistrement trouvé");

            return Ok(result);
        }

        [HttpGet("{refProduit}/complet")]
        //pr verifier si tt les etapes de rx sont terminer
    public async Task<IActionResult> EstCompletAoi(string refProduit)
    {
        var (success, complet) = await _aoiService.EstCompletAoi(refProduit);

        if (!success)
            return BadRequest(new { success = false, message = "❌ Erreur lors de la vérification AOI." });

        return Ok(new { success = true, complet });
    }
    }
    }
