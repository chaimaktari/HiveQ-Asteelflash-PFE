using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Interfaces.ISerie.ICahier_de_Passasion;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using OfficeOpenXml;


namespace Asteel.ApplicationCore.Services.Serie.Cahier_de_Passasion
{
    public class DefautDetecteSerieService : IDefautDetecteSerieService
    {
        private readonly IDefautDetecteSerieRepository _repository;
        private readonly ISuiviParReferenceRepository _suiviRepo;
        private readonly KsmartExtractor _ksmartExtractor;

        public DefautDetecteSerieService(
            IDefautDetecteSerieRepository repository,
            ISuiviParReferenceRepository suiviRepo,
            KsmartExtractor ksmartExtractor)
        {
            _repository = repository;
            _suiviRepo = suiviRepo;
            _ksmartExtractor = ksmartExtractor;
        }
        //a suppr
        public async Task AjouterDefautsDepuisRefProduitAsync(string referanceCartes, FlashImportDefautDto dto)
        {
            var composants = _ksmartExtractor.ExtrairePourCarte(referanceCartes);
            var defauts = new List<DefautDetecteSerie>();

            // 🔎 Récupérer l'entité SuiviParReference associée
            var suivi = await _suiviRepo.GetByReferanceCartesAsync(referanceCartes);
            if (suivi == null)
                throw new Exception("❌ Référence carte non trouvée dans SuiviParReference.");

            foreach (var item in composants)
            {
                var defaut = new DefautDetecteSerie
                {
                    ReferanceCartes = referanceCartes,
                    RefComposant = item.RefComposant,
                    PartNumber = item.PartNumber,
                    Quantite = dto.Quantite,
                    Typologie = TypologieDefaut.Liste.FirstOrDefault(),
                    NumIntervention = dto.NumIntervention,
                    ActionPilote = dto.Actions,
                    Commentaire = dto.Commentaire,
                    HeureDetection = DateTime.Now,
                    SuiviParReferenceId = suivi.Id // ✅ association à SuiviParReference
                };

                defauts.Add(defaut);
            }

            await _repository.AddRangeAsync(defauts);
        }

        public async Task AjouterDefautUniqueAsync(string refCarte, FlashImportDefautDto dto, int userMatricule)
        {
            // 1. Définir le chemin exact
            var cheminBase = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "DefautsDetectes");
            var cheminFichier = Path.Combine(cheminBase, "defauts_detectes.xlsx");

            // 2. Vérification complète
            if (!Directory.Exists(cheminBase))
            {
                throw new Exception($"Dossier introuvable: {cheminBase}");
            }

