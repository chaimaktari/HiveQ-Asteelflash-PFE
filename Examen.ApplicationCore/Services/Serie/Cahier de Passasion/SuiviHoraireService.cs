using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.Domain.Entite.serie.Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Record.Serie.historique;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace Asteel.ApplicationCore.Services.Serie.Cahier_de_Passasion
{
    public class SuiviHoraireService : ISuiviHoraireService
    {
        private readonly ISuiviHoraireRepository _repository;
        private readonly ISuiviParReferenceRepository _suiviParReferenceRepository;
        private readonly ILogger<SuiviHoraireService> _logger;
        private readonly KsmartExtractor _ksmartExtractor;
        private readonly IRepoCalculePpm _ppmRepo;
        private readonly ICalculePpmGlobalRepository _ppmGlobalRepo;
        private readonly IFpyMensuelRepository _fpyMensuelRepository;
      


        public SuiviHoraireService(
            ISuiviHoraireRepository repository,
            ISuiviParReferenceRepository suiviParReferenceRepository,
            ILogger<SuiviHoraireService> logger,
            KsmartExtractor ksmartExtractor,
            IRepoCalculePpm ppmRepo,
            ICalculePpmGlobalRepository ppmGlobalRepo,
            IFpyMensuelRepository fpyMensuelRepository)

        {
            _repository = repository;
            _suiviParReferenceRepository = suiviParReferenceRepository;
            _ksmartExtractor = ksmartExtractor;
            _logger = logger;
            _ppmRepo = ppmRepo;
            _ppmGlobalRepo = ppmGlobalRepo;
            _fpyMensuelRepository = fpyMensuelRepository;
        }

        public async Task<Dictionary<DateTime, List<CalculePpm>>> RegrouperParMoisAsync()
        {
            var ppms = await _ppmRepo.GetByFrequenceAsync("Mensuel");

            return ppms
                .GroupBy(p => new DateTime(p.DateDebut.Year, p.DateDebut.Month, 1, 6, 0, 0)) // 1er jour du mois à 06h
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        public async Task<Dictionary<DateTime, CalculePpmGlobal>> RegrouperGlobalParMoisAsync()
        {
            var globals = await _ppmGlobalRepo.GetByFrequenceAsync("Mensuel");

            return globals
                .ToDictionary(g => g.DateDebut, g => g);
        }

        public async Task<(Dictionary<DateTime, List<CalculePpm>>, Dictionary<DateTime, CalculePpmGlobal>)> RegrouperParSemaineAsync()
        {
            var ppms = await _ppmRepo.GetAllAsync();
            var globals = await _ppmGlobalRepo.GetAllAsync();

            var ppmsHebdo = ppms
                .Where(p => p.Frequence == "Hebdomadaire")
                .GroupBy(p => p.DateDebut)
                .ToDictionary(g => g.Key, g => g.ToList());

            var globalsHebdo = globals
                .Where(g => g.Frequence == "Hebdomadaire")
                .ToDictionary(g => g.DateDebut, g => g);

            return (ppmsHebdo, globalsHebdo);
        }

        public async Task RecalculerApresSuppressionAsync(string ligne, DateTime dateImport)
        {
            var dateShift = dateImport.Hour < 6
                ? dateImport.Date.AddDays(-1)
                : dateImport.Date;

            // 1. Recalcul PPM journalier (ligne)
            await CalculerPpmPourUnePeriodeAsync(ligne, dateShift);

            // 2. Recalcul global jour
            await CalculerPpmGlobalPourJourAsync(dateShift);

            // 3. Recalcul hebdo ligne + global
            var debutSemaine = GetLundi06h(dateShift);
            await CalculerPpmHebdoPourToutesLignesAsync(debutSemaine);
            await CalculerPpmGlobalPourSemaineAsync(debutSemaine);

            // 4. Recalcul mensuel ligne + global
            var debutMois = new DateTime(dateShift.Year, dateShift.Month, 1).AddHours(6);
            await CalculerPpmMensuelPourToutesLignesAsync(debutMois);
            await CalculerPpmGlobalPourMoisAsync(debutMois);
        }


        //a suppr
        public async Task AjouterHoraireAsync(AddSuiviHoraireDto dto, string referanceCartes, int userMatricule, IFormFile fichierKpi)
        {
            var suiviParRef = await _suiviParReferenceRepository.GetByReferanceCartesAsync(referanceCartes);
            if (suiviParRef == null)
                throw new Exception("❌ Référence introuvable.");

            // 🧠 Extraction uniquement des champs utiles
            var (_, _, _, _, fpy, ppm, ppmComposant) = _ksmartExtractor.ExtraireInfosDepuisFichier(fichierKpi);

            var suiviHoraire = new SuiviHoraire
            {
                SuiviParReferenceId = suiviParRef.Id,
                ReferanceCartes = suiviParRef.ReferanceCartes,
                HeureDebut = dto.HeureDebut,
                HeureFin = dto.HeureFin,
                Quantite = dto.Quantite,
                Defauts = dto.Defauts,

                PPM = ppm,
                FPY = fpy,
                // ✅ Calcul de PPMCarte manuellement
                PPMCarte = dto.Quantite > 0
            ? (decimal)dto.Defauts / dto.Quantite * 1_000_000
            : 0

            };


            await _repository.AddAsync(suiviHoraire);
        }


        public async Task<List<SuiviHoraire>> ObtenirParReferanceAsync(string referanceCartes)
        {
            var suivi = await _suiviParReferenceRepository.GetByReferanceCartesAsync(referanceCartes);
            if (suivi == null)
                throw new Exception("❌ Référence introuvable.");

            return await _repository.GetByRefProduitAsync(suivi.Id);
        }

        public async Task SupprimerAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }


        //methode 1 hethi shiha 

        public async Task<List<RecordSuiviHoraire>> RegrouperParCycle1hAsync()
        {
            var references = await _suiviParReferenceRepository.GetAllAsync();
            var resultats = new List<RecordSuiviHoraire>();
            var cyclesASauvegarder = new List<SuiviHoraire>();
            var datesLignesImpactees = new HashSet<(string, DateTime)>();

            if (!references.Any())
                return resultats;

            var idsExistants = await _repository.GetExistingReferenceIdsAsync();

            // 🗓️ Découpage des références par journée logique (06h à 06h)
            var groupesParJour = references
                .Where(r => r.HeureDebut != null && r.HeureFin != null)
                .GroupBy(r => r.DateImport.Hour < 6
                    ? r.DateImport.Date.AddDays(-1)
                    : r.DateImport.Date);

            foreach (var groupeJour in groupesParJour)
            {
                var dateShift = groupeJour.Key;

                var lignesDistinctes = groupeJour
                    .Where(x => !string.IsNullOrWhiteSpace(x.ligne))
                    .Select(x => x.ligne)
                    .Distinct();

                foreach (var ligne in lignesDistinctes)
                {
                    var ordered = groupeJour
                        .Where(x => x.ligne == ligne)
                        .OrderBy(x => x.HeureDebut)
                        .ToList();

                    if (!ordered.Any())
                        continue;

                    int index = 0;
                    while (index < ordered.Count)
                    {
                        var refCourante = ordered[index];
                        var heureDebutCycle = refCourante.HeureDebut;
                        var heureFinMax = heureDebutCycle.Add(TimeSpan.FromHours(1));

                        var refsDansCycle = ordered
                            .Skip(index)
                            .TakeWhile(r => r.HeureDebut < heureFinMax)
                            .ToList();

                        var debutCycle = refsDansCycle.Min(r => r.HeureDebut);
                        var finCycle = refsDansCycle.Max(r => r.HeureFin);

                        // ✅ Résultat affiché
                        resultats.Add(new RecordSuiviHoraire
                        {
                            Ligne = ligne,
                            Heure = $"{debutCycle:hh\\:mm}–{finCycle:hh\\:mm}",
                            References = new HashSet<string>(refsDansCycle.Select(r => r.ReferanceCartes ?? "-")),
                            CartesKO = refsDansCycle.Sum(r => r.CartesKO),
                            GoodPcb = refsDansCycle.Sum(r => r.GoodPcb),
                            ProduitTotal = refsDansCycle.Sum(r => r.TotalProduit),
                            PPM = Math.Round(refsDansCycle.Average(r => Convert.ToDouble(r.PPM)), 2),
                            PPM_Composant = Math.Round(refsDansCycle.Average(r => Convert.ToDouble(r.PPM_Composant)), 2),
                            FPY = Math.Round(refsDansCycle.Average(r => Convert.ToDouble(r.FPY)), 2),
                            DateImport = dateShift, //////////////////

                        });

                        // ➕ Sauvegarde en DB si cycle 1h exact
                        double totalMinutes = refsDansCycle.Sum(r => (r.HeureFin - r.HeureDebut).TotalMinutes);
                        if (Math.Abs(totalMinutes - 60) < 0.1)
                        {
                            var refNonEnregistree = refsDansCycle.FirstOrDefault(r => !idsExistants.Contains(r.Id));
                            if (refNonEnregistree != null)
                            {
                                datesLignesImpactees.Add((ligne, dateShift));

                                cyclesASauvegarder.Add(new SuiviHoraire
                                {
                                    Ligne = ligne,
                                    HeureDebut = debutCycle,
                                    HeureFin = finCycle,
                                    Quantite = refsDansCycle.Sum(r => r.TotalProduit),
                                    Defauts = refsDansCycle.Sum(r => r.CartesKO),
                                    GoodPcb = refsDansCycle.Sum(r => r.GoodPcb),
                                    PPM = Math.Round(refsDansCycle.Average(r => Convert.ToDecimal(r.PPM)), 2),
                                    PPM_Composant = Math.Round(refsDansCycle.Average(r => Convert.ToDecimal(r.PPM_Composant)), 2),
                                    FPY = Math.Round(refsDansCycle.Average(r => Convert.ToDecimal(r.FPY)), 2),
                                    ReferanceCartes = string.Join(" / ", refsDansCycle.Select(r => r.ReferanceCartes).Distinct()),
                                    SuiviParReferenceId = refNonEnregistree.Id,
                                    DateImport = refNonEnregistree.DateImport


                                });

                                idsExistants.Add(refNonEnregistree.Id);
                            }
                        }

                        index += refsDansCycle.Count;
                    }
                }
            }

            // 💾 Sauvegarde en DB + calcul global
            if (cyclesASauvegarder.Any())
            {
                await _repository.AddRangeAsync(cyclesASauvegarder);

                foreach ((string ligne, DateTime dateShift) in datesLignesImpactees)
                {
                    await CalculerPpmPourUnePeriodeAsync(ligne, dateShift);
                }
            }

            return resultats;
        }

        //ppm par jour pr chaq ligne
        public async Task CalculerPpmPourUnePeriodeAsync(string ligne, DateTime dateShift)
        {
            if (dateShift == default)
                return;

            await Task.Delay(200); // pour éviter conflit ou surchauffe

            var dateDebut = dateShift.Date.AddHours(6);
            var dateFin = dateDebut.AddHours(24);

            var references = await _suiviParReferenceRepository.GetByLigneAndDateAsync(ligne, dateDebut, dateFin);
            if (references == null || !references.Any())
                return;

            var quantiteProd = references.Sum(r => r.TotalProduit);
            var quantiteDefaut = references.Sum(r => r.CartesKO);
            var ppmLigne = quantiteProd > 0 ? ((decimal)quantiteDefaut / quantiteProd) * 1_000_000 : 0;

            var ppmExistante = await _ppmRepo.GetAsync(ligne, dateDebut, dateFin, "Journalier");

            if (ppmExistante != null)
            {
                ppmExistante.QuantiteProduite = quantiteProd;
                ppmExistante.QuantiteNotOk = quantiteDefaut;
                ppmExistante.PpmLigne = ppmLigne;

                await _ppmRepo.UpdateAsync(ppmExistante);
            }
            else
            {
                var ppm = new CalculePpm
                {
                    Ligne = ligne,
                    DateDebut = dateDebut,
                    DateFin = dateFin,
                    Frequence = "Journalier",
                    Date = dateDebut,
                    Mois = dateDebut.Month,
                    Annee = dateDebut.Year,
                    Semaine = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(dateDebut, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday),
                    QuantiteProduite = quantiteProd,
                    QuantiteNotOk = quantiteDefaut,
                    PpmLigne = ppmLigne,
                    SuiviParReferenceId = references.FirstOrDefault()?.Id
                };

                await _ppmRepo.AjouterAsync(ppm);
            }

            // ✅ Recalcul global quotidien
            await CalculerPpmGlobalPourJourAsync(dateShift);

            // ✅ Recalcul global hebdomadaire
            var lundi06h = GetLundi06h(dateDebut);
            await CalculerPpmHebdoPourToutesLignesAsync(lundi06h);
            await CalculerPpmGlobalPourSemaineAsync(lundi06h);



            // ✅ Recalcul global mensuel
            var debutMois = new DateTime(dateDebut.Year, dateDebut.Month, 1).AddHours(6);
            await CalculerPpmMensuelPourToutesLignesAsync(debutMois);
            await CalculerPpmGlobalPourMoisAsync(debutMois);
        }

        //calcul globale de chaq ligne par semaine
        public async Task CalculerPpmHebdoPourToutesLignesAsync(DateTime dateAny)
        {
            var dateDebut = GetLundi06h(dateAny);
            var dateFin = dateDebut.AddDays(7);

            _logger.LogInformation($"📊 Recalcul HEBDO PPM | Période = {dateDebut:dd/MM/yyyy HH:mm} → {dateFin:dd/MM/yyyy HH:mm}");

            await _ppmRepo.SupprimerParPeriodeEtFrequenceAsync(dateDebut, dateFin, "Hebdomadaire");

            var suivis = await _suiviParReferenceRepository.GetByDateRangeAsync(dateDebut, dateFin);
            if (!suivis.Any())
            {
                _logger.LogWarning("⛔ Aucun suivi trouvé pour cette semaine !");
                return;
            }

            var groupedByLigne = suivis.GroupBy(s => s.ligne);
            var inserts = new List<CalculePpm>();

            foreach (var group in groupedByLigne)
            {
                var ligne = group.Key;
                var totalProd = group.Sum(g => g.TotalProduit);
                var totalNok = group.Sum(g => g.CartesKO);
                var ppmLigne = totalProd > 0 ? Math.Round((decimal)totalNok / totalProd * 1_000_000, 2) : 0;

                _logger.LogInformation($"➡️ Ligne {ligne} | Prod = {totalProd}, NOK = {totalNok}, PPM = {ppmLigne}");

                inserts.Add(new CalculePpm
                {
                    Ligne = ligne,
                    DateDebut = dateDebut,
                    DateFin = dateFin,
                    Frequence = "Hebdomadaire",
                    Date = dateDebut,
                    Mois = dateDebut.Month,
                    Annee = dateDebut.Year,
                    Semaine = ISOWeek.GetWeekOfYear(dateDebut),
                    QuantiteProduite = totalProd,
                    QuantiteNotOk = totalNok,
                    PpmLigne = ppmLigne
                });
            }

            if (inserts.Any())
            {
                await _ppmRepo.AddRangeAsync(inserts);
                _logger.LogInformation($"✅ {inserts.Count} PPM hebdo insérés.");
            }

            await CalculerPpmGlobalPourSemaineAsync(dateDebut);
        }

        //calcul par mois de chaq ligne 
        public async Task CalculerPpmMensuelPourToutesLignesAsync(DateTime dateAny)
        {
            // 🔹 Obtenir le 1er jour du mois à 06h
            var dateDebut = new DateTime(dateAny.Year, dateAny.Month, 1).AddHours(6);
            // 🔸 Début du mois suivant à 06h
            var dateFin = dateDebut.AddMonths(1);

            _logger.LogInformation($"📊 Recalcul PPM MENSUEL | Période = {dateDebut:dd/MM/yyyy HH:mm} → {dateFin:dd/MM/yyyy HH:mm}");

            // 🔥 Supprimer les anciens enregistrements de cette période
            await _ppmRepo.SupprimerParPeriodeEtFrequenceAsync(dateDebut, dateFin, "Mensuel");

            // 📥 Récupérer les suivis dans la période
            var suivis = await _suiviParReferenceRepository.GetByDateRangeAsync(dateDebut, dateFin);
            if (!suivis.Any())
            {
                _logger.LogWarning("⛔ Aucun suivi trouvé pour ce mois !");
                return;
            }

            var groupedByLigne = suivis.GroupBy(s => s.ligne);
            var inserts = new List<CalculePpm>();

            foreach (var group in groupedByLigne)
            {
                var ligne = group.Key;
                var totalProd = group.Sum(g => g.TotalProduit);
                var totalNok = group.Sum(g => g.CartesKO);
                var ppmLigne = totalProd > 0 ? Math.Round((decimal)totalNok / totalProd * 1_000_000, 2) : 0;

                _logger.LogInformation($"➡️ Ligne {ligne} | TotalProd = {totalProd}, TotalNok = {totalNok}, PPM = {ppmLigne}");

                inserts.Add(new CalculePpm
                {
                    Ligne = ligne,
                    DateDebut = dateDebut,
                    DateFin = dateFin,
                    Frequence = "Mensuel",
                    Date = dateDebut,
                    Mois = dateDebut.Month,
                    Annee = dateDebut.Year,
                    Semaine = ISOWeek.GetWeekOfYear(dateDebut), // utile si besoin
                    QuantiteProduite = totalProd,
                    QuantiteNotOk = totalNok,
                    PpmLigne = ppmLigne
                });
            }

            if (inserts.Any())
            {
                await _ppmRepo.AddRangeAsync(inserts);
                _logger.LogInformation($"✅ {inserts.Count} PPM mensuel(s) insérés avec succès.");
            }

            //Recalculer le global du mois toutes les lignes 
            await CalculerPpmGlobalPourMoisAsync(dateDebut);
            //  Ajout du calcul FPY pour ce mois
          //  await RecalculerFpyMensuelAsync(dateDebut);

        }
        public async Task RecalculerFpyMensuelAsync(DateTime? dateRef = null)
        {
            var datePoint = dateRef ?? DateTime.Now;
            var mois = datePoint.Month;
            var annee = datePoint.Year;

            // 🔄 Période cible : du 1er du mois à 06h au mois suivant
            var dateDebut = new DateTime(annee, mois, 1, 6, 0, 0);
            var dateFin = dateDebut.AddMonths(1);

            // 🧹 Supprimer les FPY existants pour éviter doublons
            await _fpyMensuelRepository.SupprimerParPeriodeAsync(mois, annee);

            var allRefs = await _suiviParReferenceRepository.GetAllAsync();

            var refsDansPeriode = allRefs
                .Where(s => s.HeureDebut != default && s.HeureFin != default)
                .Select(s => new
                {
                    Ref = s,
                    DateHeureComplete = s.DateImport.Date.Add(s.HeureDebut)
                })
                .Where(x => x.DateHeureComplete >= dateDebut && x.DateHeureComplete < dateFin)
                .Select(x => x.Ref)
                .ToList();

            _logger.LogInformation("🔍 {0} suivis trouvés pour FPY {1}/{2}", refsDansPeriode.Count, mois, annee);

            if (!refsDansPeriode.Any())
            {
                _logger.LogWarning("⚠️ Aucun suivi trouvé pour FPY mensuel {0}/{1}", mois, annee);
                return;
            }

            var groupes = refsDansPeriode
                .Where(r => !string.IsNullOrWhiteSpace(r.ligne))
                .GroupBy(r => r.ligne);

            foreach (var g in groupes)
            {
                var ligne = g.Key;
                var goodPcb = g.Sum(r => r.GoodPcb);
                var totalCartes = g.Sum(r => r.TotalProduit);

                var fpy = totalCartes == 0
                    ? 0
                    : Math.Round((decimal)goodPcb / totalCartes * 100, 2);  // tout en decimal

                var entity = new FpyMensuel
                {
                    Ligne = ligne,
                    Mois = mois,
                    Annee = annee,
                    GoodPcb = goodPcb,
                    TotalCartes = totalCartes,
                    Fpy = fpy
                };
            

            await _fpyMensuelRepository.AddOrUpdateAsync(entity);
                _logger.LogInformation("📌 Ligne {0} → FPY = {1}%", ligne, fpy);
            }

            _logger.LogInformation("✅ FPY mensuel calculé et enregistré pour {0}/{1}", mois, annee);
        }

        //calcul par jour
        public async Task CalculerPpmGlobalPourJourAsync(DateTime dateShift)
        {
            var dateDebut = dateShift.Date.AddHours(6);
            var dateFin = dateDebut.AddHours(24);

            var ppmsDuJour = await _ppmRepo.GetAllByDateAsync(dateDebut, dateFin, "Journalier");
            if (ppmsDuJour == null || !ppmsDuJour.Any())
            {
                // 🗑️ S’il n’y a plus aucune ligne, supprimer l’ancien PPMGlobal
                var existant = await _ppmGlobalRepo.GetAsync(dateDebut, "Journalier");
                if (existant != null)
                {
                    await _ppmGlobalRepo.SupprimerAsync(existant.Id);
                }
                return;
            }

            var quantiteTotale = ppmsDuJour.Sum(p => p.QuantiteProduite);
            var defautTotal = ppmsDuJour.Sum(p => p.QuantiteNotOk);

            var ppmGlobalExistante = await _ppmGlobalRepo.GetAsync(dateDebut, "Journalier");

            if (ppmGlobalExistante != null)
            {
                ppmGlobalExistante.QuantiteProduiteTotale = quantiteTotale;
                ppmGlobalExistante.QuantiteNotOkTotale = defautTotal;
                ppmGlobalExistante.PpmGlobale = quantiteTotale > 0
                    ? ((decimal)defautTotal / quantiteTotale) * 1_000_000
                    : 0;

                await _ppmGlobalRepo.UpdateAsync(ppmGlobalExistante);
            }
            else
            {
                var ppmGlobal = new CalculePpmGlobal
                {
                    DateDebut = dateDebut,
                    DateFin = dateFin,
                    Frequence = "Journalier",
                    Date = dateDebut,
                    Mois = dateDebut.Month,
                    Annee = dateDebut.Year,
                    Semaine = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                        dateDebut,
                        CalendarWeekRule.FirstFourDayWeek,
                        DayOfWeek.Monday),
                    QuantiteProduiteTotale = quantiteTotale,
                    QuantiteNotOkTotale = defautTotal,
                    PpmGlobale = quantiteTotale > 0
                        ? ((decimal)defautTotal / quantiteTotale) * 1_000_000
                        : 0
                };

                await _ppmGlobalRepo.AjouterAsync(ppmGlobal);
            }
        }
        // calculPAR  semaine peux inmporte la ligne 
        public async Task CalculerPpmGlobalPourSemaineAsync(DateTime dateDebutSemaine)
        {
            var dateDebut = dateDebutSemaine.Date.AddHours(6); // Lundi 06h
            var dateFin = dateDebut.AddDays(7);                // Lundi suivant 06h

            // Récupère tous les calculs journaliers de la semaine (déjà stockés en DB)
            var journalier = await _ppmGlobalRepo.GetAllByDateAsync(dateDebut, dateFin, "Journalier");

            if (journalier == null || !journalier.Any())
            {
                // Si aucun journalier cette semaine → supprimer l'existant hebdo si existe
                var existant = await _ppmGlobalRepo.GetAsync(dateDebut, "Hebdomadaire");
                if (existant != null)
                    await _ppmGlobalRepo.SupprimerAsync(existant.Id);
                return;
            }

            var quantiteTotale = journalier.Sum(j => j.QuantiteProduiteTotale);
            var defautTotal = journalier.Sum(j => j.QuantiteNotOkTotale);

            var existantHebdo = await _ppmGlobalRepo.GetAsync(dateDebut, "Hebdomadaire");

            if (existantHebdo != null)
            {
                existantHebdo.QuantiteProduiteTotale = quantiteTotale;
                existantHebdo.QuantiteNotOkTotale = defautTotal;
                existantHebdo.PpmGlobale = quantiteTotale > 0
                    ? ((decimal)defautTotal / quantiteTotale) * 1_000_000
                    : 0;

                await _ppmGlobalRepo.UpdateAsync(existantHebdo);
            }
            else
            {
                var newHebdo = new CalculePpmGlobal
                {
                    DateDebut = dateDebut,
                    DateFin = dateFin,
                    Frequence = "Hebdomadaire",
                    Date = dateDebut,
                    Mois = dateDebut.Month,
                    Annee = dateDebut.Year,
                    Semaine = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                        dateDebut,
                        CalendarWeekRule.FirstFourDayWeek,
                        DayOfWeek.Monday),
                    QuantiteProduiteTotale = quantiteTotale,
                    QuantiteNotOkTotale = defautTotal,
                    PpmGlobale = quantiteTotale > 0
                        ? ((decimal)defautTotal / quantiteTotale) * 1_000_000
                        : 0
                };

                await _ppmGlobalRepo.AjouterAsync(newHebdo);
            
            
            }

        }

        //calcul globale par mois
        public async Task CalculerPpmGlobalPourMoisAsync(DateTime dateDansMois)
        {
            // 🕕 Début du mois à 06h
            var dateDebut = new DateTime(dateDansMois.Year, dateDansMois.Month, 1).AddHours(6);
            var dateFin = dateDebut.AddMonths(1); // Fin = début du mois suivant à 06h

            // 📦 Récupère les PPM journaliers dans ce mois
            var journalier = await _ppmGlobalRepo.GetAllByDateAsync(dateDebut, dateFin, "Journalier");

            if (journalier == null || !journalier.Any())
            {
                // ❌ S’il n’y a rien, supprimer l’ancien global mensuel
                var existant = await _ppmGlobalRepo.GetAsync(dateDebut, "Mensuel");
                if (existant != null)
                    await _ppmGlobalRepo.SupprimerAsync(existant.Id);
                return;
            }

            // 📊 Agrégation
            var quantiteTotale = journalier.Sum(j => j.QuantiteProduiteTotale);
            var defautTotal = journalier.Sum(j => j.QuantiteNotOkTotale);

            // 📌 Vérifie si un enregistrement existe déjà
            var existantMensuel = await _ppmGlobalRepo.GetAsync(dateDebut, "Mensuel");

            if (existantMensuel != null)
            {
                existantMensuel.QuantiteProduiteTotale = quantiteTotale;
                existantMensuel.QuantiteNotOkTotale = defautTotal;
                existantMensuel.PpmGlobale = quantiteTotale > 0
                    ? ((decimal)defautTotal / quantiteTotale) * 1_000_000
                    : 0;

                await _ppmGlobalRepo.UpdateAsync(existantMensuel);
            }
            else
            {
                var newMensuel = new CalculePpmGlobal
                {
                    DateDebut = dateDebut,
                    DateFin = dateFin,
                    Frequence = "Mensuel",
                    Date = dateDebut,
                    Mois = dateDebut.Month,
                    Annee = dateDebut.Year,
                    Semaine = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                        dateDebut,
                        CalendarWeekRule.FirstFourDayWeek,
                        DayOfWeek.Monday),
                    QuantiteProduiteTotale = quantiteTotale,
                    QuantiteNotOkTotale = defautTotal,
                    PpmGlobale = quantiteTotale > 0
                        ? ((decimal)defautTotal / quantiteTotale) * 1_000_000
                        : 0
                };

                await _ppmGlobalRepo.AjouterAsync(newMensuel);
            }
        }


        private DateTime GetLundi06h(DateTime date)
        {
            int jour = (int)date.DayOfWeek;
            if (jour == 0) jour = 7; // Dimanche = 7
            return date.Date.AddDays(1 - jour).AddHours(6);
        }
        public static DateTime GetDebutMois06h(DateTime date)
        {
            return new DateTime(date.Year, date.Month, 1, 6, 0, 0);
        }

        private static string FormatTimeRange(TimeSpan start, double totalMinutes)
        {
            var end = start.Add(TimeSpan.FromMinutes(totalMinutes));
            return $"{start:hh\\:mm}–{end:hh\\:mm}";
        }

      /*  
        public async Task CalculerFpyMensuelAsync()
        {
            var references = await _suiviParReferenceRepository.GetAllAsync();

            var fpyParMois = references
                .Where(r => r.DateImport != null && !string.IsNullOrWhiteSpace(r.ligne))
                .GroupBy(r => new { r.ligne, r.DateImport.Year, r.DateImport.Month })
                .Select(g => new FpyMensuel
                {
                    Ligne = g.Key.ligne,
                    Annee = g.Key.Year,
                    Mois = g.Key.Month,
                    GoodPcb = g.Sum(r => r.GoodPcb),
                    TotalCartes = g.Sum(r => r.TotalProduit),
                    Fpy = g.Sum(r => r.TotalProduit) == 0 ? 0 : Math.Round(
                        (double)g.Sum(r => r.GoodPcb) / g.Sum(r => r.TotalProduit) * 100, 2)
                });

            foreach (var fpy in fpyParMois)
            {
                await _fpyMensuelRepository.AddOrUpdateAsync(fpy);
            }
        }
      */
        public async Task<List<SuiviHoraireWithUserDto>> GetAllAsync()
        {
            return await _repository.GetAllHorairesAsync();
        }

       
     

     
    }

}
