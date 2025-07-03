using Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OfficeOpenXml;
using System.Security.Claims;

namespace Examen.WEB.Pages.Serie.SuiviProduction
{
    public class SuiviParReferenceModel : PageModel
    {
        private readonly ISuiviParReferenceService _service;

        public List<SuiviParReference> References { get; set; } = new();
        public List<string> NomsFeuilles { get; set; } = new();

        public SuiviParReferenceModel(ISuiviParReferenceService service)
        {
            _service = service;
        }

        public async Task OnGetAsync()
        {
            int matricule = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            References = await _service.ObtenirTousAsync(matricule);

            var fichierPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "DefautsDetectes", "defauts_detectes.xlsx");
            if (System.IO.File.Exists(fichierPath))
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using var package = new ExcelPackage(new FileInfo(fichierPath));
                NomsFeuilles = package.Workbook.Worksheets.Select(f => f.Name).ToList();
            }
        }

        public async Task<IActionResult> OnPostImporterKsmartAsync(
     IFormFile fichierExcel,
     string RefCarte,
     string heureDebut,
     string heureFin)
        {
            int matricule = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (fichierExcel == null || fichierExcel.Length == 0)
                return Erreur("❌ Fichier non fourni.");
            if (string.IsNullOrWhiteSpace(RefCarte))
                return Erreur("❌ Référence carte manquante.");
            if (!TimeSpan.TryParse(heureDebut, out var hDebut))
                return Erreur("❌ Heure début invalide.");
            if (!TimeSpan.TryParse(heureFin, out var hFin))
                return Erreur("❌ Heure fin invalide.");

            try
            {
                await _service.AffecterInfosAsync(RefCarte, fichierExcel, matricule, hDebut, hFin);
                ViewData["Success"] = $"✅ Données importées pour {RefCarte}";
            }
            catch (Exception ex)
            {
                return Erreur($"❌ Erreur : {ex.Message}");
            }

            References = await _service.ObtenirTousAsync(matricule);
            return Page();
        }


        private IActionResult Erreur(string message)
        {
            ModelState.AddModelError(string.Empty, message);
            return Page();
        }
    
private async Task<IActionResult> ReloadPageAsync()
            {
                References = await _service.ObtenirTousAsync();
                return Page();
            }
        }
    }