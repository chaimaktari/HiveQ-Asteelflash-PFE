using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.Entities;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;

namespace Asteel.ApplicationCore.Services.ScoreCardService
{
    public class AuditFlashScoreService : IAuditFlashScoreService
    {
        private readonly IRepoAuditFlash _auditRepository;
        private readonly IBilanAuditFlashRepository _bilanRepository;

        public AuditFlashScoreService(IRepoAuditFlash auditRepository, IBilanAuditFlashRepository bilanRepository)
        {
            _auditRepository = auditRepository;
            _bilanRepository = bilanRepository;
        }

        public async Task SupprimerParIdAsync(int id)
        {
            await _bilanRepository.SupprimerAsync(id);
        }

        //  Suppression des bilans pour une ligne sur une date spécifique
        public async Task SupprimerBilansPourLigneAsync(string ligne, DateTime date)
        {
            var dateJour = date.Date.AddHours(6); // JOURNALIER
            var dateSemaine = GetDebutSemaine(dateJour); // HEBDOMADAIRE
            var dateMois = new DateTime(date.Year, date.Month, 1, 6, 0, 0); // MENSUEL

            await _bilanRepository.SupprimerParLigneEtDateAsync(ligne, dateJour);
            await _bilanRepository.SupprimerParLigneEtDateAsync(ligne, dateSemaine);
            await _bilanRepository.SupprimerParLigneEtDateAsync(ligne, dateMois);
        }

        //  Suppression complète pour une ligne (toutes périodes)
        public async Task SupprimerBilansPourLigneAsync(string ligne)
        {
            await _bilanRepository.SupprimerTousParLigneAsync(ligne);
        }

        // Calcul du début de semaine (lundi 6h)
        private DateTime GetDebutSemaine(DateTime date)
        {
            var jourReference = date.Date.AddHours(6);
            int joursDepuisLundi = jourReference.DayOfWeek == DayOfWeek.Sunday ? 6 : (int)jourReference.DayOfWeek - 1;
            return jourReference.AddDays(-joursDepuisLundi);
        }

