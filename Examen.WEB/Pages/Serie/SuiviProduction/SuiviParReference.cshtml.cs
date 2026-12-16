using Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Asteel.ApplicationCore.InterfacesService.ISerie.ICahier_de_Passasion;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OfficeOpenXml;
using System.Security.Claims;

namespace Examen.WEB.Pages.Serie.SuiviProduction
{
    public class SuiviParReferenceModel : PageModel
    {
        private readonly ISuiviParReferenceService _service;
        private readonly IGestionProduitsService _gestionProduitsService;

        public string UserId { get; set; }

        public void UserOnGet()
        {
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        }
        public List<SuiviParReference> References { get; set; } = new();
        public List<string> NomsFeuilles { get; set; } = new();

        public SuiviParReferenceModel(
                  ISuiviParReferenceService service,
    IGestionProduitsService gestionProduitsService)
        {
            _service = service;
            _gestionProduitsService = gestionProduitsService;
        }


        [BindProperty(SupportsGet = true)]
        public string ReferanceCartes { get; set; } = string.Empty;
        public List<string> ReferencesDisponibles { get; set; } = new();

        public List<ReferenceDto> ReferencesImportees { get; set; } = new();
        public async Task OnGetAsync()
        {
            int matricule = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            References = await _service.ObtenirTousAsync(matricule);

            // 🔁 Remplacer l'ancien code EEPlus par récupération BD
            var produits = await _gestionProduitsService.GetAllAsync();
            ReferencesDisponibles = produits.Select(p => p.ReferanceCartes).Distinct().ToList();
        }


        //a supr de eeplus
        /*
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
    }*/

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
    }
    }