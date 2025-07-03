using Asteel.ApplicationCore.Interfaces.IProto;
using Microsoft.AspNetCore.Mvc;

namespace Examen.WEB.Controlleur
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