        //  Compteur de réponses OK vs TOTAL pour un audit
        private (int total, int ok) CompterReponses(AuditFlash audit)
        {
            int total = 0, ok = 0;
            var props = audit.GetType().GetProperties().Where(p => p.PropertyType == typeof(bool?));

            foreach (var prop in props)
            {
                var valeur = (bool?)prop.GetValue(audit);
                if (valeur.HasValue)
                {
                    total++;
                    if (valeur.Value) ok++;
                }
            }

            return (total, ok);
        }

     
        public async Task CalculerJournalierAsync(DateTime date, string ligne)
        {
            try
            {
                var debut = date.Date.AddHours(6);
                var fin = debut.AddDays(1).AddMinutes(-1);

                Console.WriteLine($"🔍 Calcul journalier {ligne} : {debut:dd/MM/yyyy HH:mm}");

                if (await _bilanRepository.ExisteDejaAsync(ligne, debut, "JOURNALIER"))
                {
                    Console.WriteLine($"⚠️ Bilan journalier existe déjà pour {ligne} le {debut:dd/MM/yyyy}");
                    // ⚠️ IMPORTANT : On supprime et recalcule pour mise à jour progressive
                    await _bilanRepository.SupprimerParLigneEtDateAsync(ligne, debut);
                    Console.WriteLine($"🔄 Bilan existant supprimé, recalcul en cours...");
                }

                var audits = await _auditRepository.GetAuditsDansPlageAsync(debut, fin, ligne);

                if (audits == null || !audits.Any())
                {
                    Console.WriteLine($"⚠️ Aucun audit trouvé pour {ligne} le {debut:dd/MM/yyyy}");
                    return;
                }

                Console.WriteLine($"📊 {audits.Count()} audits trouvés pour {ligne}");

                var shiftsOrdonnes = new List<string> { "Matin", "Après-midi", "Nuit" };
                var scoresParShift = new Dictionary<string, decimal>();

                // Calculer le score pour chaque shift présent Score audit = (ok / total) × 100
                foreach (var shift in shiftsOrdonnes)
                {
                    var auditsShift = audits.Where(a => a.Shift == shift).ToList();

                    if (auditsShift.Any())
                    {
                        // Calcul du score pour ce shift (même logique que before : somme globale si même shift)
                        int totalReponses = 0, totalOk = 0;

                        foreach (var audit in auditsShift)
                        {
                            var (total, ok) = CompterReponses(audit);
                            totalReponses += total;
                            totalOk += ok;
                            Console.WriteLine($"   {shift} - Audit ID {audit.Id}: {ok}/{total}");
                        }

                        if (totalReponses > 0)
                        {
                            decimal scoreShift = Math.Round((decimal)totalOk / totalReponses * 100, 3);
                            scoresParShift[shift] = scoreShift;
                            Console.WriteLine($"📈 Score {shift}: {totalOk}/{totalReponses} = {scoreShift}%");
                        }
                    }
                }

                if (!scoresParShift.Any())
                {
                    Console.WriteLine($"⚠️ Aucun score calculable pour {ligne}");
                    return;
                }

                // 2️⃣ Calcul de la moyenne PROGRESSIVE des shifts complétés
                decimal scoreFinal = Math.Round(scoresParShift.Values.Average(), 3);
                int nbShiftsCompletes = scoresParShift.Count;

                Console.WriteLine($"📊 Shifts complétés: {string.Join(", ", scoresParShift.Select(kvp => $"{kvp.Key}={kvp.Value}%"))}");
                Console.WriteLine($"📈 Score journalier final {ligne}: {scoreFinal}% (moyenne de {nbShiftsCompletes} shifts)");

                var bilanJournalier = new BilanAuditFlash
                {
                    Ligne = ligne,
                    DateCalcul = debut,
                    Score = scoreFinal,
                    Type = "JOURNALIER"
                };

                await _bilanRepository.AjouterAsync(bilanJournalier);
                Console.WriteLine($"✅ Bilan journalier {ligne} ajouté : {scoreFinal}%");

                // 📝 Exemple de progression :
                // Shift 1 (Matin) : 40% → Score journalier = 40%
                // Shift 2 (Après-midi) : 53% → Score journalier = (40% + 53%) / 2 = 46.5%
                // Shift 3 (Nuit) : 23% → Score journalier = (40% + 53% + 23%) / 3 = 38.67%
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur calcul journalier {ligne} : {ex.Message}");
                throw;
            }
        }

        public async Task CalculerHebdomadaireAsync(DateTime date, string ligne)
        {
            try
            {
                var debutSemaine = GetDebutSemaine(date.Date.AddHours(6));
                var finSemaine = debutSemaine.AddDays(7);
                Console.WriteLine($"🔍 Calcul hebdomadaire {ligne} : {debutSemaine:dd/MM/yyyy} → {finSemaine.AddDays(-1):dd/MM/yyyy}");

                // Vérification d'existence
                if (await _bilanRepository.ExisteDejaAsync(ligne, debutSemaine, "HEBDOMADAIRE"))
                {
                    Console.WriteLine($"⚠️ Bilan hebdomadaire existe déjà pour {ligne}");
                    return;
                }

                // Récupérer tous les bilans journaliers de la semaine pour cette ligne
                var bilansJournaliers = await _bilanRepository.GetBilansDansIntervalleAsync(
                    debutSemaine, finSemaine, ligne, "JOURNALIER");

                if (bilansJournaliers == null || !bilansJournaliers.Any())
                {
                    Console.WriteLine($"⚠️ Aucun bilan journalier → pas de bilan hebdo pour {ligne}");
                    return;
                }

                // **MOYENNE PAR LIGNE** des scores journaliers
                decimal moyenneHebdo = Math.Round(bilansJournaliers.Average(b => b.Score), 3);
                Console.WriteLine($"📊 {bilansJournaliers.Count()} jours → Moyenne hebdo {ligne}: {moyenneHebdo}%");

                var bilanHebdo = new BilanAuditFlash
                {
                    Ligne = ligne,
                    DateCalcul = debutSemaine,
                    Score = moyenneHebdo,
                    Type = "HEBDOMADAIRE"
                };

                await _bilanRepository.AjouterAsync(bilanHebdo);
                Console.WriteLine($"✅ Bilan hebdomadaire {ligne} ajouté : {moyenneHebdo}%");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur calcul hebdomadaire {ligne} : {ex.Message}");
                throw;
            }
        }

