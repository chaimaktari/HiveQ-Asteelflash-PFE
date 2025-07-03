using Asteel.ApplicationCore.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Examen.WEB.Controlleur
{
    [Authorize(Policy = "JwtPolicy")]
    [Route("api/etapes")]
    [ApiController]
    public class EtapesCmsController : ControllerBase
    {
        private readonly IEtapesCmsService _etapesCmsService;

        public EtapesCmsController(IEtapesCmsService etapesCmsService)
        {
            _etapesCmsService = etapesCmsService;
        }

        [HttpGet("{refProduit}/complet")]
[Authorize(Roles = "ADMIN,ING_QUALITE")]
public async Task<IActionResult> EstCompletPourPreserie(string refProduit)
{
    var (success, complet) = await _etapesCmsService.EstCompletPourPreserieAsync(refProduit);

    if (!success)
        return BadRequest(new { success = false, message = "❌ Erreur lors de la vérification des étapes CMS." });

    return Ok(new
    {
        success = true,
        complet = complet,
        message = complet
            ? "✅ Toutes les étapes obligatoires sont complètes."
            : "❌ Certaines étapes CMS sont encore incomplètes.",
        etapesManquantes = _etapesCmsService.EtapesManquantes
    });
}

    }
}
