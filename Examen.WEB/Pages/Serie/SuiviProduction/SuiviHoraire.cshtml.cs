using Asteel.ApplicationCore.Domain.Entite.serie.Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OfficeOpenXml;
using System.Security.Claims;

namespace Examen.WEB.Pages.Serie.SuiviProduction
{
    public class SuiviHoraireModel : PageModel
    {
        private readonly ISuiviHoraireService _service;

        [BindProperty(SupportsGet = true)]
        public string ReferanceCartes { get; set; }

        [BindProperty]
        public AddSuiviHoraireDto Form { get; set; }

        [BindProperty]
        public IFormFile FichierKpi { get; set; }

        public List<SuiviHoraire> Suivis { get; set; }

        public SuiviHoraireModel(ISuiviHoraireService service)
        {
            _service = service;
        }
        public List<string> NomsFeuilles { get; set; } = new();

        public async Task OnGetAsync()
        {

            Suivis = await _service.ObtenirParReferanceAsync(ReferanceCartes);

            var cheminFichier = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "DefautsDetectes", "defauts_detectes.xlsx");
            if (System.IO.File.Exists(cheminFichier))
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using var package = new ExcelPackage(new FileInfo(cheminFichier));

                NomsFeuilles = package.Workbook.Worksheets
                    .Where(f => !string.IsNullOrWhiteSpace(f.Name))
                    .Select(f => f.Name)
                    .ToList();
            }
        }


        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Suivis = await _service.ObtenirParReferanceAsync(ReferanceCartes);
                return Page();
            }

            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
            {
                ModelState.AddModelError("", "Utilisateur non identifié");
                return Page();
            }

            await _service.AjouterHoraireAsync(Form, ReferanceCartes, matricule, FichierKpi);
            return RedirectToPage(new { referanceCartes = ReferanceCartes });
        }

        public async Task<IActionResult> OnPostSupprimerAsync(int id)
        {
            await _service.SupprimerAsync(id);
            return RedirectToPage(new { referanceCartes = ReferanceCartes });
        }
    }

}
