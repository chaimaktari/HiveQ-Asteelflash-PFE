using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto.Response;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository
{
    public class DekRepository : IDekRepository
    {
        private readonly AsteelFlash _context;

        public DekRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task AjouterDekAsync(Dek dek)
        {
            _context.Deks.Add(dek);
            await _context.SaveChangesAsync();
        }

        public async Task<Dek?> ObtenirDekParRefEtMatriculeAsync(string refProduit, int userMatricule)
        {
            return await _context.Deks
                .FirstOrDefaultAsync(d => d.RefProduit == refProduit && d.UserMatricule == userMatricule);
        }

        public async Task<Dek?> GetByRefProduitAsync(string refProduit)
        {
            return await _context.Deks.FirstOrDefaultAsync(d => d.RefProduit == refProduit);
        }

        public async Task SupprimerAsync(Dek dek)
        {
            _context.Deks.Remove(dek);
            await _context.SaveChangesAsync();
        }

        public async Task<DekResponse?> GetDekAvecNomByRefAsync(string refProduit)
        {
            return await _context.Deks
                .Include(d => d.User)
                .Where(d => d.RefProduit == refProduit)
                .Select(d => new DekResponse(
                    d.DateDek,
                    d.Caisson,
                    d.RefCreme,
                    d.Pouchoir,
                    d.Force_racle_avant,
                    d.Force_racle_arriere,
                    d.Vitesse_racle_avant,
                    d.Vitesse_racle_arrier,
                    d.Vitesse_demoulage,
                    d.UserMatricule,
                    d.RefProduit,
                    d.User.Nom + " " + d.User.Prenom
                ))
                .FirstOrDefaultAsync();
        }


        public async Task<bool> EstCompletDek(string refProduit)
        {
            return await _context.Deks.AnyAsync(d => d.RefProduit == refProduit);
        }


    }
}

