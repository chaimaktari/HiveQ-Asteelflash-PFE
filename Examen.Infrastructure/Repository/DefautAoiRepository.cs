using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository
{
  
    public class DefautAoiRepository : IDefautAoiRepository
    {
        private readonly AsteelFlash _context;

        public DefautAoiRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task AjouterListeAsync(List<DefautAoi> defauts)
        {
            await _context.DefautAois.AddRangeAsync(defauts);
            await _context.SaveChangesAsync();
        }

        public async Task<List<DefautAoi>> GetByAoiIdAsync(int aoiId)
        {
            return await _context.DefautAois
                .Where(d => d.AoiId == aoiId)
                .ToListAsync();
        }

        public async Task<List<DefautAoi>> GetByRefProduitAsync(string refProduit)
        {
            return await _context.DefautAois
                .Where(d => d.Aoi.RefProduit == refProduit)
                .ToListAsync();
        }


        public async Task SupprimerByAoiIdAsync(int aoiId)
        {
            var defauts = await _context.DefautAois
                .Where(d => d.AoiId == aoiId)
                .ToListAsync();

            _context.DefautAois.RemoveRange(defauts);
            await _context.SaveChangesAsync();
        }
    }

}
