using Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Domain.Entite.serie.Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Record.Serie.historique;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
namespace Examen.Infrastructure.Repository.RepoSerie.Cahier_de_Passasion
{
    public class SuiviHoraireRepository : ISuiviHoraireRepository
    {
        private readonly AsteelFlash _context;
        private readonly ILogger<SuiviHoraireRepository> _logger;

        public SuiviHoraireRepository(AsteelFlash context, ILogger<SuiviHoraireRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task DeleteRangeAsync(IEnumerable<int> ids)
        {
            if (ids == null || !ids.Any())
                return;

            var horaires = await _context.SuivisHoraires
                .Where(h => ids.Contains(h.Id))
                .ToListAsync();

            if (horaires.Any())
            {
                _context.SuivisHoraires.RemoveRange(horaires);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<int> CountAsync(IEnumerable<int> ids)
        {
            return await _context.SuivisHoraires
                .Where(h => ids.Contains(h.Id))
                .CountAsync();
        }
        public async Task AddRangeAsync(IEnumerable<SuiviHoraire> suivis) // cbn
        {
            await _context.SuivisHoraires.AddRangeAsync(suivis);
            await _context.SaveChangesAsync();
        }
        public async Task<List<int>> GetExistingReferenceIdsAsync()
        {
            return await _context.SuivisHoraires
                .Select(x => x.SuiviParReferenceId)
                .Distinct()
                .ToListAsync();
        }
        public async Task AddAsync(SuiviHoraire suivi)
        {
            _context.SuivisHoraires.Add(suivi);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.SuivisHoraires.FindAsync(id);
            if (entity != null)
            {
                _context.SuivisHoraires.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<SuiviHoraire?> GetByIdAsync(int id)
        {
            return await _context.SuivisHoraires.FindAsync(id);

        }

        public async Task<List<SuiviHoraire>> GetByRefProduitAsync(int suiviParReferenceId)
        {
            return await _context.SuivisHoraires
                .Where(s => s.SuiviParReferenceId == suiviParReferenceId)
                .ToListAsync();
        }

        public async Task UpdateAsync(SuiviHoraire suivi)
        {
            _context.SuivisHoraires.Update(suivi);
            await _context.SaveChangesAsync();
        }
        //pr 1ere methode
        public async Task<List<SuiviHoraire>> GetAllWithReferencesAsync()
        {
            return await _context.SuivisHoraires
                .Include(x => x.SuiviParReference)
                .ToListAsync();
        }

        public async Task<List<SuiviHoraireWithUserDto>> GetAllHorairesAsync()
        {
            _logger.LogInformation("Début de GetAllHorairesAsync");

            try
            {
                // Log avant la requête
                _logger.LogInformation("Exécution de la requête pour récupérer les SuivisHoraires");

                var query = _context.SuivisHoraires
                    .AsNoTracking()
                    .Include(s => s.SuiviParReference)
                        .ThenInclude(r => r.User);

                // Log la requête SQL générée
                var sql = query.ToQueryString();
                _logger.LogInformation($"Requête SQL générée:\n{sql}");

                var results = await query.ToListAsync();
                _logger.LogInformation($"Nombre d'enregistrements récupérés: {results.Count}");

                if (!results.Any())
                {
                    _logger.LogWarning("Aucun enregistrement trouvé dans SuivisHoraires");

                    // Vérifiez les counts des tables liées
                    var refCount = await _context.SuivisParReference.CountAsync();
                    var userCount = await _context.Users.CountAsync();
                    _logger.LogInformation($"SuivisParReference count: {refCount}, Users count: {userCount}");
                }

                var dtos = results.Select(s => new SuiviHoraireWithUserDto
                {
                    ReferanceCartes = s.ReferanceCartes ?? s.SuiviParReference?.ReferanceCartes ?? "N/A",
                    NomComplet = s.SuiviParReference?.User != null
                        ? FormatName(s.SuiviParReference.User.Nom, s.SuiviParReference.User.Prenom)
                        : "Utilisateur inconnu",
                    HeureDebut = s.HeureDebut,
                    HeureFin = s.HeureFin,
                    Quantite = s.Quantite,
                    Defauts = s.Defauts,

                    PPM = s.PPM,
                    PPMCarte = s.PPMCarte,
                    FPY = s.FPY,
                    DateImport = s.SuiviParReference?.DateImport ?? DateTime.MinValue
                }).ToList();

                _logger.LogInformation($"Nombre de DTOs générés: {dtos.Count}");

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur dans GetAllHorairesAsync");
                throw;
            }
        }

        // Méthode helper réutilisable
        private static string FormatName(string nom, string prenom)
        {
            var fullName = $"{nom} {prenom}".Trim();
            return string.IsNullOrWhiteSpace(fullName) ? "Utilisateur inconnu" : fullName;
        }


        public async Task<SuiviHoraire> CreateSuiviHoraireAsync(SuiviHoraire suiviHoraire)
        {
            // Validation des données requises
            if (suiviHoraire == null)
                throw new ArgumentNullException(nameof(suiviHoraire));

            if (suiviHoraire.HeureFin <= suiviHoraire.HeureDebut)
                throw new ArgumentException("L'heure de fin doit être postérieure à l'heure de début");

            try
            {
                // Ajout à la base de données
                _context.SuivisHoraires.Add(suiviHoraire);

                // Sauvegarde explicite
                await _context.SaveChangesAsync();

                return suiviHoraire;
            }
            catch (DbUpdateException ex)
            {
                // Gestion spécifique des erreurs de base de données
                throw new Exception("Erreur lors de la sauvegarde en base de données", ex);
            }
            catch (Exception ex)
            {
                // Gestion des autres erreurs
                throw new Exception("Erreur lors de la création du suivi horaire", ex);
            }
        }

        public async Task EnregistrerCyclesAsync(List<RecordSuiviHoraire> cycles)
        {
            var toInsert = new List<SuiviHoraire>();

            foreach (var cycle in cycles)
            {
                // ✅ Extraction de la plage horaire (HeureDebut–HeureFin)
                var heureSplit = cycle.Heure.Split("–");
                if (heureSplit.Length != 2 ||
                    !TimeSpan.TryParse(heureSplit[0], out var heureDebut) ||
                    !TimeSpan.TryParse(heureSplit[1], out var heureFin))
                    continue;

                foreach (var reference in cycle.References)
                {
                    // 🔁 Vérifie s’il existe déjà (évite doublons exacts)
                    bool existeDeja = await _context.SuivisHoraires.AnyAsync(s =>
                        s.ReferanceCartes == reference &&
                        s.HeureDebut == heureDebut &&
                        s.HeureFin == heureFin);

                    if (existeDeja)
                        continue;

                    toInsert.Add(new SuiviHoraire
                    {
                        ReferanceCartes = reference,
                        HeureDebut = heureDebut,
                        HeureFin = heureFin,
                        Quantite = cycle.ProduitTotal,
                        Defauts = cycle.CartesKO,
                        GoodPcb = cycle.GoodPcb,
                        // SuiviParReferenceId = null (si non applicable)
                    });
                }
            }

            if (toInsert.Any())
            {
                _context.SuivisHoraires.AddRange(toInsert);
                await _context.SaveChangesAsync();
            }
        }



    }
}