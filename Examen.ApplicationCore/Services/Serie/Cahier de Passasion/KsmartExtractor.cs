using System.Globalization;
using OfficeOpenXml;
using Microsoft.AspNetCore.Http;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;

public class KsmartExtractor
{
    public (int cartesKO, int goodPcb, int totalProduit, decimal fpy, decimal ppm, decimal ppmComposant) ExtraireInfosDepuisFichier(IFormFile fichier)
    {
        if (fichier == null || fichier.Length == 0)
            throw new ArgumentException("Fichier invalide.");

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var stream = fichier.OpenReadStream();
        using var package = new ExcelPackage(stream);
        var feuille = package.Workbook.Worksheets[0];

        // 📌 Les valeurs se trouvent à la ligne 18
        int ligne = 18;
        int ligneM = 5;
        int ligneN = 9;

        // 📌 Lecture du texte brut des cellules
        string fpyText = feuille.Cells[ligne, 4].Text.Replace("%", "").Trim();       // D18
        string totalProduitText = feuille.Cells[ligne, 6].Text.Replace(",", "").Trim();
        string cartesKOText = feuille.Cells[ligne, 12].Text.Replace(",", "").Trim();     // K18
        string goodPcbTexte = feuille.Cells[ligneN, 14].Text.Replace(",", "").Trim();// pr goodpcb
        string dpmoTexte = feuille.Cells[ligneM, 14].Text.Replace(",", "").Trim();// pr DPMO

        // 🧪 Affichage pour debug
        Console.WriteLine($"📊 brut : FPY='{fpyText}', TotalProduit='{totalProduitText}', CartesKO='{cartesKOText}'");

        // 📌 Conversion sécurisée
        int.TryParse(cartesKOText, out int cartesKO);
        int.TryParse(goodPcbTexte, out int goodPcb);
        int.TryParse(totalProduitText, out int totalProduit);
        int.TryParse(dpmoTexte, out int dpmoComposant);

        decimal.TryParse(fpyText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal fpy);

        // 📌 Calcul du PPM
        decimal ppm = (totalProduit > 0) ? ((decimal)cartesKO / totalProduit) * 1_000_000m : 0;

        return (cartesKO, goodPcb, totalProduit, fpy, ppm, dpmoComposant);

    
}


    //cela pr deafut detectees 
    public List<DefautDetecteSerieDto> ExtrairePourCarte(string refCarte)
    {
        var chemin = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/upload/defautsDetectes/Ref Part Number Part Shape.xlsx");
        var resultats = new List<DefautDetecteSerieDto>();

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using var package = new ExcelPackage(new FileInfo(chemin));

        // 🔍 Recherche de la feuille portant le nom de la carte
        var feuille = package.Workbook.Worksheets.FirstOrDefault(f => f.Name == refCarte);
        if (feuille == null)
            throw new Exception($"❌ Feuille '{refCarte}' introuvable dans le fichier Excel.");

        int ligne = 2;
        while (feuille.Cells[ligne, 1].Value != null)
        {
            string refComposant = feuille.Cells[ligne, 1].Text.Trim();   // Ref.
            string partNumber = feuille.Cells[ligne, 2].Text.Trim();     // Part Number

            var dto = new DefautDetecteSerieDto
            {
                RefComposant = refComposant,
                PartNumber = partNumber
            };

            resultats.Add(dto);
            ligne++;
        }

        return resultats;
    }
}
