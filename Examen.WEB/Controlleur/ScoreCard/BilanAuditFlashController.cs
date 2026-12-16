using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Examen.WEB.Controlleur.ScoreCard
{
   
  [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
   //[Authorize(Policy = "JwtPolicy")]
    [Route("api/bilan-audit")]
    [ApiController]

    public class BilanAuditFlashController : ControllerBase
    {
        private readonly IAuditFlashScoreService _service;

        public BilanAuditFlashController(IAuditFlashScoreService service)
        {
            _service = service;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Supprimer(int id)
        {
            try
            {
                await _service.SupprimerParIdAsync(id);
                return NoContent(); // 204
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur lors de la suppression : {ex.Message}");
            }
        }


        [HttpGet("jour/{ligne}")]
        public async Task<IActionResult> GetJournalier(string ligne)
        {
            var result = await _service.GetBilanJournalierAsync(ligne);
            return Ok(result);
        }
    

        [HttpGet("hebdo/{ligne}")]
        public async Task<IActionResult> GetHebdo(string ligne)
        {
            var result = await _service.GetBilanHebdomadaireAsync(ligne);
            return Ok(result);
        }

        [HttpGet("mensuel/{ligne}")]
        public async Task<IActionResult> GetMensuel(string ligne)
        {
            var result = await _service.GetBilanMensuelAsync(ligne);
            return Ok(result);
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllBilansAsync();
            return Ok(result);
        }

    }

}