            if (!File.Exists(cheminFichier))
            {
                var fichiers = Directory.GetFiles(cheminBase);
                throw new Exception($"⛔ Fichier Excel manquant. Contenu du dossier : {string.Join(", ", fichiers)}");
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            Console.WriteLine($"📂 Chemin complet du fichier : {cheminFichier}");
            using var package = new ExcelPackage(new FileInfo(cheminFichier));

            Console.WriteLine($"📄 Feuilles trouvées dans le fichier : {package.Workbook.Worksheets.Count}");
            foreach (var feuilleDebug in package.Workbook.Worksheets)
                Console.WriteLine($"➡️ Feuille : '{feuilleDebug.Name}'");

            var feuille = package.Workbook.Worksheets
                .FirstOrDefault(f => string.Equals(f.Name?.Trim(), refCarte?.Trim(), StringComparison.OrdinalIgnoreCase));

            if (feuille == null)
            {
                var toutesFeuilles = string.Join(", ", package.Workbook.Worksheets.Select(f => $"'{f.Name}'"));
                throw new Exception($"❌ Feuille '{refCarte}' introuvable. Feuilles disponibles : {toutesFeuilles}");
            }

            bool existe = false;
            int row = 2;
            while (feuille.Cells[row, 1].Value != null)
            {
                var refExcel = feuille.Cells[row, 1].Text.Trim();
                var partExcel = feuille.Cells[row, 2].Text.Trim();

                if (refExcel == dto.RefComposant && partExcel == dto.PartNumber)
                {
                    existe = true;
                    break;
                }

                row++;
            }

            if (!existe)
                throw new Exception("❌ Le composant spécifié n'existe pas pour cette carte dans la feuille Excel.");

            var suivi = await _suiviRepo.GetByReferanceCartesAsync(refCarte);
            if (suivi == null)
                throw new Exception("❌ Référence carte introuvable dans la base de données.");

            var typologie = dto.Typologie;

            // ✅ Vérifie que la typologie est dans la liste autorisée
            if (!string.IsNullOrWhiteSpace(typologie) && !TypologieDefaut.Liste.Contains(typologie))
            {
                throw new Exception($"❌ Typologie '{typologie}' invalide. Valeurs autorisées : {string.Join(", ", TypologieDefaut.Liste)}");
            }

            var defaut = new DefautDetecteSerie
            {
                ReferanceCartes = refCarte,
                RefComposant = dto.RefComposant,
                PartNumber = dto.PartNumber,
                Quantite = dto.Quantite,
                Typologie = dto.Typologie ?? TypologieDefaut.Liste.FirstOrDefault() ?? "Autre",
                NumIntervention = dto.NumIntervention,
                ActionPilote = dto.Actions,
                Commentaire = dto.Commentaire,
                HeureDetection = DateTime.Now,
                SuiviParReferenceId = suivi.Id
            };

            await _repository.AddAsync(defaut);
        }
        //hethi 
        public async Task AjouterDefautsAsync(string refCarte, List<FlashImportDefautDto> dtos, int userMatricule)
        {
            var cheminBase = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", "DefautsDetectes");
            var cheminFichier = Path.Combine(cheminBase, "defauts_detectes.xlsx");

            if (!Directory.Exists(cheminBase))
                throw new Exception($"Dossier introuvable : {cheminBase}");

            if (!File.Exists(cheminFichier))
            {
                var fichiers = Directory.GetFiles(cheminBase);
                throw new Exception($"⛔ Fichier Excel manquant. Contenu du dossier : {string.Join(", ", fichiers)}");
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage(new FileInfo(cheminFichier));

            var feuille = package.Workbook.Worksheets
                .FirstOrDefault(f => string.Equals(f.Name?.Trim(), refCarte?.Trim(), StringComparison.OrdinalIgnoreCase));

            if (feuille == null)
            {
                var feuillesDispo = string.Join(", ", package.Workbook.Worksheets.Select(f => $"'{f.Name}'"));
                throw new Exception($"❌ Feuille '{refCarte}' introuvable. Feuilles disponibles : {feuillesDispo}");
            }

            var suivi = await _suiviRepo.GetByReferanceCartesAsync(refCarte);
            if (suivi == null)
                throw new Exception("❌ Référence carte introuvable dans la base de données.");

            var defautsAEnregistrer = new List<DefautDetecteSerie>();

            foreach (var dto in dtos)
            {
                // Vérifier si le couple (RefComposant, PartNumber) existe dans le fichier Excel
                bool existeDansFeuille = false;
                int row = 2;
                while (feuille.Cells[row, 1].Value != null)
                {
                    var refExcel = feuille.Cells[row, 1].Text.Trim();
                    var partExcel = feuille.Cells[row, 2].Text.Trim();

                    if (refExcel == dto.RefComposant && partExcel == dto.PartNumber)
                    {
                        existeDansFeuille = true;
                        break;
                    }
                    row++;
                }

                if (!existeDansFeuille)
                    throw new Exception($"❌ Composant '{dto.RefComposant}' - '{dto.PartNumber}' inexistant dans la feuille '{refCarte}'.");

                // Valider la typologie
                var typologie = dto.Typologie;
                if (!string.IsNullOrWhiteSpace(typologie) && !TypologieDefaut.Liste.Contains(typologie))
                    throw new Exception($"❌ Typologie '{typologie}' invalide. Valeurs autorisées : {string.Join(", ", TypologieDefaut.Liste)}");

                // Ajouter à la liste
                defautsAEnregistrer.Add(new DefautDetecteSerie
                {
                    ReferanceCartes = refCarte,
                    RefComposant = dto.RefComposant,
                    PartNumber = dto.PartNumber,
                    Quantite = dto.Quantite,
                    Typologie = typologie ?? TypologieDefaut.Liste.FirstOrDefault() ?? "Autre",
                    NumIntervention = dto.NumIntervention,
                    ActionPilote = dto.Actions,
                    Commentaire = dto.Commentaire,
                    HeureDetection = DateTime.Now,
                    SuiviParReferenceId = suivi.Id
                });
            }

            // Insertion en masse
            await _repository.AddRangeAsync(defautsAEnregistrer);
        }


    }
}
