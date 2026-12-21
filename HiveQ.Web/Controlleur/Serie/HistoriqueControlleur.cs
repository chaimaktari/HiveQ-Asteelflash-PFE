using HiveQ.Core.Interfaces_Service.Serie.Cahier_de_Passasion;
using HiveQ.Core.Services.ProtoService;
using Microsoft.AspNetCore.Mvc;

namespace HiveQ.Web.Controlleur.Serie
{
    [ApiController]
    [Route("api/Historique")]
    public class HistoriqueControlleur : ControllerBase
    {

        private readonly ISuiviParReferenceService _service;

        public HistoriqueControlleur(ISuiviParReferenceService service)
        {
            _service = service;
        }


        //pr search par ref pour suivie par referance
        [HttpGet("par-reference/{reference}")]
        public async Task<IActionResult> GetByReference(string reference)
        {
            var result = await _service.ObtenirParReferenceAvecUserAsync(reference);
            return Ok(result);
        }
        //Pr get by user 


    }
}
