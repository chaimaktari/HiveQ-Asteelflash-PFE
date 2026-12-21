using HiveQ.Core.Interfaces.IProto;
using Microsoft.AspNetCore.Mvc;

namespace HiveQ.Web.Controlleur
{
    [Route("api/etapes")]
    [ApiController]
    public class EtapeController : ControllerBase
    {
        private readonly IEtapeSuivanteService _service;

        public EtapeController(IEtapeSuivanteService service)
        {
            _service = service;
        }

        [HttpGet("manquante/{refProduit}")]
        public async Task<IActionResult> EtapeSuivante(string refProduit)
        {
            var etape = await _service.GetEtapeManquante(refProduit);
            return Ok(new { success = true, etape });
        }
    }

}
