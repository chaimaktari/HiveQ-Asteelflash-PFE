using Asteel.ApplicationCore.Domain.Entite;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using OfficeOpenXml;

namespace Examen.WEB.Pages.Serie.SuiviProduction
{
    public class DefautDetecterModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string? ReferanceCartes { get; set; }

        public List<LigneExcelDto> LignesExcel { get; private set; } = new();
        public List<string> Typologies { get; } = TypologieDefaut.Liste;

        public IActionResult OnGet()
        {
            if (string.IsNullOrWhiteSpace(ReferanceCartes))
            {
                Console.WriteLine("❌ Référence carte non fournie");
                return BadRequest("La référence de la carte est requise");
            }

            Console.WriteLine($"🔍 Recherche données pour la carte: {ReferanceCartes}");

            try
            {
                var cheminFichier = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "DefautsDetectes", "defauts_detectes.xlsx");
                Console.WriteLine($"📂 Chemin du fichier: {cheminFichier}");

                if (!System.IO.File.Exists(cheminFichier))
                {
                    Console.WriteLine("❌ Fichier Excel introuvable");
                    return NotFound("Fichier source des défauts introuvable");
                }

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using var package = new ExcelPackage(new FileInfo(cheminFichier));

                var feuille = package.Workbook.Worksheets
                    .FirstOrDefault(f => f.Name?.Trim().Equals(ReferanceCartes.Trim(), StringComparison.OrdinalIgnoreCase) ?? false);

                if (feuille == null)
                {
                    Console.WriteLine($"❌ Feuille '{ReferanceCartes}' non trouvée");
                    return NotFound($"Feuille pour la carte {ReferanceCartes} introuvable");
                }

                Console.WriteLine($"✅ Feuille trouvée: {feuille.Name}");

                LignesExcel = ParseFeuilleExcel(feuille);
                Console.WriteLine($"📊 {LignesExcel.Count} lignes valides extraites");

                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"💥 Erreur critique: {ex}");
                return StatusCode(500, "Une erreur interne est survenue");
            }
        }

        private List<LigneExcelDto> ParseFeuilleExcel(ExcelWorksheet feuille)
        {
            var lignes = new List<LigneExcelDto>();
            int row = 2; // Commence à la ligne 2 (ligne 1 = en-têtes)

            while (true)
            {
                var refComp = feuille.Cells[row, 1]?.Text?.Trim();
                var partNum = feuille.Cells[row, 2]?.Text?.Trim();

                if (string.IsNullOrEmpty(refComp))
                    break;


                if (!string.IsNullOrEmpty(partNum) && !partNum.Equals("SKIP", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"➕ Ajout: {refComp} - {partNum}");
                    lignes.Add(new LigneExcelDto(refComp, partNum));
                }
                else
                {
                    Console.WriteLine($"⏩ Ignoré: {refComp}");
                }
                row++;
            }

            return lignes;
        }

        public record LigneExcelDto(
            [property: JsonProperty("RefComposant")] string RefComposant,
            [property: JsonProperty("PartNumber")] string PartNumber);
    }
}