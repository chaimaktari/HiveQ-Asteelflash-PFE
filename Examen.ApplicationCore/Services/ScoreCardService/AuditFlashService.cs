using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.Entities;
using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Asteel.ApplicationCore.InterfacesService.ScoreCard;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Asteel.ApplicationCore.Record.ScoreCard;
using Asteel.ApplicationCore.Record.ScoreCard.Asteel.ApplicationCore.InterfacesService.ScoreCard;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Asteel.ApplicationCore.Services.ScoreCardService
{
    public class AuditFlashService : IServiceAuditFlash
    {
        private readonly IRepoAuditFlash _repository;
        private readonly ISuiviParReferenceService _suiviService;
        private readonly IAuditFlashScoreService _scoreService;
        public AuditFlashService(
         IRepoAuditFlash repository,
         ISuiviParReferenceService suiviService,
         IAuditFlashScoreService scoreService)
        {
            _repository = repository;
            _suiviService = suiviService;
            _scoreService = scoreService;
        }
        public async Task<List<AuditFlash>> GetTousAsync()
        {
            return await _repository.GetAllAsync();
        }


        public async Task<bool> ExistePourLigneEtShiftActuelAsync(string ligne)
        {
            var now = DateTime.Now;
            var heure = now.TimeOfDay;

            // Shift
            string shift = (heure >= TimeSpan.FromHours(6) && heure < TimeSpan.FromHours(14)) ? "Matin"
                        : (heure >= TimeSpan.FromHours(14) && heure < TimeSpan.FromHours(22)) ? "Après-midi"
                        : "Nuit";

            // Date effective : si c’est la nuit, on considère que c’est le jour d’avant
            DateTime dateEffective = (heure >= TimeSpan.FromHours(22) || heure < TimeSpan.FromHours(6))
                ? now.Date.AddDays(-1)
                : now.Date;

            return await _repository.ExistePourLigneShiftAsync(dateEffective, shift, ligne);
        }

        public async Task AjouterAsync(AddAuditFlashDto dto, int matricule, string ligne)
        {
            var now = DateTime.Now;
            var heure = now.TimeOfDay;

            // 🕒 Shift détecté automatiquement depuis le service de suivi
            var (shiftActuel, _, _) = _suiviService.DetecterShiftActuel();

            // 📅 Détermination de la date effective selon le shift (SHIFT3 = veille)
            DateTime dateEffective = (heure >= TimeSpan.FromHours(22) || heure < TimeSpan.FromHours(6))
                ? now.Date.AddDays(-1)
                : now.Date;

            // 🔁 MODIFICATION : Vérification sans matricule (ligne + shift uniquement)
            bool existe = await _repository.ExistePourLigneShiftAsync(dateEffective, shiftActuel, ligne);
            if (existe)
                throw new InvalidOperationException($"❌ Un audit existe déjà pour le shift {shiftActuel}, ligne {ligne}, date {dateEffective:dd/MM}. Une seule personne par ligne/shift.");

            // 🧾 Création de l'audit
            var audit = new AuditFlash
            {
                Matricule = matricule,
                DateAudit = now,
                Annee = now.Year,
                Mois = now.Month,
                Semaine = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                    now, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday),
                Shift = shiftActuel,
                Ligne = ligne,
                //  Documentation
                Doc1_1 = dto.Doc1_1,
                Doc1_2 = dto.Doc1_2,
                Doc1_3 = dto.Doc1_3,
                Doc1_4 = dto.Doc1_4,
                Doc1_5 = dto.Doc1_5,
                Doc1_6 = dto.Doc1_6,
                Doc1_7 = dto.Doc1_7,

                // Qualification
                Qual2_1 = dto.Qual2_1,
                Qual2_2 = dto.Qual2_2,
                Qual2_3 = dto.Qual2_3,
                //  Matière
                Mat3_1 = dto.Mat3_1,
                Mat3_2 = dto.Mat3_2,
                Mat3_3 = dto.Mat3_3,
                Mat3_4 = dto.Mat3_4,
                Mat3_5 = dto.Mat3_5,
                Mat3_6 = dto.Mat3_6,
                Mat3_7 = dto.Mat3_7,
                Mat3_8 = dto.Mat3_8,
                Mat3_9 = dto.Mat3_9,

                //  Sécurité
                Secu4_1 = dto.Secu4_1,
                Secu4_2 = dto.Secu4_2,
                Secu4_3 = dto.Secu4_3,
                Secu4_4 = dto.Secu4_4,
                Secu4_5 = dto.Secu4_5,
                Secu4_6 = dto.Secu4_6,
                // Qualité
                Qual5_1 = dto.Qual5_1,
                Qual5_2 = dto.Qual5_2,
                Qual5_3 = dto.Qual5_3,
                Qual5_4 = dto.Qual5_4,
                Qual5_5 = dto.Qual5_5,
                Qual5_6 = dto.Qual5_6,
                Qual5_7 = dto.Qual5_7,
                Qual5_8 = dto.Qual5_8,
                Qual5_9 = dto.Qual5_9,
                Qual5_10 = dto.Qual5_10,
                //  ESD
                Esd6_1 = dto.Esd6_1,
                Esd6_2 = dto.Esd6_2,
                Esd6_3 = dto.Esd6_3,
                Esd6_4 = dto.Esd6_4,
                //  Moyens
                Moy7_1 = dto.Moy7_1,
                Moy7_2 = dto.Moy7_2,
                Moy7_3 = dto.Moy7_3,
                Moy7_4 = dto.Moy7_4,
                Moy7_5 = dto.Moy7_5,
                //  5S
                Cinq8_1 = dto.Cinq8_1,
                Cinq8_2 = dto.Cinq8_2,
                Cinq8_3 = dto.Cinq8_3,
                Cinq8_4 = dto.Cinq8_4,
                Cinq8_5 = dto.Cinq8_5,
                Cinq8_6 = dto.Cinq8_6,
                Cinq8_7 = dto.Cinq8_7,

                ActionsCorrectives = dto.ActionsCorrectives?
                    .Select(a => new ActionCorrectiveAudit
                    {
                        QuestionId = a.QuestionId,
                        Description = a.Description
                    }).ToList()
            };
            // Dans votre méthode AjouterAsync, remplacez la fin par :
         /*   var date = new DateTime(2025, 8, 3); // exemple
            var Ligne = "L1";

            // 🔁 Simule un audit "Nuit" si "Matin" existe déjà
            var auditFlash = new AuditFlash
            {
                Matricule = 3333,
                Ligne = ligne,
                Shift = "Nuit",
                DateAudit = DateTime.Now, // peu importe l’heure si tu fais dateEffective
                                     // toutes les réponses booléennes = true ou false
            };*/
            await _repository.AjouterAuditFlashAsync(audit);

            Console.WriteLine($"🔄 Déclenchement des calculs pour {ligne}...");

            // ✅ 1️⃣ Recalcul complet pour la ligne (JOURNALIER + HEBDO + MENSUEL)
            await _scoreService.RecalculerTousAsync(dateEffective, ligne);

            // ✅ 2️⃣ Mise à jour ou ajout de GLOBAL-Lx (journalier, hebdo, mensuel)
            await _scoreService.CalculerJournalierGlobalAsync(dateEffective);
            await _scoreService.CalculerHebdomadaireGlobalAsync(dateEffective);
            await _scoreService.CalculerMensuelGlobalAsync(dateEffective);

            Console.WriteLine($"✅ Tous les calculs terminés pour {ligne}");
        }

        public async Task<AuditFlash?> GetMonAuditAsync(string ligne, int matricule)
        {
            var now = DateTime.Now;
            var heure = now.TimeOfDay;

            // 🔁 Détection du shift
            var (shiftActuel, _, _) = _suiviService.DetecterShiftActuel();

            // 📆 Date effective liée au shift
            DateTime dateEffective = (heure >= TimeSpan.FromHours(22) || heure < TimeSpan.FromHours(6))
                ? now.Date.AddDays(-1)
                : now.Date;

            // 🔍 Récupération de l'audit
            var audit = await _repository.GetByDateLigneUserShiftAsync(dateEffective, ligne, shiftActuel, matricule);

            // ⛔ S'il est trop ancien (ex: plus de 12h), on le cache pour autoriser un nouveau audit
            if (audit != null && (now - audit.DateAudit).TotalHours > 12)
                return null;

            return audit;
        }


        public async Task<AuditFlashDto?> GetAuditParMoisAsync(int annee, int mois)
        {
            var audit = await _repository.GetAuditFlashParMoisAsync(annee, mois);
            if (audit == null) return null;

            return new AuditFlashDto
            {
                Annee = audit.Annee,
                Mois = audit.Mois,
                Semaine = audit.Semaine,
                DateAudit = audit.DateAudit,

                Doc1_1 = audit.Doc1_1,
                Doc1_2 = audit.Doc1_2,
                Doc1_3 = audit.Doc1_3,
                Doc1_4 = audit.Doc1_4,
                Doc1_5 = audit.Doc1_5,
                Doc1_6 = audit.Doc1_6,
                Doc1_7 = audit.Doc1_7,

                Qual2_1 = audit.Qual2_1,
                Qual2_2 = audit.Qual2_2,
                Qual2_3 = audit.Qual2_3,

                Mat3_1 = audit.Mat3_1,
                Mat3_2 = audit.Mat3_2,
                Mat3_3 = audit.Mat3_3,
                Mat3_4 = audit.Mat3_4,
                Mat3_5 = audit.Mat3_5,
                Mat3_6 = audit.Mat3_6,
                Mat3_7 = audit.Mat3_7,
                Mat3_8 = audit.Mat3_8,
                Mat3_9 = audit.Mat3_9,

                Secu4_1 = audit.Secu4_1,
                Secu4_2 = audit.Secu4_2,
                Secu4_3 = audit.Secu4_3,
                Secu4_4 = audit.Secu4_4,
                Secu4_5 = audit.Secu4_5,
                Secu4_6 = audit.Secu4_6,

                Qual5_1 = audit.Qual5_1,
                Qual5_2 = audit.Qual5_2,
                Qual5_3 = audit.Qual5_3,
                Qual5_4 = audit.Qual5_4,
                Qual5_5 = audit.Qual5_5,
                Qual5_6 = audit.Qual5_6,
                Qual5_7 = audit.Qual5_7,
                Qual5_8 = audit.Qual5_8,
                Qual5_9 = audit.Qual5_9,
                Qual5_10 = audit.Qual5_10,

                Esd6_1 = audit.Esd6_1,
                Esd6_2 = audit.Esd6_2,
                Esd6_3 = audit.Esd6_3,
                Esd6_4 = audit.Esd6_4,

                Moy7_1 = audit.Moy7_1,
                Moy7_2 = audit.Moy7_2,
                Moy7_3 = audit.Moy7_3,
                Moy7_4 = audit.Moy7_4,
                Moy7_5 = audit.Moy7_5,

                Cinq8_1 = audit.Cinq8_1,
                Cinq8_2 = audit.Cinq8_2,
                Cinq8_3 = audit.Cinq8_3,
                Cinq8_4 = audit.Cinq8_4,
                Cinq8_5 = audit.Cinq8_5,
                Cinq8_6 = audit.Cinq8_6,
                Cinq8_7 = audit.Cinq8_7,

                ActionsCorrectives = audit.ActionsCorrectives?.Select(a => new ActionCorrectiveAuditDto
                {
                    QuestionId = a.QuestionId,
                    Description = a.Description
                }).ToList()
            };
        }
        public async Task UpdateAsync(UpdateAuditFlashDto dto, int matricule)

        {

            // 1. Construire la date exacte
            var date = new DateTime(dto.Annee, dto.Mois, dto.Jour);

            // 2. Récupérer le shift actuel
            var (shiftActuel, _, _) = _suiviService.DetecterShiftActuel();

            // 3. Chercher l'audit précis par date + ligne + utilisateur
            var auditExistant = await _repository.GetByDateLigneUserAsync(date.Date, dto.Ligne, matricule)
                ?? throw new InvalidOperationException("❌ Aucun audit trouvé pour cette ligne, date et utilisateur.");

            // 🔒 Ne pas changer la ligne/shift → juste contenu
            UpdateAuditProperties(auditExistant, dto, matricule);

            // 4. Préparer les nouvelles actions correctives
            var nouvellesActions = dto.ActionsCorrectives?
                .Select(a => new ActionCorrectiveAudit
                {
                    QuestionId = a.QuestionId,
                    Description = a.Description
                }).ToList() ?? new List<ActionCorrectiveAudit>();

            // 5. Mettre à jour
            await _repository.UpdateAuditFlashAsync(auditExistant, nouvellesActions);

            // ✅ 6. Recalcul automatique du score journalier
            await _scoreService.RecalculerTousAsync(date.Date, dto.Ligne);
            await _scoreService.RecalculerGlobauxAsync(date.Date);
        }



        private void UpdateAuditProperties(AuditFlash audit, UpdateAuditFlashDto dto, int matricule)
        {
            audit.Matricule = matricule;

            // Documentation
            audit.Doc1_1 = dto.Doc1_1;
            audit.Doc1_2 = dto.Doc1_2;
            audit.Doc1_3 = dto.Doc1_3;
            audit.Doc1_4 = dto.Doc1_4;
            audit.Doc1_5 = dto.Doc1_5;
            audit.Doc1_6 = dto.Doc1_6;
            audit.Doc1_7 = dto.Doc1_7;

            // Qualification
            audit.Qual2_1 = dto.Qual2_1;
            audit.Qual2_2 = dto.Qual2_2;
            audit.Qual2_3 = dto.Qual2_3;

            // Matière
            audit.Mat3_1 = dto.Mat3_1;
            audit.Mat3_2 = dto.Mat3_2;
            audit.Mat3_3 = dto.Mat3_3;
            audit.Mat3_4 = dto.Mat3_4;
            audit.Mat3_5 = dto.Mat3_5;
            audit.Mat3_6 = dto.Mat3_6;
            audit.Mat3_7 = dto.Mat3_7;
            audit.Mat3_8 = dto.Mat3_8;
            audit.Mat3_9 = dto.Mat3_9;

            // Sécurité
            audit.Secu4_1 = dto.Secu4_1;
            audit.Secu4_2 = dto.Secu4_2;
            audit.Secu4_3 = dto.Secu4_3;
            audit.Secu4_4 = dto.Secu4_4;
            audit.Secu4_5 = dto.Secu4_5;
            audit.Secu4_6 = dto.Secu4_6;

            // Maîtrise qualité
            audit.Qual5_1 = dto.Qual5_1;
            audit.Qual5_2 = dto.Qual5_2;
            audit.Qual5_3 = dto.Qual5_3;
            audit.Qual5_4 = dto.Qual5_4;
            audit.Qual5_5 = dto.Qual5_5;
            audit.Qual5_6 = dto.Qual5_6;
            audit.Qual5_7 = dto.Qual5_7;
            audit.Qual5_8 = dto.Qual5_8;
            audit.Qual5_9 = dto.Qual5_9;
            audit.Qual5_10 = dto.Qual5_10;

            // ESD
            audit.Esd6_1 = dto.Esd6_1;
            audit.Esd6_2 = dto.Esd6_2;
            audit.Esd6_3 = dto.Esd6_3;
            audit.Esd6_4 = dto.Esd6_4;

            // Moyens
            audit.Moy7_1 = dto.Moy7_1;
            audit.Moy7_2 = dto.Moy7_2;
            audit.Moy7_3 = dto.Moy7_3;
            audit.Moy7_4 = dto.Moy7_4;
            audit.Moy7_5 = dto.Moy7_5;

            // 5S
            audit.Cinq8_1 = dto.Cinq8_1;
            audit.Cinq8_2 = dto.Cinq8_2;
            audit.Cinq8_3 = dto.Cinq8_3;
            audit.Cinq8_4 = dto.Cinq8_4;
            audit.Cinq8_5 = dto.Cinq8_5;
            audit.Cinq8_6 = dto.Cinq8_6;
            audit.Cinq8_7 = dto.Cinq8_7;

        }

      
        public async Task SupprimerAuditAsync(DateTime date)
        {
            // 🔍 Étape 1 : récupérer l'audit concerné
            var audit = await _repository.GetAuditFlashParMoisAsync(date.Year, date.Month);
            if (audit == null)
                throw new Exception("❌ Audit introuvable à cette date.");

            string ligne = audit.Ligne;
            DateTime dateEffective = audit.DateAudit.Date.AddHours(6); // 🕕 Standard 06h00

            // 🗑️ Étape 2 : suppression de l’audit lui-même
            await _repository.SupprimerParDateAsync(dateEffective);

            // 📌 Étape 3 : vérifier s’il reste d'autres audits pour la ligne
            var auditsRestants = await _repository.GetAuditsDansPlageAsync(dateEffective, dateEffective.AddDays(1), ligne);
            if (auditsRestants.Any())
            {
                // 🔁 Recalcul des bilans spécifiques à la ligne
                await _scoreService.RecalculerTousAsync(dateEffective, ligne);
            }
            else
            {
                // ❌ Aucun audit restant → suppression des bilans pour la ligne
                await _scoreService.SupprimerBilansPourLigneAsync(ligne, dateEffective);
            }

            // 🌍 Étape 4 : vérifier les audits restants en global
            var auditsGlobalRestants = await _repository.GetAuditsDansPlageAsync(dateEffective, dateEffective.AddDays(1));
            if (auditsGlobalRestants.Any())
            {
                // 🔁 Recalcul des bilans globaux (JOURNALIER, HEBDO, MENSUEL)
                await _scoreService.RecalculerGlobauxAsync(dateEffective);
            }
            else
            {
                // ❌ Aucun audit global → suppression des bilans GLOBAL
                await _scoreService.SupprimerBilansPourLigneAsync("GLOBAL", dateEffective);
            }
        }



    }
}
