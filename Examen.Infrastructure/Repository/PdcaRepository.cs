using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository
{
    public class PdcaRepository : IPdcaRepository
    {
        private readonly AsteelFlash _context;

        public PdcaRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task AjouterPdcaAsync(Pdca pdca)
        {
            _context.Pdcas.Add(pdca);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Pdca>> GetPdcasByRefProduitAsync(string refProduit)
        {
            return await _context.Pdcas
                .Where(p => p.RefProduit == refProduit)

                .ToListAsync();
        }

        public async Task<List<Pdca>> GetPdcasEnRetardAsync()
        {
            return await _context.Pdcas
                .Where(p => !p.EstResolue && p.Delais < DateTime.UtcNow)
                .ToListAsync();
        }

        public async Task<Pdca?> GetByIdAsync(int id)
        {
            return await _context.Pdcas.FindAsync(id);
        }

        public async Task UpdatePdcaAsync(Pdca pdca)
        {
            _context.Pdcas.Update(pdca);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePdcaAsync(Pdca pdca)
        {
            _context.Pdcas.Remove(pdca);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Pdca>> GetPdcasEcheanceAujourdHuiAsync()
        {
            var aujourdHui = DateTime.Today;
            return await _context.Pdcas
                .Where(p => !p.EstResolue && p.Delais.Date == aujourdHui)
                .ToListAsync();
        }

        public async Task<List<Pdca>> GetAllAsync()
        {
            return await _context.Pdcas.ToListAsync();
        }

        public async Task<int> CountByRefProduitAsync(string refProduit)
        {
            return await _context.Pdcas
                .Where(p => p.RefProduit == refProduit)
                .CountAsync();
        }

        public Task<int> CountByRefProduitAndEtapeAsync(string refProduit, string etape)
        {
            throw new NotImplementedException();
        }
    }
}
