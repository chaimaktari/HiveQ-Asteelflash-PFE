using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository.IPreserieRepo;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository.PreserieRepo
{
    public class PreserieRepository : IPreserieRepository
    {

        private readonly AsteelFlash _context;

        public PreserieRepository(AsteelFlash context)
        {
            _context = context;
        }

       public async Task AjouterAsync(Preserie preserie)
        {
            _context.Preseries.Add(preserie);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExisteAsync(string refProduit)
        {
            return await _context.Preseries.AnyAsync(p => p.RefProduit == refProduit);
        }

        public async Task<Preserie?> GetByRefProduitAsync(string refProduit)
        {
            return await _context.Preseries
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.RefProduit == refProduit);
        }

        public async Task<List<Preserie>> GetAllAsync()
        {
            return await _context.Preseries
                .Include(p => p.User)
                .OrderByDescending(p => p.DateMigration)
                .ToListAsync();
        }

        public async Task MettreAJourAsync(Preserie preserie)
        {
            _context.Preseries.Update(preserie);
            await _context.SaveChangesAsync();
        }

        public async Task SupprimerAsync(Preserie preserie)
        {
            _context.Preseries.Remove(preserie);
            await _context.SaveChangesAsync();
        }
    }


    }

