using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository
{
    public class DefautDetecteRepository : IDefautDetecteRepository
    {
        private readonly AsteelFlash _context;

        public DefautDetecteRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task AjouterAsync(DefautDetectes defaut)
        {
          
            var protoExiste = await _context.Protos.AnyAsync(p => p.RefProduit == defaut.RefProduit);

            if (!protoExiste)
                throw new Exception($"❌ Le RefProduit '{defaut.RefProduit}' n'existe pas dans la table Protos.");

            _context.DefautsDetectes.Add(defaut);
            await _context.SaveChangesAsync();
        }


        public async Task<List<DefautDetectes>> GetByRefProduitAsync(string refProduit)
        {
            return await _context.DefautsDetectes
                .Where(d => d.RefProduit == refProduit)
                .ToListAsync();
        }

        public async Task SupprimerAsync(int id)
        {
            var defaut = await _context.DefautsDetectes.FindAsync(id);
            if (defaut != null)
            {
                _context.DefautsDetectes.Remove(defaut);
                await _context.SaveChangesAsync();
            }
        }

        public async Task MettreAJourAsync(int id, AddDefautDetecteDto dto)
        {
            var defaut = await _context.DefautsDetectes.FindAsync(id);
            if (defaut != null)
            {
                defaut.RepereTopo = dto.RepereTopo;
                defaut.Description = dto.Description;
                defaut.Quantite = dto.Quantite;
                defaut.Typologie = dto.Typologie;
                defaut.Action = dto.Action;
                defaut.Commentaire = dto.Commentaire;

                await _context.SaveChangesAsync();
            }
        }
    }

}
