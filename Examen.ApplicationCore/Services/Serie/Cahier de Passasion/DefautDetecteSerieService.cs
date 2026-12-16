using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Interfaces.ISerie.ICahier_de_Passasion;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using OfficeOpenXml;
using System.Globalization;


namespace Asteel.ApplicationCore.Services.Serie.Cahier_de_Passasion
{
    public class DefautDetecteSerieService : IDefautDetecteSerieService
    {
        private readonly IDefautDetecteSerieRepository _repository;
        private readonly ISuiviParReferenceRepository _suiviRepo;
        private readonly KsmartExtractor _ksmartExtractor;
        private readonly ITopDefautsRepository _topRepo;
        private readonly IGestionProduitsRepository _gestionProduitsRepo;

        public DefautDetecteSerieService(
            IDefautDetecteSerieRepository repository,
            ISuiviParReferenceRepository suiviRepo,
            KsmartExtractor ksmartExtractor,
            ITopDefautsRepository topRepo,
            IGestionProduitsRepository gestionProduitsRepo)  
        {
            _repository = repository;
            _suiviRepo = suiviRepo;
            _ksmartExtractor = ksmartExtractor;
            _topRepo = topRepo;
            _gestionProduitsRepo = gestionProduitsRepo;  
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
        // a supr nrmlt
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
        /*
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
                    SuiviParReferenceId = suivi.Id,
                    ImageBase64 = dto.ImageBase64
                });
            }

            // Insertion en masse
            await _repository.AddRangeAsync(defautsAEnregistrer);
            await MettreAJourTopDefautsPourMoisAsync(suivi.DateImport.Year, suivi.DateImport.Month);
        }
       */

        public async Task AjouterDefautsAsync(string refCarte, List<FlashImportDefautDto> dtos, int userMatricule)
        {
            // 🔁 Récupérer les références autorisées pour cette carte depuis la base
            var produit = await _gestionProduitsRepo.GetByReferanceCartesAsync(refCarte);
            if (produit == null)
                throw new Exception("❌ Référence carte introuvable dans la base de données.");

            var referencesValides = produit.ReferencesAssociees
                .Where(r => !string.IsNullOrWhiteSpace(r.PartNumber) && !r.PartNumber.Equals("SKIP", StringComparison.OrdinalIgnoreCase))
                .Select(r => new { r.Ref, r.PartNumber })
                .ToList();

            var suivi = await _suiviRepo.GetByReferanceCartesAsync(refCarte);
            if (suivi == null)
                throw new Exception("❌ Référence carte introuvable dans la table SuiviParReference.");

            var defautsAEnregistrer = new List<DefautDetecteSerie>();

            foreach (var dto in dtos)
            {
                // 🔍 Vérification du couple (RefComposant, PartNumber)
                bool existe = referencesValides.Any(r =>
                    r.Ref == dto.RefComposant &&
                    r.PartNumber == dto.PartNumber);

                if (!existe)
                    throw new Exception($"❌ Composant '{dto.RefComposant}' - '{dto.PartNumber}' inexistant dans la base pour la carte '{refCarte}'.");

                // ✅ Valider la typologie
                var typologie = dto.Typologie;
                if (!string.IsNullOrWhiteSpace(typologie) && !TypologieDefaut.Liste.Contains(typologie))
                    throw new Exception($"❌ Typologie '{typologie}' invalide. Valeurs autorisées : {string.Join(", ", TypologieDefaut.Liste)}");

                // ✅ Ajouter à la liste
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
                    SuiviParReferenceId = suivi.Id,
                    ImageBase64 = dto.ImageBase64
                });
            }

            // 💾 Enregistrement final
            await _repository.AddRangeAsync(defautsAEnregistrer);
            await MettreAJourTopDefautsPourMoisAsync(suivi.DateImport.Year, suivi.DateImport.Month);
        }

