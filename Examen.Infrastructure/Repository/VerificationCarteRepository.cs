using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository.IPreserieRepo;
using Asteel.ApplicationCore.Record.Proto.Response;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository
{
    public class VerificationCarteRepository : IVerificationCarteRepository
    {
        private readonly AsteelFlash _context;

        public VerificationCarteRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task AddAsync(VerificationCarte verification)
        {
            await _context.verificationCartes.AddAsync(verification);
            await _context.SaveChangesAsync();
        }
        public async Task<List<VerificationCarteResponse>> GetDetailsByRefProduitAsync(string refProduit)
        {
            return await _context.verificationCartes
                .Include(v => v.User)
                .Where(v => v.RefProduit == refProduit)
                .Select(v => new VerificationCarteResponse(
                    v.User.Nom + " " + v.User.Prenom,
                    v.RefProduit,
                    v.ImageBase64,
                    v.DateImage
                ))
                .ToListAsync();
        }




    }
}
