using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.InterfacesService.ScoreCard;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Examen.WEB.Controlleur.ScoreCard
{
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    [Route("api/RebutAnnuel")]
    [ApiController]
    public class RebutAnnuelController : ControllerBase
    {
        private readonly ILogger<RebutAnnuelController> _logger;
        private readonly IRebutAnnuelService _service;


        public RebutAnnuelController(IRebutAnnuelService service, ILogger<RebutAnnuelController> logger)
        {
            _service = service;
            _logger = logger;
        }

        // POST: api/RebutAnnuel/ajouter
        [HttpPost("ajouter")]
        public async Task<IActionResult> AjouterOuMettreAJour([FromBody] RebutAnnuel model)
        {
            try
            {
                _logger.LogInformation("📥 Reçu une requête POST pour ajouter un RebutAnnuel.");

                if (model.ValeurCaEuros <= 0)
                {
                    _logger.LogWarning("⛔ Valeur du CA est invalide : {Ca}", model.ValeurCaEuros);
                    return BadRequest("❌ Valeur du chiffre d'affaires (CA) doit être > 0");
                }

                // Calcul automatique
                model.TauxRebutPourcent = Math.Round((model.ValeurRebutEuros / model.ValeurCaEuros) * 100, 2);

                var now = DateTime.Now;
                var cal = System.Globalization.CultureInfo.CurrentCulture.Calendar;
                model.Annee = now.Year;
                model.Mois = now.Month;
                model.Semaine = cal.GetWeekOfYear(now, System.Globalization.CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

                _logger.LogInformation("🧮 Données préparées : Année={Annee}, Mois={Mois}, Semaine={Semaine}, Rebut={Rebut}, CA={CA}, Taux={Taux}",
                    model.Annee, model.Mois, model.Semaine, model.ValeurRebutEuros, model.ValeurCaEuros, model.TauxRebutPourcent);

                await _service.AjouterOuMettreAJourAsync(model);

                _logger.LogInformation("✅ RebutAnnuel enregistré en base.");
                return Ok(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de l'ajout du RebutAnnuel.");
                return StatusCode(500, $"❌ Erreur : {ex.Message}");
            }
        }
        [HttpPut("modifier")]
        public async Task<IActionResult> Modifier([FromBody] RebutAnnuel model)
        {
            if (model.ValeurCaEuros <= 0)
                return BadRequest("❌ La valeur du CA doit être > 0");

            model.TauxRebutPourcent = Math.Round((model.ValeurRebutEuros / model.ValeurCaEuros) * 100, 2);

            await _service.AjouterOuMettreAJourAsync(model); // ta méthode actuelle

            return Ok("✅ Rebut modifié");
        }




        // GET: api/RebutAnnuel
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.RecupererToutAsync();
            return Ok(data);
        }

        // DELETE: api/RebutAnnuel/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Supprimer(int id)
        {
            await _service.SupprimerAsync(id);
            return Ok("🗑️ Rebut supprimé avec succès");
        }

        // DELETE: api/RebutAnnuel/parAnnee/2025
        [HttpDelete("parAnnee/{annee}")]
        public async Task<IActionResult> SupprimerParAnnee(int annee)
        {
            await _service.SupprimerParAnneeAsync(annee);
            return Ok($"🗑️ Tous les rebuts pour {annee} supprimés");
        }
    }
}