        public async Task SupprimerDefautAsync(int id)
        {
            var defaut = await _repository.GetByIdAsync(id);
            if (defaut == null)
                throw new Exception("❌ Défaut à supprimer introuvable.");

            await _repository.DeleteAsync(defaut);
        }
        //  Récupérer les défauts d'une carte
        public async Task<List<DefautDetecteSerie>> GetByReferanceCartesAsync(string refCarte)
        {
            return await _repository.GetByReferanceCartesAsync(refCarte);
        }

        //pr top defaut 
        public async Task MettreAJourTopDefautsPourMoisAsync(int annee, int mois)
        {
            var listeParMois = await _repository.GetTop5DefautsEtReferencesParMoisAsync();

            var item = listeParMois.FirstOrDefault(x => x.Annee == annee &&
                DateTime.ParseExact(x.Mois, "MMMM", CultureInfo.CurrentCulture).Month == mois);

            if (item == null)
                return;

            var existant = await _topRepo.GetByAnneeEtMoisAsync(annee, item.Mois);

            var nouveau = new TopDefauts
            {
                Annee = annee,
                Mois = item.Mois,
                DateGeneration = DateTime.Now,

                Top1Defaut = item.Top5Typologies.ElementAtOrDefault(0)?.Nom ?? "",
                QuantiteTop1Defaut = item.Top5Typologies.ElementAtOrDefault(0)?.SommeQuantite ?? 0,
                Top2Defaut = item.Top5Typologies.ElementAtOrDefault(1)?.Nom ?? "",
                QuantiteTop2Defaut = item.Top5Typologies.ElementAtOrDefault(1)?.SommeQuantite ?? 0,
                Top3Defaut = item.Top5Typologies.ElementAtOrDefault(2)?.Nom ?? "",
                QuantiteTop3Defaut = item.Top5Typologies.ElementAtOrDefault(2)?.SommeQuantite ?? 0,
                Top4Defaut = item.Top5Typologies.ElementAtOrDefault(3)?.Nom ?? "",
                QuantiteTop4Defaut = item.Top5Typologies.ElementAtOrDefault(3)?.SommeQuantite ?? 0,
                Top5Defaut = item.Top5Typologies.ElementAtOrDefault(4)?.Nom ?? "",
                QuantiteTop5Defaut = item.Top5Typologies.ElementAtOrDefault(4)?.SommeQuantite ?? 0,

                Top1Reference = item.Top5References.ElementAtOrDefault(0)?.Nom ?? "",
                QuantiteTop1Reference = item.Top5References.ElementAtOrDefault(0)?.SommeQuantite ?? 0,
                Top2Reference = item.Top5References.ElementAtOrDefault(1)?.Nom ?? "",
                QuantiteTop2Reference = item.Top5References.ElementAtOrDefault(1)?.SommeQuantite ?? 0,
                Top3Reference = item.Top5References.ElementAtOrDefault(2)?.Nom ?? "",
                QuantiteTop3Reference = item.Top5References.ElementAtOrDefault(2)?.SommeQuantite ?? 0,
                Top4Reference = item.Top5References.ElementAtOrDefault(3)?.Nom ?? "",
                QuantiteTop4Reference = item.Top5References.ElementAtOrDefault(3)?.SommeQuantite ?? 0,
                Top5Reference = item.Top5References.ElementAtOrDefault(4)?.Nom ?? "",
                QuantiteTop5Reference = item.Top5References.ElementAtOrDefault(4)?.SommeQuantite ?? 0
            };

            if (existant != null)
            {
                nouveau.Id = existant.Id;
                await _topRepo.MettreAJourAsync(nouveau);
            }
            else
            {
                await _topRepo.AjouterAsync(nouveau);
            }
        }
        public async Task<List<DefautDetecteSerie>> GetDefautsParReferenceCarteAsync(string referenceCarte)
        {
            return await _repository.GetDefautsParReferenceCarteAsync(referenceCarte);
        }
    }
}
