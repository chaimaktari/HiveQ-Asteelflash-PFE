using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Asteel.ApplicationCore.InterfacesService.ScoreCard;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Asteel.ApplicationCore.Record.ScoreCard;
using Asteel.ApplicationCore.Services.ScoreCardService;
using Asteel.ApplicationCore.Services.Serie.Cahier_de_Passasion;
using Examen.Infrastructure.Repository.RepoSerie.ScordCard;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur.ScoreCard
{
    [ApiController]
// [Authorize(Policy = "JwtPolicy")]
  [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    [Route("api/auditFlash")]
    public class AuditFlashController : ControllerBase
    {
        private readonly IServiceAuditFlash _service;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IAuditFlashScoreService _scoreService;
        private readonly ISuiviParReferenceService _suiviService;
        private readonly IRepoAuditFlash _repoAuditFlash; // ✅ Ajouté

      public AuditFlashController(
    IServiceAuditFlash service,
    IHttpContextAccessor httpContextAccessor,
    IAuditFlashScoreService scoreService,
    ISuiviParReferenceService suiviService,
    IRepoAuditFlash repoAuditFlash)
{
    _service = service;
    _httpContextAccessor = httpContextAccessor;
    _scoreService = scoreService;
    _suiviService = suiviService;
    _repoAuditFlash = repoAuditFlash;
}


        [HttpGet("tous")]
        public async Task<IActionResult> GetTous()
        {
            var audits = await _service.GetTousAsync();
            return Ok(audits);
        }

        [HttpGet("existe-pour-ligne-shift/{ligne}")]
        public async Task<ActionResult<bool>> ExistePourLigneShift(string ligne)
        {
            var existe = await _service.ExistePourLigneEtShiftActuelAsync(ligne);
            return Ok(existe);
        }


        // a suppr 

        [HttpGet("courant")]
        public async Task<ActionResult<UpdateAuditFlashDto>> GetDuMoisCourant()
        {
            var now = DateTime.Now;
            var result = await _service.GetAuditParMoisAsync(now.Year, now.Month);

            if (result is null)
                return NoContent(); // ou return NotFound();

            return Ok(result);
        }
      


        //pr ligne de travail
        [HttpPost("setLigne")]
        public IActionResult SetLigne([FromBody] string ligne)
        {
            HttpContext.Session.SetString("LigneTravail", ligne);
            return Ok();
        }


        [HttpPost("ajouter")]
        public async Task<IActionResult> AjouterAuditFlash([FromBody] AddAuditFlashDto dto)
        {
            try
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                    return Unauthorized("❌ Utilisateur non identifié.");

                var ligne = HttpContext.Session.GetString("LigneTravail");
                if (string.IsNullOrEmpty(ligne))
                    return BadRequest("❌ Ligne de travail non définie dans la session.");

                await _service.AjouterAsync(dto, userMatricule, ligne);

                // 🔁 Calculs auto
                await _scoreService.RecalculerTousAsync(DateTime.Now, ligne);
                await _scoreService.RecalculerGlobauxAsync(DateTime.Now);

                return Ok(new { success = true, message = "✅ Audit ajouté avec succès." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, erreur = $"Erreur interne : {ex.Message}" });
            }
        }
    



    [HttpPut("update")]
        public async Task<IActionResult> MettreAJourAuditFlash([FromBody] UpdateAuditFlashDto dto)
        {
            try
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                    return Unauthorized("❌ Utilisateur non identifié.");

                await _service.UpdateAsync(dto, userMatricule);
                return Ok(new { success = true, message = "✅ Audit mis à jour avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, erreur = $"❌ Erreur lors de la mise à jour : {ex.Message}" });
            }
        }
       
        [HttpDelete("supprimer/{date:datetime}")]
        public async Task<IActionResult> Supprimer(DateTime date)
        {
            try
            {
                await _service.SupprimerAuditAsync(date);
                return Ok("✅ Audit supprimé avec succès.");
            }
            catch (Exception ex)
            {
                return BadRequest($"❌ Erreur lors de la suppression : {ex.Message}");
            }
        }
        [HttpGet("mon-audit")]
        public async Task<IActionResult> GetMonAudit()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var matricule))
                return Unauthorized();

            var ligne = HttpContext.Session.GetString("LigneTravail");
            if (string.IsNullOrEmpty(ligne))
                return BadRequest("Ligne de travail non définie.");

            var audit = await _service.GetMonAuditAsync(ligne, matricule);

            if (audit == null)
                return NoContent(); // ✅ Corrige ici

            return Ok(audit);
        }
        [HttpGet("matricule")]
        public IActionResult GetMatricule()
        {
            var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return string.IsNullOrEmpty(id) ? Unauthorized() : Ok(id);
        }




    }
}
