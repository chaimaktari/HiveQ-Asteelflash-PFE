using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto.Response;
using Microsoft.EntityFrameworkCore;
using System.Linq;


namespace Examen.Infrastructure.Repository
{
    public class SpiRepository : ISpiRepository
    {
        private readonly AsteelFlash _context;

        public SpiRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task AjouterSpi(SPI spi)
        {
            _context.Spis.Add(spi);
            await _context.SaveChangesAsync();
        }

        public async Task SaveSpi()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<SpiResponse?> GetSpiAvecNomByRefAsync(string refProduit)
        {
            return await _context.Spis
               .Include(s => s.User)
               .Where(s => s.RefProduit == refProduit)
               .Select(s => new SpiResponse(
                      s.Etat_Carte,
                   s.Tracabilite,
                  s.heur,
                   s.User.Nom + " " + s.User.Prenom
                      ))
                .FirstOrDefaultAsync();
        }



        public async Task<List<SPI>> GetAllSpiByRefProduit(string refProduit)
        {
            return await _context.Spis
                .Where(s => s.RefProduit == refProduit)
                .ToListAsync();
        }

        public async Task<bool> EstCompletSpi(string refProduit)
        {
            return await _context.Aois.AnyAsync(a => a.RefProduit == refProduit);
        }
    }
}
