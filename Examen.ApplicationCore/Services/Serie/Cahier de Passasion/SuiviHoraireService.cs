using Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Domain.Entite.serie.Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Record.Serie.historique;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Asteel.ApplicationCore.Services.Serie.Cahier_de_Passasion
{
    public class SuiviHoraireService : ISuiviHoraireService
    {
        private readonly ISuiviHoraireRepository _repository;
        private readonly ISuiviParReferenceRepository _suiviParReferenceRepository;
        private readonly ILogger<SuiviHoraireService> _logger;
        private readonly KsmartExtractor _ksmartExtractor;
        public SuiviHoraireService(
            ISuiviHoraireRepository repository,
            ISuiviParReferenceRepository suiviParReferenceRepository,
             ILogger<SuiviHoraireService> logger
            , KsmartExtractor ksmartExtractor)

        {
            _repository = repository;
            _suiviParReferenceRepository = suiviParReferenceRepository;
            _ksmartExtractor = ksmartExtractor;
            _logger = logger;
        }
        //a suppr
        public async Task AjouterHoraireAsync(AddSuiviHoraireDto dto, string referanceCartes, int userMatricule, IFormFile fichierKpi)
        {
            var suiviParRef = await _suiviParReferenceRepository.GetByReferanceCartesAsync(referanceCartes);
            if (suiviParRef == null)
                throw new Exception("❌ Référence introuvable.");

            // 🧠 Extraction uniquement des champs utiles
            var (_, _, _, fpy, ppm, ppmComposant) = _ksmartExtractor.ExtraireInfosDepuisFichier(fichierKpi);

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

            // Récupérer la date d'import la plus récente
            var dateImport = references
                .Where(x => x.DateImport != default)
                .Max(x => x.DateImport);

            var lignesDistinctes = references
                .Where(x => !string.IsNullOrWhiteSpace(x.ligne))
                .Select(x => x.ligne)
                .Distinct();

            foreach (var ligne in lignesDistinctes)
            {
                var ordered = references
                    .Where(x => x.ligne == ligne && x.HeureDebut != null && x.HeureFin != null && x.HeureFin > x.HeureDebut)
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

                    var cycle = new RecordSuiviHoraire
                    {
                        Ligne = ligne,
                        Heure = $"{debutCycle:hh\\:mm}–{finCycle:hh\\:mm}",
                        References = new HashSet<string>(refsDansCycle.Select(r => r.ReferanceCartes ?? "-")),
                        CartesKO = refsDansCycle.Sum(r => r.CartesKO),
                        ProduitTotal = refsDansCycle.Sum(r => r.TotalProduit),
                        PPM = Math.Round(refsDansCycle.Average(r => Convert.ToDouble(r.PPM)), 2),
                        FPY = Math.Round(refsDansCycle.Average(r => Convert.ToDouble(r.FPY)), 2),
                        DateImport = dateImport
                    };

                    resultats.Add(cycle);

                    // Préparation des données pour la sauvegarde
                    foreach (var refItem in refsDansCycle)
                    {
                        cyclesASauvegarder.Add(new SuiviHoraire
                        {
                            Ligne = ligne,
                            HeureDebut = debutCycle,
                            HeureFin = finCycle,
                            Quantite = refItem.TotalProduit,
                            Defauts = refItem.CartesKO,
                            PPM = refItem.PPM,
                            FPY = refItem.FPY,
                            ReferanceCartes = refItem.ReferanceCartes,
                           // DateImport = dateImport,
                            SuiviParReferenceId = refItem.Id
                        });
                    }

                    index += refsDansCycle.Count;
                }
            }

            // Sauvegarde en base de données
            if (cyclesASauvegarder.Any())
            {
                await _repository.AddRangeAsync(cyclesASauvegarder);
            }

            return resultats;
        }

        private static string FormatTimeRange(TimeSpan start, double totalMinutes)
        {
            var end = start.Add(TimeSpan.FromMinutes(totalMinutes));
            return $"{start:hh\\:mm}–{end:hh\\:mm}";
        }



        public async Task<List<SuiviHoraireWithUserDto>> GetAllAsync()
        {
            return await _repository.GetAllHorairesAsync();
        }
      

    }

}
