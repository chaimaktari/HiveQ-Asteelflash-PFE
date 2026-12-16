using Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Asteel.ApplicationCore.Record.Serie.historique;
using Microsoft.AspNetCore.Http;

namespace Asteel.ApplicationCore.Services.Serie.Cahier_de_Passasion
{
    public class SuiviParReferenceService : ISuiviParReferenceService
    {
        private readonly ISuiviParReferenceRepository _repository;
        private readonly KsmartExtractor _ksmartExtractor;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ICalculePpmGlobalRepository _ppmGlobalRepository;
        private readonly ISuiviHoraireService _suiviHoraireService;
        private readonly IFpyMensuelRepository _fpyMensuelRepository;
        public SuiviParReferenceService(
     ISuiviParReferenceRepository repository,
     KsmartExtractor ksmartExtractor,
     IHttpContextAccessor httpContextAccessor,
     ICalculePpmGlobalRepository ppmGlobalRepository,
     ISuiviHoraireService suiviHoraireService,
      IFpyMensuelRepository fpyMensuelRepository)
        {
            _repository = repository;
            _ksmartExtractor = ksmartExtractor;
            _httpContextAccessor = httpContextAccessor;
            _ppmGlobalRepository = ppmGlobalRepository;
            _suiviHoraireService = suiviHoraireService;
            _fpyMensuelRepository = fpyMensuelRepository;
        }

        public async Task SupprimerAsync(int id)
        {
            var reference = await _repository.GetByIdAsync(id);
            if (reference == null) return;

            var ligne = reference.ligne;
            var dateImport = reference.DateImport;
            var dateShift = dateImport.Hour < 6
                ? dateImport.Date.AddDays(-1)
                : dateImport.Date;
         await _repository.DeleteAsync(id);
         await _suiviHoraireService.RecalculerApresSuppressionAsync(ligne, dateImport);
         await _suiviHoraireService.RecalculerFpyMensuelAsync(dateImport);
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
        public (string actuel, string precedent, TimeSpan debutPrecedent) DetecterShiftActuel()
        {
            var now = DateTime.Now.TimeOfDay;

            if (now >= new TimeSpan(6, 0, 0) && now < new TimeSpan(14, 0, 0))
                return ("Matin", "Nuit", new TimeSpan(22, 0, 0));
            if (now >= new TimeSpan(14, 0, 0) && now < new TimeSpan(22, 0, 0))
                return ("Après-midi", "Matin", new TimeSpan(6, 0, 0));

            return ("Nuit", "Après-midi", new TimeSpan(14, 0, 0));
        }
        /*
        public async Task AffecterInfosAsync(string referanceCartes, IFormFile fichierKsmart, int matricule, TimeSpan heureDebut, TimeSpan heureFin)
        {
            var ligne = _httpContextAccessor.HttpContext?.Session.GetString("LigneTravail");
            if (string.IsNullOrWhiteSpace(ligne))
                throw new Exception("❌ Ligne non définie dans la session.");

            var suivi = await _repository.GetByRefAndLigneAsync(referanceCartes, ligne);
            if (suivi == null)
                throw new Exception("❌ Référence introuvable pour cette ligne.");

            try
            {
                var (cartesKO, goodPcb, totalProduit, fpy, ppm, ppmComposant, ngPcb) =
                    _ksmartExtractor.ExtraireInfosDepuisFichier(fichierKsmart);

                suivi.HeureDebut = heureDebut;
                suivi.HeureFin = heureFin;
                suivi.CartesKO = cartesKO;
                suivi.GoodPcb = goodPcb;
                suivi.TotalProduit = totalProduit;
                suivi.FPY = fpy;
                suivi.PPM = ppm;
                suivi.PPM_Composant = ppmComposant;
                suivi.Matricule = matricule;
                suivi.Carte_NG = ngPcb;

                await _repository.UpdateAsync(suivi);

                var date = suivi.DateImport;
                await _suiviHoraireService.RecalculerFpyMensuelAsync(date);
            }
            catch (Exception ex)
            {
                throw new Exception("❌ Erreur lors de la mise à jour des données KSMART.", ex);
            }
        
    }*/
      
        
    // methode pr verif heur date et ref a lextraction de suivi par referance
    public async Task AffecterInfosAsync(string referanceCartes, IFormFile fichierKsmart, int matricule, TimeSpan heureDebut, TimeSpan heureFin)
    {
        var ligne = _httpContextAccessor.HttpContext?.Session.GetString("LigneTravail");
        if (string.IsNullOrWhiteSpace(ligne))
            throw new Exception("❌ Ligne non définie dans la session.");

        var suivi = await _repository.GetByRefAndLigneAsync(referanceCartes, ligne);
        if (suivi == null)
            throw new Exception("❌ Référence introuvable pour cette ligne.");

        try
        {
            // ✅ 🔍 Vérification de la référence et de l'heure complète dans le fichier
            (string refDansFichier, DateTime dateHeureDebutFichier) = _ksmartExtractor.LireReferenceEtHeure(fichierKsmart);
            DateTime dateHeureDebutFront = suivi.DateImport.Date + heureDebut;

            if (!string.Equals(refDansFichier, referanceCartes, StringComparison.OrdinalIgnoreCase))
                throw new Exception($"⛔ Référence incohérente : fichier = {refDansFichier}, ligne = {referanceCartes}");

            if (dateHeureDebutFichier != dateHeureDebutFront)
                throw new Exception($"⛔ Heure incohérente : fichier = {dateHeureDebutFichier:dd/MM/yyyy HH:mm}, ligne = {dateHeureDebutFront:dd/MM/yyyy HH:mm}");

            var (cartesKO, goodPcb, totalProduit, fpy, ppm, ppmComposant, ngPcb) = _ksmartExtractor.ExtraireInfosDepuisFichier(fichierKsmart);

            // ✅ Mise à jour des données
            suivi.HeureDebut = heureDebut;
            suivi.HeureFin = heureFin;
            suivi.CartesKO = cartesKO;
            suivi.GoodPcb = goodPcb;
            suivi.TotalProduit = totalProduit;
            suivi.FPY = fpy; 
            suivi.PPM = ppm;
            suivi.PPM_Composant = ppmComposant;
            suivi.Matricule = matricule;
            suivi.Carte_NG = ngPcb;

            await _repository.UpdateAsync(suivi);

            var date = suivi.DateImport;
            await _suiviHoraireService.RecalculerFpyMensuelAsync(date);
        }
        catch (Exception ex)
        {
            throw new Exception("❌ Verifier votr fichier Ksmart", ex);
        }
    }
    
    public async Task AffecterRebutAsync(string referanceCartes, int rebut, int matricule)
        {
            var suivi = await _repository.GetByReferanceCartesAsync(referanceCartes);
            if (suivi == null)
                throw new Exception("❌ Référence introuvable.");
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
