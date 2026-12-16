using Asteel.ApplicationCore.InterfacesService;
using Asteel.ApplicationCore.Record.Serie.historique;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Examen.WEB.Controlleur
{
   [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
   // [Authorize(Policy = "JwtPolicy")]
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("infos")]
        public async Task<IActionResult> GetInfos()
        {
            try
            {
                var fpy = await _dashboardService.CalculerFpyMensuelGlobalAsync();
                var rebut = await _dashboardService.GetRebutMensuelAsync();
                var defauts = await _dashboardService.CountDefautsDuMoisAsync();
                var ppm = await _dashboardService.GetPpmGlobalJournalierAsync();

                var dto = new DashboardDto(
                    FpyMensuel: fpy,
                    TauxRebut: rebut,
                    DefautsDetectes: defauts,
                 PpmJournalier: ppm
                );

                return Ok(dto);
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Erreur Dashboard : " + ex.Message);
                return StatusCode(500, "Erreur interne : " + ex.Message);
            }
        }

    }

}
