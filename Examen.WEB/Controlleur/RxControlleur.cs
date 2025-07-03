using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Services.ProtoService;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur
{

    [Authorize(Policy = "JwtPolicy")]
    [Route("api/rx")]
    [ApiController]
    public class RxControlleur : ControllerBase
    {
        private readonly IRxService _rxService;

        public RxControlleur(IRxService rxService)
        {
            _rxService = rxService;
        }

       // [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        [HttpPost("add/{refProduit}")]
        public async Task<IActionResult> AddRx(string refProduit, [FromBody] AddRxDto dto)
        {
              var claim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (claim == null || !int.TryParse(claim.Value, out int matricule))
                    return Unauthorized("❌ Utilisateur non identifié.");

                var success = await _rxService.AddRxAsync(dto, matricule, refProduit);

                if (!success)
                    return BadRequest(new { message = "❌ Informations incomplètes pour un RX invalide." });

                return Ok(new { message = "✅ RX enregistré avec succès." });
            }


        [HttpGet("getrx/{refProduit}")]
        //get details du rx
        public async Task<IActionResult> GetRxByRefProduit(string refProduit)
        {
            var rx = await _rxService.GetAllRxAvecNomByRefAsync(refProduit);
            if (rx == null)
                return NotFound(new { message = "Aucun enregistrement RX trouvé pour ce prototype." });

            return Ok(rx);
        }

        [HttpGet("{refProduit}/complet")]
        //[Authorize(Roles = "TECHNICIENNE")]
        public async Task<IActionResult> EstCompletRx(string refProduit)
        {
            var (success, complet) = await _rxService.EstCompletRx(refProduit);

            if (!success)
                return BadRequest(new { success = false, message = "❌ Erreur lors de la vérification DEK." });

            return Ok(new { success = true, complet });
        }
    }
    }
