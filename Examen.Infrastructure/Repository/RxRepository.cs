using Microsoft.EntityFrameworkCore;
using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto.Response;
using System.Linq;

namespace Examen.Infrastructure.Repository
{
    public class RxRepository : IRxRepository

    {

        private readonly AsteelFlash _context;

        public RxRepository(AsteelFlash context)
        {
            _context = context;
        }
        public async Task AddRxAsync(Rx rx)
        {
            _context.Rxs.Add(rx);
            await _context.SaveChangesAsync();
        }

      

        public async Task<bool> EstCompletRx(string refProduit)
        {
            return await _context.Rxs.AnyAsync(a => a.RefProduit == refProduit);
        }

        public async Task<List<RxResponse>> GetAllRxAvecNomByRefAsync(string refProduit)
        {
            return await _context.Rxs
                .Where(r => r.RefProduit == refProduit)
                .Include(r => r.User)
                .Include(r => r.Defauts)
                .Select(r => new RxResponse(
                    r.DateRx,
                    r.Etat ? "bon" : "mauvais",
                    r.RefProduit,
                    r.UserMatricule,
                    r.User.Nom + " " + r.User.Prenom,
                    r.Defauts.Select(d => new DefautRxResponse(d.RepereTopo, d.Defaut)).ToList()
                ))
                .ToListAsync();
        }




    }

}
