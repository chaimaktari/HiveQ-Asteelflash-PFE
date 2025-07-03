using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository
{

    public class LaserRepository : ILaserRepository
    {
        private readonly AsteelFlash _context;

        public LaserRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task AjouterAsync(Laser laser)
        {
            await _context.Lasers.AddAsync(laser);
        }

        public async Task<Laser?> ObtenirParContenueAsync(string contenue)
        {
            return await _context.Lasers.FirstOrDefaultAsync(l => l.Contenue == contenue);
        }

        public async Task<bool> ExisteCodeArticleDansVppAsync(string contenu)
        {
            return await _context.vpps.AnyAsync(v => v.CodeArticle == contenu);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
        //jdida
        public async Task<bool> ExisteContenue(string refProduit, string contenue)
        {
            return await _context.Lasers.AnyAsync(l => l.RefProduit == refProduit && l.Contenue == contenue);
        }

        public async Task<List<string>> GetAllContenuesByRefProduit(string refProduit)
        {
            return await _context.Lasers
                .Where(l => l.RefProduit == refProduit)
                .Select(l => l.Contenue)
                .ToListAsync();
        }
        public async Task<Laser?> GetByContenuAndRefProduit(string contenue, string refProduit)
        {
            return await _context.Lasers
                .FirstOrDefaultAsync(x => x.Contenue == contenue && x.RefProduit == refProduit);
        }

        public void Supprimer(Laser laser)
        {
            _context.Lasers.Remove(laser);
        }

        public async Task<List<Laser>> GetAllLaserWithUserByRefProduit(string refProduit)
        {
            return await _context.Lasers
                .Where(l => l.RefProduit == refProduit)
                .Include(l => l.User)
                .OrderBy(l => l.Horaire)
                .ToListAsync();
        }

        public async Task<bool> EstCompletLaser(string refProduit)
        {
            return await _context.Lasers.AnyAsync(a => a.RefProduit == refProduit);
        }
        public async Task UpdateAsync(Laser laser)
        {
            _context.Lasers.Update(laser);
            await _context.SaveChangesAsync();
        }
    }
}