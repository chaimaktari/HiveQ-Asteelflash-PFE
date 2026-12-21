using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HiveQ.Core.Interfaces.IProto;
using HiveQ.Core.Record.Proto;
using System.Security.Claims;

namespace HiveQ.Web.Pages.Production
{
    [Authorize(Roles = "TECHNICIENNE")]
    public class MachineModel : PageModel
    {
        private readonly IMachineService _machineService;

        public MachineModel(IMachineService machineService)
        {
            _machineService = machineService;
        }

        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        [BindProperty]
        public bool Tracabilite { get; set; }

        public bool ShowModal { get; set; } = false;

        public void OnGet(string refProduit)
        {
            RefProduit = refProduit;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
            {
                ModelState.AddModelError("", "❌ Utilisateur non identifié.");
                return Page();
            }

            var dto = new AddMachineDto(Tracabilite);
            var (success, message) = await _machineService.AjouterMachine(RefProduit, dto, matricule);

            if (!success)
            {
                ModelState.AddModelError("", message);
                return Page();
            }

            ShowModal = true;
            return Page();
        }
    }
}
