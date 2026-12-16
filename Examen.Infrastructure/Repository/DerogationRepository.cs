using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Derogation;
using Microsoft.EntityFrameworkCore;


namespace Examen.Infrastructure.Repository
{
    public class DerogationRepository : IDerogationRepository
    {
        private readonly AsteelFlash _context;

        public DerogationRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task AjouterAsync(Derogation derogation)
        {
            _context.Derogations.Add(derogation);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Derogation>> ObtenirParRefProduitAsync(string refProduit)
        {
            return await _context.Derogations
                .Where(d => d.RefProduit == refProduit)
                 .Include(d => d.User)
                .ToListAsync();
        }
        public async Task<List<Derogation>> ObtenirParRefAsync(string refProduit)
        {
            return await _context.Derogations
                .Where(d => d.RefProduit == refProduit)
                .Include(d => d.User) // pour avoir les infos de l'utilisateur (Nom, Prénom)
                .ToListAsync();
        }

       



        public async Task<List<Derogation>> ObtenirParEtapeAsync(string refProduit, string etape)
        {
            return await _context.Derogations
                .Where(d => d.RefProduit == refProduit && d.Etape == etape)
                .ToListAsync();
        }

        public async Task<Derogation?> ObtenirParIdAsync(int DerogationReference)
        {
            return await _context.Derogations.FirstOrDefaultAsync(d => d.Id == DerogationReference);
        }

        public async Task MettreAJourAsync(Derogation derogation)
        {
            _context.Derogations.Update(derogation);
            await _context.SaveChangesAsync();
        }

        public async Task SupprimerAsync(int DerogationReference)
        {
            var derogation = await _context.Derogations.FindAsync(DerogationReference);
            if (derogation != null)
            {
                _context.Derogations.Remove(derogation);
                await _context.SaveChangesAsync();
            }
        }
    }
}
