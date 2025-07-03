using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur
{
    
   [ApiController]
    [Authorize(Policy = "JwtPolicy")]
    [Route("api/machine")]
    //[Authorize(Roles = "TECHNICIENNE")]
    public class MachineController : ControllerBase
    {
        private readonly IMachineService _machineService;

        public MachineController(IMachineService machineService)
        {
            _machineService = machineService;
        }

        [HttpPost("{refProduit}")]
        public async Task<IActionResult> AjouterMachine(string refProduit, [FromBody] AddMachineDto dto)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
                return Unauthorized("❌ Utilisateur non identifié.");

            var (success, message) = await _machineService.AjouterMachine(refProduit, dto, matricule);

            return success
                ? Ok(new { success = true, message })
                : BadRequest(new { success = false, message });
        }
        [Authorize(Roles = "ING_QUALITE")]
        [HttpGet("getmachine/{refProduit}")]
        public async Task<IActionResult> GetMachineByRefProduit(string refProduit)
        {
            var machine = await _machineService.GetMachineDePoseAvecNomByRefAsync(refProduit);
            if (machine == null)
                return NotFound(new { message = "Aucun enregistrement trouvé pour ce prototype." });

            return Ok(machine);
        }

        [HttpGet("{refProduit}/complet")]
        [Authorize(Roles = "TECHNICIENNE")]
        public async Task<IActionResult> EstCompletMachine(string refProduit)
        {
            var (success, complet) = await _machineService.EstCompletMachine(refProduit);

            if (!success)
                return BadRequest(new { success = false, message = "❌ Erreur lors de la vérification AOI." });

            return Ok(new { success = true, complet });
        }

    }
}