using System.Globalization;
using OfficeOpenXml;
using Microsoft.AspNetCore.Http;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;

public class KsmartExtractor
{
  public (int cartesKO, int goodPcb, int totalProduit, decimal fpy, decimal ppm, decimal ppmComposant, int ngPcb) ExtraireInfosDepuisFichier(IFormFile fichier)
{
    if (fichier == null || fichier.Length == 0)
        throw new ArgumentException("Fichier invalide.");

    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    using var stream = fichier.OpenReadStream();
    using var package = new ExcelPackage(stream);
    var feuille = package.Workbook.Worksheets[0];


    // 📌 Les valeurs se trouvent à la ligne 18
    int ligne = 18;
    int ligneM = 7;
    int ligneN = 9;

    // 📌 Lecture des cellules
    string fpyText = feuille.Cells[ligne, 4].Text.Replace("%", "").Trim();            // D18
    string totalProduitText = feuille.Cells[ligne, 6].Text.Replace(",", "").Trim();   // F18
    string cartesKOText = feuille.Cells[ligne, 12].Text.Replace(",", "").Trim();      // L18
    string goodPcbTexte = feuille.Cells[ligneN, 14].Text.Replace(",", "").Trim();     // N9
    string dpmoTexte = feuille.Cells[ligneM, 14].Text.Replace(",", "").Trim();        // N7
        string ngPcbText = feuille.Cells[18, 9].Text.Trim();           // I18
        string ngPcbNombre = ngPcbText.Split('(')[0].Trim();           // extrait la partie avant la parenthèse
        int.TryParse(ngPcbNombre, out int ngPcb);                      // convertit en entier
                                                                       // I18

        // 🧪 Debug
        Console.WriteLine($"📊 FPY='{fpyText}', Total='{totalProduitText}', KO='{cartesKOText}', NG PCB='{ngPcbText}'");

    // 📌 Conversion
    int.TryParse(cartesKOText, out int cartesKO);
    int.TryParse(goodPcbTexte, out int goodPcb);
    int.TryParse(totalProduitText, out int totalProduit);
    int.TryParse(dpmoTexte, out int dpmoComposant);
    

    decimal.TryParse(fpyText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal fpy);

    // 📌 Calcul PPM
    decimal ppm = (totalProduit > 0) ? ((decimal)ngPcb/ totalProduit) * 1_000_000m : 0;

    return (cartesKO, goodPcb, totalProduit, fpy, ppm, dpmoComposant, ngPcb);
}
    //pr comparer heur et date au suivi par ref
    /*public (string RefDansFichier, DateTime DateHeureDebut) LireReferenceEtHeure(IFormFile fichier)
     {
         if (fichier == null || fichier.Length == 0)
             throw new ArgumentException("Fichier invalide.");

         ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

         using var stream = fichier.OpenReadStream();
         using var package = new ExcelPackage(stream);
         var feuille = package.Workbook.Worksheets[0];

         // ✅ Lire la référence (ligne 18, colonne A)
         string refProduit = feuille.Cells["A18"].Text.Trim().Split('\n')[0];

         // ✅ Lire la date et l’heure (ligne 11, colonne D)
         string plageHoraire = feuille.Cells["D11"].Text.Trim(); 
         var debutStr = plageHoraire.Split('~')[0].Trim();      

         if (!DateTime.TryParse(debutStr, out var dateHeureDebut))
             throw new FormatException("❌ La date/heure de début est invalide.");

         return (refProduit, dateHeureDebut);
     }*/
    public (string RefDansFichier, DateTime DateHeureDebut) LireReferenceEtHeure(IFormFile fichier)
    {
        if (fichier == null || fichier.Length == 0)
            throw new ArgumentException("Fichier invalide.");

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var stream = fichier.OpenReadStream();
        using var package = new ExcelPackage(stream);
        var feuille = package.Workbook.Worksheets[0];

        // ✅ Lire la cellule A18 (référence brute)
        string brut = feuille.Cells["A18"].Text.Trim();

        // ✅ Nettoyer : garder uniquement la partie avant "TOP" ou "BOTTOM" (s’ils sont séparés)
        string refProduit = NettoyerReference(brut);

        // ✅ Lire la date et l’heure depuis D11
        string plageHoraire = feuille.Cells["D11"].Text.Trim(); // Ex: "2025-07-17 14:00 ~ 2025-07-17 15:00"
        var debutStr = plageHoraire.Split('~')[0].Trim();       // Extrait "2025-07-17 14:00"

        if (!DateTime.TryParse(debutStr, out var dateHeureDebut))
            throw new FormatException("❌ La date/heure de début est invalide (cellule D11).");

        return (refProduit, dateHeureDebut);
    }

    private static string NettoyerReference(string brut)
    {
        if (string.IsNullOrWhiteSpace(brut))
            return string.Empty;

        // Si le texte contient des espaces, on garde uniquement la première partie
        var mots = brut.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        return mots[0].Trim(); // "BSH800122724200S TOP" => "BSH800122724200S"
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
