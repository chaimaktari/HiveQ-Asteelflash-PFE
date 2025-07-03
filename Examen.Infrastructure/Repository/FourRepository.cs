using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto.Response;
using Examen.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Asteel.Infrastructure.Repository
{
    public class FourRepository : IFourRepository
    {
        private readonly AsteelFlash _context;

        public FourRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task<List<Four>> GetAll()
        {
            return await _context.Fours.ToListAsync();
        }

        public async Task<Four?> GetById(int id)
        {
            return await _context.Fours.FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task Add(Four four)
        {
            await _context.Fours.AddAsync(four);
        }

        public async Task Update(Four four)
        {
            _context.Fours.Update(four);
        }

        public async Task Delete(Four four)
        {
            _context.Fours.Remove(four);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }


        public async Task<FourResponse?> GetFourAvecNomByRefAsync(string refProduit)
        {
            return await _context.Fours
                .Include(f => f.User)
                .Where(f => f.RefProduit == refProduit)
                .Select(f => new FourResponse(
                    f.RefProduit,
                    f.DateFour,
                    f.Vitesse,
                    f.Nom_de_profil,
                    f.Zone1,
                    f.Zone2,
                    f.Zone3,
                    f.Zone4,
                    f.Zone5,
                    f.Zone6,
                    f.Zone7,
                    f.Zone8,
                    f.Zone9,
                    f.Zone10,
                    f.User.Nom + " " + f.User.Prenom
                ))
                .FirstOrDefaultAsync();
        }

        public async Task<bool> EstCompletFour(string refProduit)
        {
            return await _context.Fours.AnyAsync(a => a.RefProduit == refProduit);
        }


    }
}