        //  ============ CALCUL MENSUEL CORRIGÉ ============
        //  Moyenne des bilans journaliers du mois pour UNE ligne
        public async Task CalculerMensuelAsync(DateTime date, string ligne)
        {
            try
            {
                var debutMois = new DateTime(date.Year, date.Month, 1, 6, 0, 0);
                var finMois = debutMois.AddMonths(1);
                Console.WriteLine($"🔍 Calcul mensuel {ligne} : {debutMois:dd/MM/yyyy} → {finMois.AddDays(-1):dd/MM/yyyy}");

                // Vérification d'existence
                if (await _bilanRepository.ExisteDejaAsync(ligne, debutMois, "MENSUEL"))
                {
                    Console.WriteLine($"⚠️ Bilan mensuel existe déjà pour {ligne}");
                    return;
                }

                // Récupérer les bilans journaliers du mois pour cette ligne
                var bilansJournaliers = await _bilanRepository.GetBilansDansIntervalleAsync(
                    debutMois, finMois, ligne, "JOURNALIER");

                if (bilansJournaliers == null || !bilansJournaliers.Any())
                {
                    Console.WriteLine($"⚠️ Aucun bilan journalier → pas de bilan mensuel pour {ligne}");
                    return;
                }

                // **MOYENNE PAR LIGNE** des scores journaliers
                decimal moyenneMensuelle = Math.Round(bilansJournaliers.Average(b => b.Score), 3);
                Console.WriteLine($"📊 {bilansJournaliers.Count()} jours → Moyenne mensuelle {ligne}: {moyenneMensuelle}%");

                var bilanMensuel = new BilanAuditFlash
                {
                    Ligne = ligne,
                    DateCalcul = debutMois,
                    Score = moyenneMensuelle,
                    Type = "MENSUEL"
                };

                await _bilanRepository.AjouterAsync(bilanMensuel);
                Console.WriteLine($"✅ Bilan mensuel {ligne} ajouté : {moyenneMensuelle}%");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur calcul mensuel {ligne} : {ex.Message}");
                throw;
            }
        }

        //  ============ CALCULS GLOBAUX CORRIGÉS ============

