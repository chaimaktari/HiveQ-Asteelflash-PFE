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
        public async Task MettreAJourDetectionAsync(string refProduit, List<DefautAoi> defautsDetectes)
        {
            // Récupère tous les défauts AOI liés au produit
            var defautsExistants = await _context.DefautAois
                .Include(d => d.Aoi)
                .Where(d => d.Aoi.RefProduit == refProduit)
                .ToListAsync();

            foreach (var def in defautsExistants)
            {
                var estDetecte = defautsDetectes.Any(d =>
                    d.Repere_Topo == def.Repere_Topo &&
                    d.Defaut == def.Defaut);

                if (estDetecte)
                    def.EstDetecte = true;
            }

            await _context.SaveChangesAsync();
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
