
using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Microsoft.EntityFrameworkCore;


namespace Examen.Infrastructure.Repository.RepoSerie.Cahier_de_Passasion
{
    public class GestionProduitsRepository : IGestionProduitsRepository
    {
        private readonly AsteelFlash _context;

        public GestionProduitsRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task AjouterAsync(GestionProduits produit)
        {
            _context.GestionProduits.Add(produit);
            await _context.SaveChangesAsync();
        }

        public async Task<GestionProduits?> GetByIdAsync(int id)
        {
            return await _context.GestionProduits
                .Include(p => p.ReferencesAssociees)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<GestionProduits?> GetByReferanceCartesAsync(string referanceCartes)
        {
            var referanceNormalisee = referanceCartes.Trim().ToLower();

            return await _context.GestionProduits
                .Include(p => p.ReferencesAssociees)
                .FirstOrDefaultAsync(p => p.ReferanceCartes.ToLower() == referanceNormalisee);
        }
     
        public async Task<IEnumerable<GestionProduits>> GetAllAsync()
        {
            return await _context.GestionProduits
                .Include(p => p.ReferencesAssociees)
                .ToListAsync();
        }

        public async Task SupprimerAsync(int id)
        {
            var entity = await _context.GestionProduits.FindAsync(id);
            if (entity != null)
            {
                _context.GestionProduits.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task MettreAJourAsync(GestionProduits produit)
        {
            _context.GestionProduits.Update(produit);
            await _context.SaveChangesAsync();
        }
    }


}