        public async Task CalculerJournalierGlobalAsync(DateTime date)
        {
            try
            {
                var dateDebut = date.Date;
                var dateAvecHeure = dateDebut.AddHours(6);
                Console.WriteLine($"🌐 Calcul journalier GLOBAL-Lx : {dateAvecHeure:dd/MM/yyyy}");

                var tous = await _bilanRepository.GetAllAsync();

                // 🔄 Supprimer tous les GLOBAL-Lx existants pour ce jour
                var anciensGlobalLx = tous.Where(b =>
                    b.Type == "JOURNALIER" &&
                    b.Ligne.StartsWith("GLOBAL-") &&
                    b.DateCalcul == dateAvecHeure).ToList();

                foreach (var b in anciensGlobalLx)
                {
                    await _bilanRepository.SupprimerAsync(b.Id);
                    Console.WriteLine($"🗑️ Suppression ancien GLOBAL pour {b.Ligne}");
                }

                // 📥 Récupérer tous les bilans journaliers (hors GLOBAL)
                var bilansParLigne = tous
                    .Where(b => b.Type == "JOURNALIER" &&
                                !b.Ligne.StartsWith("GLOBAL") &&
                                b.DateCalcul.Date == dateDebut)
                    .GroupBy(b => b.Ligne);

                foreach (var groupe in bilansParLigne)
                {
                    string ligne = groupe.Key;
                    decimal moyenne = Math.Round(groupe.Average(b => b.Score), 3);
                    string ligneGlobale = $"GLOBAL-{ligne}";

                    await _bilanRepository.AjouterAsync(new BilanAuditFlash
                    {
                        Ligne = ligneGlobale,
                        DateCalcul = dateAvecHeure,
                        Score = moyenne,
                        Type = "JOURNALIER"
                    });

                    Console.WriteLine($"✅ GLOBAL-{ligne} = {moyenne}% ajouté");
                }

                if (!bilansParLigne.Any())
                {
                    Console.WriteLine("⚠️ Aucun bilan journalier pour générer les GLOBAL-Lx.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur calcul GLOBAL-Lx : {ex.Message}");
                throw;
            }
        }


        public async Task CalculerHebdomadaireGlobalAsync(DateTime date)
        {
            try
            {
                var debutSemaine = GetDebutSemaine(date.Date.AddHours(6));
                var finSemaine = debutSemaine.AddDays(7);

                Console.WriteLine($"🌐 Calcul hebdomadaire GLOBAL-Lx : {debutSemaine:dd/MM} → {finSemaine.AddDays(-1):dd/MM}");

                // 🔄 Supprimer anciens GLOBAL-Lx de cette semaine
                var anciens = await _bilanRepository.GetAllAsync();
                var anciensGlobalLx = anciens.Where(b =>
                    b.Type == "HEBDOMADAIRE" &&
                    b.Ligne.StartsWith("GLOBAL-") &&
                    b.DateCalcul == debutSemaine).ToList();

                foreach (var b in anciensGlobalLx)
                {
                    await _bilanRepository.SupprimerAsync(b.Id);
                    Console.WriteLine($"🗑️ Suppression ancien GLOBAL hebdo {b.Ligne}");
                }

                // 📥 Bilans journaliers (hors GLOBAL)
                var tous = await _bilanRepository.GetAllAsync();
                var bilansParLigne = tous
                    .Where(b => b.Type == "JOURNALIER"
                             && !b.Ligne.StartsWith("GLOBAL")
                             && b.DateCalcul >= debutSemaine
                             && b.DateCalcul < finSemaine)
                    .GroupBy(b => b.Ligne);

                foreach (var groupe in bilansParLigne)
                {
                    string ligne = groupe.Key;
                    decimal moyenne = Math.Round(groupe.Average(b => b.Score), 3);
                    string ligneGlobale = $"GLOBAL-{ligne}";

                    await _bilanRepository.AjouterAsync(new BilanAuditFlash
                    {
                        Ligne = ligneGlobale,
                        DateCalcul = debutSemaine,
                        Score = moyenne,
                        Type = "HEBDOMADAIRE"
                    });

                    Console.WriteLine($"✅ GLOBAL-{ligne} hebdo : {moyenne}%");
                }

                if (!bilansParLigne.Any())
                    Console.WriteLine("⚠️ Aucun bilan pour générer GLOBAL-Lx hebdo");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur GLOBAL hebdomadaire : {ex.Message}");
                throw;
            }
        }

        public async Task CalculerMensuelGlobalAsync(DateTime date)
        {
            try
            {
                var debutMois = new DateTime(date.Year, date.Month, 1, 6, 0, 0);
                var finMois = debutMois.AddMonths(1);

                Console.WriteLine($"🌐 Calcul mensuel GLOBAL-Lx : {debutMois:dd/MM} → {finMois.AddDays(-1):dd/MM}");

                // 🔄 Supprimer anciens GLOBAL-Lx de ce mois
                var anciens = await _bilanRepository.GetAllAsync();
                var anciensGlobalLx = anciens.Where(b =>
                    b.Type == "MENSUEL" &&
                    b.Ligne.StartsWith("GLOBAL-") &&
                    b.DateCalcul == debutMois).ToList();

                foreach (var b in anciensGlobalLx)
                {
                    await _bilanRepository.SupprimerAsync(b.Id);
                    Console.WriteLine($"🗑️ Suppression ancien GLOBAL mensuel {b.Ligne}");
                }

                // 📥 Bilans journaliers (hors GLOBAL)
                var tous = await _bilanRepository.GetAllAsync();
                var bilansParLigne = tous
                    .Where(b => b.Type == "JOURNALIER"
                             && !b.Ligne.StartsWith("GLOBAL")
                             && b.DateCalcul >= debutMois
                             && b.DateCalcul < finMois)
                    .GroupBy(b => b.Ligne);

                foreach (var groupe in bilansParLigne)
                {
                    string ligne = groupe.Key;
                    decimal moyenne = Math.Round(groupe.Average(b => b.Score), 3);
                    string ligneGlobale = $"GLOBAL-{ligne}";

                    await _bilanRepository.AjouterAsync(new BilanAuditFlash
                    {
                        Ligne = ligneGlobale,
                        DateCalcul = debutMois,
                        Score = moyenne,
                        Type = "MENSUEL"
                    });

                    Console.WriteLine($"✅ GLOBAL-{ligne} mensuel : {moyenne}%");
                }

                if (!bilansParLigne.Any())
                    Console.WriteLine("⚠️ Aucun bilan pour générer GLOBAL-Lx mensuel");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur GLOBAL mensuel : {ex.Message}");
                throw;
            }
        }

        //  ============ MÉTHODES DE RECALCUL (INCHANGÉES) ============

        // Recalcul complet pour UNE ligne spécifique
        public async Task RecalculerTousAsync(DateTime date, string ligne)
        {
            try
            {
                Console.WriteLine($"🔄 Recalcul complet pour {ligne} le {date:dd/MM/yyyy}");

                await CalculerJournalierAsync(date, ligne);
                await CalculerHebdomadaireAsync(date, ligne);
                await CalculerMensuelAsync(date, ligne);

                Console.WriteLine($"✅ Recalcul terminé pour {ligne}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur recalcul {ligne} : {ex.Message}");
                throw;
            }
        }

        // Recalcul GLOBAL CORRIGÉ (autonome)
        public async Task RecalculerGlobauxAsync(DateTime date)
        {
            try
            {
                Console.WriteLine($"🌐 Recalcul GLOBAL autonome le {date:dd/MM/yyyy}");

                // 🔧 Les méthodes globales sont maintenant auto-correctrices
                await CalculerJournalierGlobalAsync(date);
                await CalculerHebdomadaireGlobalAsync(date);
                await CalculerMensuelGlobalAsync(date);

                Console.WriteLine($"✅ Recalcul GLOBAL autonome terminé");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur recalcul GLOBAL : {ex.Message}");
                throw;
            }
        }

        // Recalcul COMPLET (toutes lignes + global) - AUTONOME
        public async Task RecalculerTousLignesEtGlobalAsync(DateTime date, List<string> lignes)
        {
            try
            {
                Console.WriteLine($"🔄 Recalcul COMPLET AUTONOME le {date:dd/MM/yyyy}");

                // 1. Recalculer chaque ligne individuellement
                foreach (var ligne in lignes)
                {
                    await RecalculerTousAsync(date, ligne);
                }

                // 2. Recalculer les globaux (maintenant auto-correcteurs)
                await RecalculerGlobauxAsync(date);

                Console.WriteLine($"✅ Recalcul COMPLET AUTONOME terminé");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur recalcul COMPLET : {ex.Message}");
                throw;
            }
        }

        //  ============ MÉTHODES DE RÉCUPÉRATION (INCHANGÉES) ============

        public async Task<List<BilanAuditFlash>> GetBilanJournalierAsync(string ligne)
        {
            return await _bilanRepository.GetParLigneEtTypeAsync(ligne, "JOURNALIER");
        }

        public async Task<List<BilanAuditFlash>> GetBilanHebdomadaireAsync(string ligne)
        {
            return await _bilanRepository.GetParLigneEtTypeAsync(ligne, "HEBDOMADAIRE");
        }

        public async Task<List<BilanAuditFlash>> GetBilanMensuelAsync(string ligne)
        {
            return await _bilanRepository.GetParLigneEtTypeAsync(ligne, "MENSUEL");
        }

        public async Task<List<BilanAuditFlash>> GetAllBilansAsync()
        {
            return await _bilanRepository.GetAllAsync();
        }
    }
}