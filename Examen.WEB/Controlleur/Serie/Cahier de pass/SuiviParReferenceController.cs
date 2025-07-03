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
    [Route("api/suiviref")]
 //[Authorize(Policy = "JwtPolicy")]
   [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]

    public class SuiviParReferenceController : ControllerBase
    {

        private readonly ISuiviParReferenceService _service;

        public SuiviParReferenceController(ISuiviParReferenceService service)
        {
            _service = service;
        }
        [HttpPost("set")]
        public IActionResult SetLigne([FromBody] string ligne)
        {
            HttpContext.Session.SetString("LigneTravail", ligne);
            return Ok();
        }
        [HttpGet("verifier-shift-complet/{ligne}/{heureActuelle}")]
        public async Task<IActionResult> VerifierShiftComplet(string ligne, string heureActuelle)
        {
            var heure = TimeSpan.Parse(heureActuelle); // format "14:00"
            var ok = await _service.EstShiftPrecedentCompletParLigneAsync(ligne, heure);
            return Ok(new { complet = ok });
        }

        // POST: api/suiviref
        [HttpPost("ajouter")]
        public async Task<IActionResult> Ajouter([FromBody] AddSuiviParReferenceDto dto)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized("❌ Utilisateur non identifié.");

            try
            {
                await _service.AjouterInitialAsync(dto.ReferanceCartes, userMatricule, HttpContext);
                return Ok(new { message = "✅ Référence ajoutée avec succès" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { erreur = ex.Message });
            }
        }


        // PUT: api/suiviref/affecter
        [HttpPut("affecter-infos/{referanceCartes}")]
        public async Task<IActionResult> AffecterInfosDepuisFichierAsync(
     [FromRoute] string referanceCartes,
     [FromForm] IFormFile fichierKsmart,
     [FromForm] string heureDebut,
     [FromForm] string heureFin,
     [FromForm] int rebut)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized("❌ Utilisateur non identifié.");

            if (fichierKsmart == null || fichierKsmart.Length == 0)
                return BadRequest(new { erreur = "❌ Fichier KSMART invalide ou vide." });

            if (!TimeSpan.TryParse(heureDebut, out var hDebut) || !TimeSpan.TryParse(heureFin, out var hFin))
                return BadRequest(new { erreur = "❌ Format d'heure invalide. Utilisez HH:mm (ex: 08:30)" });

            try
            {
                await _service.AffecterInfosAsync(referanceCartes, fichierKsmart, userMatricule, hDebut, hFin);

                var suivi = await _service.ObtenirParReferenceAsync(referanceCartes);

                return Ok(new
                {
                    message = "✅ Données KSMART + horaires + rebut affectées avec succès.",
                    cartesKO = suivi.CartesKO,
                    totalProduit = suivi.TotalProduit,
                    ppm = suivi.PPM,
                    ppmComposant = suivi.PPM_Composant,
                    heureDebut = hDebut.ToString(@"hh\:mm"),
                    heureFin = hFin.ToString(@"hh\:mm"),
                    rebut = suivi.CartesKO
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erreur = $"❌ Erreur serveur : {ex.Message}" });
            }
        }

        [HttpPut("rebut/{RefCarte}")]
        public async Task<IActionResult> AjouterRebut(string RefCarte, [FromBody] int rebut)
        {
            int matricule = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            try
            {
                await _service.AffecterRebutAsync(RefCarte, rebut, matricule);
                return Ok(new { message = "✅ Rebut affecté avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"❌ Erreur : {ex.Message}" });
            }
        }

        // GET: api/suiviref
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.ObtenirTousAsync();
            return Ok(result);
        }

        // GET: api/suiviref/{ref}
        [HttpGet("{referanceCartes}")]
        public async Task<IActionResult> GetByRef(string referanceCartes)
        {
            var result = await _service.ObtenirParReferenceAsync(referanceCartes);
            if (result == null)
                return NotFound(new { message = "Référence introuvable" });

            return Ok(result);
        }

        // DELETE: api/suiviref/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Supprimer(int id)
        {
            await _service.SupprimerAsync(id);
            return Ok(new { message = "Suivi supprimé avec succès" });
        }


        [HttpGet("par-reference")]
        public async Task<IActionResult> GetByReferenceAsync(string reference)
        {
            if (string.IsNullOrWhiteSpace(reference))
            {
                // Retourner toutes les données si aucune référence n'est spécifiée
                var allData = await _service.GetAllRefAsync();
                return Ok(allData);
            }

            var result = await _service.ObtenirParReferenceAvecUserAsync(reference);
            return Ok(result);
        }

        [HttpGet("Getall")]
        public async Task<IActionResult> GetAllRefAsync()
        {
            var result = await _service.GetAllRefAsync();
            return Ok(result);
        }
    }
}