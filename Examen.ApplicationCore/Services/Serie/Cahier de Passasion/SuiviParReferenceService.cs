using Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Asteel.ApplicationCore.Record.Serie.historique;
using Microsoft.AspNetCore.Http;


namespace Asteel.ApplicationCore.Services.Serie.Cahier_de_Passasion
{
    public class SuiviParReferenceService : ISuiviParReferenceService
    {
        private readonly ISuiviParReferenceRepository _repository;
        private readonly KsmartExtractor _ksmartExtractor;

        public SuiviParReferenceService(ISuiviParReferenceRepository repository, KsmartExtractor ksmartExtractor)
        {
            _repository = repository;
            _ksmartExtractor = ksmartExtractor;
        }

        public async Task AjouterInitialAsync(string referanceCartes, int matricule, HttpContext context)
        {
            var ligne = context.Session.GetString("LigneTravail");

            if (string.IsNullOrWhiteSpace(ligne))
                throw new Exception("❌ Ligne non définie dans la session. Veuillez la sélectionner avant d’ajouter une référence.");

            var suivi = new SuiviParReference
            {
                ReferanceCartes = referanceCartes,
                Matricule = matricule,
                ligne = ligne,
                DateImport = DateTime.Now
            };

            await _repository.AddAsync(suivi);
        }
        public async Task<bool> EstShiftPrecedentCompletParLigneAsync(string ligne, TimeSpan heureActuelle)
        {
            var lignes = await _repository.GetAllAsync();
            var aujourdHui = DateTime.Today;
            var shift = DetecterShiftActuel();

            DateTime dateDebutShift;
            if (shift.precedent == "Nuit")
                dateDebutShift = aujourdHui.AddDays(-1); // Nuit commence la veille à 22h
            else
                dateDebutShift = aujourdHui;

            var heureDebut = shift.debutPrecedent;
            var heureFin = heureDebut.Add(TimeSpan.FromHours(8));

            //  Extraire les lignes du shift précédent 
            var lignesShift = lignes
                .Where(x => x.ligne == ligne && x.DateImport.Date == dateDebutShift)
                .Where(x =>
                    //shift matin HeureDebut et HeureFin entre 06h-14h ou 14h-22h
                    (heureDebut < heureFin && x.HeureDebut >= heureDebut && x.HeureFin <= heureFin) ||
                    // shift nuit : Shift nuit (22h → 06h) => HeureFin < HeureDebut
                    (heureDebut > heureFin && (
                        x.HeureDebut >= heureDebut || x.HeureFin <= heureFin
                    ))
                )
                .ToList();

            double totalMinutes = lignesShift.Sum(x =>
                x.HeureFin > x.HeureDebut
                    ? (x.HeureFin - x.HeureDebut).TotalMinutes
                    : (TimeSpan.FromHours(24) - x.HeureDebut + x.HeureFin).TotalMinutes // Ex: 22h → 02h
            );

            return totalMinutes >= 480;
        }
        private (string actuel, string precedent, TimeSpan debutPrecedent) DetecterShiftActuel()
        {
            var now = DateTime.Now.TimeOfDay;

            if (now >= new TimeSpan(6, 0, 0) && now < new TimeSpan(14, 0, 0))
                return ("Matin", "Nuit", new TimeSpan(22, 0, 0));
            if (now >= new TimeSpan(14, 0, 0) && now < new TimeSpan(22, 0, 0))
                return ("Après-midi", "Matin", new TimeSpan(6, 0, 0));

            return ("Nuit", "Après-midi", new TimeSpan(14, 0, 0));
        }


        public async Task AffecterInfosAsync(string referanceCartes, IFormFile fichierKsmart, int matricule, TimeSpan heureDebut, TimeSpan heureFin)
        {
            var suivi = await _repository.GetByReferanceCartesAsync(referanceCartes);
            if (suivi == null)
                throw new Exception("❌ Référence introuvable.");

            try
            {
                var (cartesKO, goodPcb, totalProduit, fpy, ppm, ppmComposant) = _ksmartExtractor.ExtraireInfosDepuisFichier(fichierKsmart);

                // 🔍 Logs pour vérification
                Console.WriteLine($"🔍 Données extraites depuis Excel : cartesKO={cartesKO}, totalProduit={totalProduit}, FPY={fpy}, PPM={ppm}");
                Console.WriteLine($"⏱️ Heures saisies : {heureDebut} → {heureFin}");

                // 📝 Mise à jour des données
                suivi.HeureDebut = heureDebut;
                suivi.HeureFin = heureFin;
                suivi.CartesKO = cartesKO;
                suivi.GoodPcb = goodPcb;
                suivi.TotalProduit = totalProduit;
                suivi.FPY = fpy;
                suivi.PPM = ppm;
                suivi.PPM_Composant = ppmComposant;
                suivi.Matricule = matricule;

                await _repository.UpdateAsync(suivi);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur d'extraction ou mise à jour : {ex.Message}");
                throw new Exception("❌ Erreur lors de la mise à jour des données KSMART.", ex);
            }
        }
        public async Task AffecterRebutAsync(string referanceCartes, int rebut, int matricule)
        {
            var suivi = await _repository.GetByReferanceCartesAsync(referanceCartes);
            if (suivi == null)
                throw new Exception("❌ Référence introuvable.");

            // Vérifie si c’est bien la personne qui a créé la ligne
            if (suivi.Matricule != matricule)
                throw new Exception("❌ Vous n'êtes pas autorisé à modifier cette ligne.");

            suivi.Rebut = rebut;

            await _repository.UpdateAsync(suivi);
        }

        public async Task<List<SuiviParReference>> ObtenirTousAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<SuiviParReference?> ObtenirParReferenceAsync(string referanceCartes)
        {
            return await _repository.GetByReferanceCartesAsync(referanceCartes);
        }

        public async Task SupprimerAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<List<SuiviParReference>> ObtenirTousAsync(int matricule)
        {
            return await _repository.ObtenirTousPourUtilisateurAsync(matricule);
        }

        //histo
        public async Task<List<SuiviReferenceWithUserDto>> ObtenirParReferenceAvecUserAsync(string reference)
        {
            return await _repository.GetAllByReferenceWithUserNamesAsync(reference);
        }

        //GetAllRefAsync

          public async Task<List<SuiviReferenceWithUserDto>> GetAllRefAsync()
        {
            return await _repository.GetAllRefAsync();
        }
    }

}
