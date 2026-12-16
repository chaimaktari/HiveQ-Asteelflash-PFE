using Asteel.ApplicationCore.InterfacesService.ScoreCard;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Examen.WEB.Controlleur.ScoreCard
{
    [ApiController]
    [Route("api/ppm")]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]

    public class PpmController : ControllerBase
    {
        private readonly IServiceCalculePpm _ppmService;

        public PpmController(IServiceCalculePpm ppmService)
        {
            _ppmService = ppmService;
        }

      
        [HttpDelete("delete-multiple")]
        public async Task<IActionResult> DeleteMultiple([FromBody] List<int> ids)
        {
            if (ids == null || !ids.Any())
                return BadRequest("Aucune ID fournie");

            await _ppmService.DeleteCalculPpmsAsync(ids);
            return Ok("Suppression effectuée");
        }

    }
}
