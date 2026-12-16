using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Services.Serie.Cahier_de_Passasion;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur.Serie.Cahier_de_pass
{
    [ApiController]
  // [Authorize(Policy = "JwtPolicy")]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]

    [Route("api/suivihoraire")]
    public class SuiviHoraireController : ControllerBase
    {
        private readonly ISuiviHoraireService _service;
        private readonly ILogger<SuiviHoraireService> _logger;

        public SuiviHoraireController(ISuiviHoraireService service)
        {
            _service = service;
             ILogger<SuiviHoraireService> logger;
        }

        [HttpGet("cycles")]
        public async Task<ActionResult> GetCyclesParHeure()
        {
            try
            {
                var resultats = await _service.RegrouperParCycle1hAsync();

                // Formater les données pour l'affichage
                var cyclesFormates = resultats.Select(c => new {
                    ligne = c.Ligne,
                    heure = c.Heure,
                    dateImport = c.DateImport.ToString("yyyy-MM-dd"),
                    cartesKO = c.CartesKO,
                    goodPcb= c.GoodPcb,
                    produitTotal = c.ProduitTotal,
                    ppm = c.PPM, //carte
                    ppm_Composant= c.PPM_Composant,
                    fpy = c.FPY
                }).ToList();

                return Ok(new
                {
                    success = true,
                    data = cyclesFormates,
                    lastUpdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    erreur = $"Erreur lors du chargement des cycles horaires: {ex.Message}"
                });
            }
        }



        // POST: api/suivihoraire/{referanceCartes}
        [HttpPost("ajouter/{referanceCartes}")]
        [Authorize]
        public async Task<IActionResult> AjouterHoraire(string referanceCartes, [FromForm] AddSuiviHoraireDto dto, IFormFile fichierKpi)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized("❌ Utilisateur non identifié.");

            try
            {
                await _service.AjouterHoraireAsync(dto, referanceCartes, userMatricule, fichierKpi);
                return Ok(new { message = "✅ Suivi horaire ajouté avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { erreur = ex.Message });
            }
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

    }
}
