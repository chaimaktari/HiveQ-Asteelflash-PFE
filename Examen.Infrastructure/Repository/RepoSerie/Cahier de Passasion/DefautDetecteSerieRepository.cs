using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Interfaces.ISerie.ICahier_de_Passasion;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository.RepoSerie.Cahier_de_Passasion
{
    public class DefautDetecteSerieRepository : IDefautDetecteSerieRepository
    {
        private readonly AsteelFlash _context;

        public DefautDetecteSerieRepository(AsteelFlash context)
        {
            _context = context;
        }
        // a supp
        public async Task AddRangeAsync(List<DefautDetecteSerie> defauts)
        {
            await _context.DefautsDetectesSerie.AddRangeAsync(defauts);
            await _context.SaveChangesAsync();
        }
        public async Task AddAsync(DefautDetecteSerie defaut)
        {
            await _context.DefautsDetectesSerie.AddAsync(defaut);
            await _context.SaveChangesAsync();
        }

        public async Task<List<DefautDetecteSerie>> GetByReferanceCartesAsync(string referanceCartes)
        {
            return await _context.DefautsDetectesSerie
                .Where(d => d.ReferanceCartes == referanceCartes)
                .ToListAsync();
        }
    }

}
