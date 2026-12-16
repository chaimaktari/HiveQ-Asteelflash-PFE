using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository.RepoSerie.ScordCard
{
    public class FpyMensuelRepository : IFpyMensuelRepository
    {
        private readonly AsteelFlash _context;

        public FpyMensuelRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task<List<FpyMensuel>> GetAllAsync()
        {
            return await _context.fpyMensuels.ToListAsync();
        }

        public async Task<FpyMensuel?> GetByLigneAndMoisAsync(string ligne, int mois, int annee)
        {
            return await _context.fpyMensuels
                .FirstOrDefaultAsync(f =>
                    f.Ligne.ToLower().Trim() == ligne.ToLower().Trim()
                    && f.Mois == mois && f.Annee == annee);
        }


        public async Task AddOrUpdateAsync(FpyMensuel fpy)
        {
            var existant = await GetByLigneAndMoisAsync(fpy.Ligne, fpy.Mois, fpy.Annee);
            if (existant != null)
            {
                existant.GoodPcb = fpy.GoodPcb;
                existant.TotalCartes = fpy.TotalCartes;
                existant.Fpy = fpy.Fpy;

                _context.fpyMensuels.Update(existant); // <== Force la mise à jour
            }
            else
            {
                await _context.fpyMensuels.AddAsync(fpy);
            }

            await _context.SaveChangesAsync();
        }


        public async Task SupprimerParPeriodeAsync(int mois, int annee)
        {
            var aSupprimer = await _context.fpyMensuels
                .Where(f => f.Mois == mois && f.Annee == annee)
                .ToListAsync();

            if (aSupprimer.Any())
            {
                _context.fpyMensuels.RemoveRange(aSupprimer);
                await _context.SaveChangesAsync();
            }
        }


    }

}
