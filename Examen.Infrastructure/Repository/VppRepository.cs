using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository
{
    public class VppRepository : IVppRepository
    {
        private readonly AsteelFlash _context;

        public VppRepository(AsteelFlash context)
        {
            _context = context;
        }

        public void Ajouter(Vpp vpp)
        {
            _context.vpps.Add(vpp);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }


        public async Task<Vpp?> GetByCodeArticleAndRefProduit(string codeArticle, string refProduit)
        {
            return await _context.vpps
                .FirstOrDefaultAsync(v => v.CodeArticle == codeArticle && v.RefProduit == refProduit);
        }


        public async Task<List<string>> GetAllCodeArticlesByRefAsync(string refProduit)
        {
            return await _context.vpps
                .Where(v => v.RefProduit == refProduit)
                .Select(v => v.CodeArticle.ToUpper())
                .ToListAsync();
        }


        public async Task<bool> ExisteAsync(string refProduit, string codeArticle)
        {
            return await _context.vpps.AnyAsync(v =>
                v.RefProduit == refProduit &&
                v.CodeArticle == codeArticle.ToUpper());
        }
        //a elimine
        public async Task<Vpp?> ObtenirVppAsync(string refProduit, string codeArticle)
        {
            return await _context.vpps
                .FirstOrDefaultAsync(v =>  v.RefProduit == refProduit &&   v.CodeArticle == codeArticle);
        }

        //pr verifier si il sont complet les ref bobine ou nn
        public async Task<List<string>> GetCodesByRefProduitAsync(string refProduit)
        {
            return await _context.vpps
                .Where(v => v.RefProduit == refProduit)
                .Select(v => v.CodeArticle)
                .ToListAsync();
        }
        //delete

        public void Supprimer(Vpp vpp)
        {
            _context.vpps.Remove(vpp);
        }
        //getvpp par Proto

        public async Task<List<VppAvecNomDto>> GetAllWithUserAsync(string refProduit)
        {
            return await _context.vpps
                .Include(v => v.User)
                .Where(v => v.RefProduit == refProduit)
                .Select(v => new VppAvecNomDto
                {
                    CodeArticle = v.CodeArticle,
                    Description = v.Description,
                    Valeur_mesure = v.Valeur_mesure,
                    Commentaire = v.Commentaire,
                    RefProduit = v.RefProduit,
                    Test = v.Test,
                    NomComplet = v.User.Nom + " " + v.User.Prenom
                })
                .ToListAsync();
        }


    }
}
