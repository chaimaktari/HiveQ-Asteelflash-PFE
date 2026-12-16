using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.InterfacesService.ISerie.ICahier_de_Passasion;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using OfficeOpenXml;

namespace Examen.WEB.Pages.Serie.SuiviProduction
{
    public class DefautDetecterModel : PageModel
    {

        private readonly IGestionProduitsService _gestionProduitsService;

        public DefautDetecterModel(IGestionProduitsService gestionProduitsService)
        {
            _gestionProduitsService = gestionProduitsService;
        }

        [BindProperty(SupportsGet = true)]
        public string? ReferanceCartes { get; set; }

        public List<LigneExcelDto> LignesExcel { get; private set; } = new();
        public List<string> Typologies { get; } = TypologieDefaut.Liste;

        /*    public IActionResult OnGet() */
        public async Task<IActionResult> OnGet()
        {
            if (string.IsNullOrWhiteSpace(ReferanceCartes))
            {
                Console.WriteLine("❌ Référence carte non fournie");
                return BadRequest("La référence de la carte est requise");
            }

            Console.WriteLine($"🔍 Recherche données en base pour la carte: {ReferanceCartes}");

            try
            {
                // ✅ Appel de la bonne méthode ici
                var references = await _gestionProduitsService.GetReferencesByReferanceCartesAsync(ReferanceCartes);

                if (!references.Any())
                {
                    Console.WriteLine($"❌ Aucune référence trouvée pour : {ReferanceCartes}");
                    return NotFound($"Aucune référence trouvée pour la carte {ReferanceCartes}");
                }

                LignesExcel = references
                    .Where(r => !string.IsNullOrWhiteSpace(r.PartNumber) && !r.PartNumber.Equals("SKIP", StringComparison.OrdinalIgnoreCase))
                    .Select(r => new LigneExcelDto(r.Ref, r.PartNumber))
                    .ToList();

                Console.WriteLine($"📊 {LignesExcel.Count} lignes extraites depuis la base");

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