using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
/*
 * https://localhost:7176/BackOfficeAdmin/LaserBackOffice?refProduit=ACC574D1801P0S
 */
namespace Examen.WEB.Pages.BackOfficeAdmin
{
    [Authorize(Roles = "ADMIN,ING_QUALITE")]
    public class LaserBackOfficeModel : PageModel
    {
        private readonly ILaserService _laserService;

        public LaserBackOfficeModel(ILaserService laserService)
        {
            _laserService = laserService;
        }

        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        public List<LaserWithUserDto> Lasers { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(string refProduit)
        {
            if (string.IsNullOrWhiteSpace(refProduit))
            {
                return RedirectToPage("/Erreur/PageNonTrouvee");
            }

            RefProduit = refProduit;

            // Charger directement les Lasers ici
            Lasers = await _laserService.GetAllLaserByRefProduit(RefProduit);

            return Page();
        }
    }
}
