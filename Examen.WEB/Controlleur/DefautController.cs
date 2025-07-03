using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur
{
    [Route("api/EI")]
    // [Authorize(Policy = "JwtPolicy")]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]

    [ApiController]
    //[Authorize]
    public class DefautController : ControllerBase
    {
        private readonly IDefautService _defautService;

        public DefautController(IDefautService defautService)
        {
            _defautService = defautService;
        }

        [Authorize(Roles = "TECHNICIENNE")]
        [HttpPost("ajouter/{refProduit}")]
        public async Task<IActionResult> AjouterDefauts(string refProduit, [FromBody] List<AddDefautDetecteDto> defauts)
        {
            try
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                    return Unauthorized("❌ Utilisateur non identifié.");

                foreach (var dto in defauts)
                {
                    await _defautService.AjouterDefautAsync(refProduit, userMatricule, dto);
                }

                return Ok(new { message = "✅ Tous les défauts ont été ajoutés avec succès." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest($"❌ Erreur : {ex.Message}");
            }
        }



        // 🔍 GET : api/EI/byRefProduit/REF123
        [HttpGet("byRefProduit/{refProduit}")]
        public async Task<IActionResult> GetByRefProduit(string refProduit)
        {
            var result = await _defautService.GetByRefProduitAsync(refProduit);
            return Ok(result);
        }

        // 🗑 DELETE : api/EI/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Supprimer(int id)
        {
            await _defautService.SupprimerAsync(id);
            return Ok(new { message = "Défaut supprimé avec succès." });
        }

        // ✏ PUT : api/EI/5
        [HttpPut("{id}")]
        public async Task<IActionResult> MettreAJour(int id, [FromBody] AddDefautDetecteDto dto)
        {
            await _defautService.MettreAJourAsync(id, dto);
            return Ok(new { message = "Défaut mis à jour avec succès." });
        }
    }
}
