using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto.Response;
using Microsoft.EntityFrameworkCore;


namespace Examen.Infrastructure.Repository
{
    public class AoiRepository : IAoiRepository
    {
        private readonly AsteelFlash _context;

        public AoiRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task<Aoi?> GetAoiById(int id)
        {
            return await _context.Aois
                .Include(a => a.Defauts)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<Aoi>> GetAllAoi()
        {
            return await _context.Aois
                .Include(a => a.Defauts)
                .ToListAsync();
        }

        public async Task AjouterAoi(Aoi aoi)
        {
            _context.Aois.Add(aoi);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAoi(Aoi aoi)
        {
            _context.Aois.Update(aoi);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAoi(Aoi aoi)
        {
            _context.Aois.Remove(aoi);
            await _context.SaveChangesAsync();
        }
        public async Task<List<DefautAoi>> GetByRefProduitAsync(string refProduit)
        {
            return await _context.DefautAois
                .Where(d => d.Aoi.RefProduit == refProduit)
                .ToListAsync();
        }


        //a supp
        public async Task<Aoi?> GetAoiByRefProduitAsync(string refProduit)
        {
            return await _context.Aois

                .FirstOrDefaultAsync(f => f.RefProduit == refProduit);
        }

        public async Task<List<AoiResponse>> GetAllAoiAvecNomByRefAsync(string refProduit)
        {
            return await _context.Aois
                .Where(a => a.RefProduit == refProduit)
                .Include(a => a.User)
                .Include(a => a.Defauts)
                .Select(a => new AoiResponse
                {
                    Carte_model = a.Carte_model,
                    Tracabilite = a.Tracabilite,
                    Prog_valide = a.Prog_valide,
                    RefProduit = a.RefProduit,
                    UserMatricule = a.UserMatricule,
                    NomComplet = a.User.Nom + " " + a.User.Prenom,
                    Defauts = a.Defauts.Select(d => new DefautAoiDto
                    {
                        Repere_Topo = d.Repere_Topo,
                        Defaut = d.Defaut,
                        Position = d.Position,
                        EstDetecte = d.EstDetecte

                    }).ToList()
                })
                .ToListAsync();
        }


        public async Task<bool> EstCompletAoi(string refProduit)
        {
            return await _context.Aois.AnyAsync(a => a.RefProduit == refProduit);
        }
    }
}
