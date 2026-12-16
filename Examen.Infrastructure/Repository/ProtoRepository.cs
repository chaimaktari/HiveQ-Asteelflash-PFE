using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository
{
    public class ProtoRepository : IProtoRepository
    {
        private readonly AsteelFlash _context;

        public ProtoRepository(AsteelFlash context)
        {
            _context = context;
        }
        public void Ajouter(Proto proto)
        {

            _context.Protos.Add(proto);
            _context.SaveChanges();
        }
        //pr validation proto
        public void MettreAJour(Proto proto)
        {
            var existingProto = _context.Protos.SingleOrDefault(p => p.RefProduit == proto.RefProduit);

            if (existingProto is null)
            {
                Console.WriteLine($"❌ Erreur : Prototype avec RefProduit '{proto.RefProduit}' non trouvé.");
                return;
            }

            // Mise à jour explicite des propriétés
            _context.Entry(existingProto).CurrentValues.SetValues(new
            {
                proto.Client,
                proto.Date,
                proto.LigneProduction,
                proto.PCB,
             proto.Commentaire,
                proto.Reunion,
                proto.ValidationNomenclature,
                proto.Statut
            });

            try
            {
                _context.SaveChanges();
                Console.WriteLine($"✅ Mise à jour réussie du prototype '{proto.RefProduit}'.");
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"❌ Erreur de mise à jour en base de données pour '{proto.RefProduit}' : {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur inattendue lors de la mise à jour du prototype '{proto.RefProduit}' : {ex.Message}");
            }
        }

        public Proto ObtenirParRef(string refProduit)
        {
            return _context.Protos.FirstOrDefault(p => p.RefProduit == refProduit); ;
        }

        public async Task<Proto?> GetByRefProduitAsync(string refProduit)
        {
            return await _context.Protos.FirstOrDefaultAsync(p => p.RefProduit == refProduit);
        }
        //PR Methode log
        public async Task MettreAJourAsync(Proto proto)
        {
            var existingProto = await _context.Protos.FirstOrDefaultAsync(p => p.RefProduit == proto.RefProduit);

            if (existingProto == null)
            {
                Console.WriteLine($"❌ Prototype '{proto.RefProduit}' introuvable.");
                return;
            }

            _context.Entry(existingProto).CurrentValues.SetValues(proto);

            try
            {
                await _context.SaveChangesAsync();
                Console.WriteLine($"✅ Prototype '{proto.RefProduit}' mis à jour avec succès.");
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"❌ Erreur DB : {dbEx.InnerException?.Message ?? dbEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur inattendue : {ex.Message}");
            }
        }

        public List<Proto> ObtenirTous()
        {

            return _context.Protos.ToList();
            }
     
        public async Task<List<Proto>> ObtenirTousLesProtos()
            {
                return await _context.Protos.ToListAsync();
            }


        //pr le laser
        public async Task<Proto?> ObtenirParRefAsync(string refProduit)
        {
            return await _context.Protos.FirstOrDefaultAsync(p => p.RefProduit == refProduit);
        }


        public async Task SupprimerProtoAsync(Proto proto)
        {
            _context.Protos.Remove(proto);
            await _context.SaveChangesAsync();
        }


        public async Task<Proto?> ObtenirParIdAsync(string refProduit)
        {
            return await _context.Protos
                .Include(p => p.UtilisateursAffectes)
                .FirstOrDefaultAsync(p => p.RefProduit == refProduit);
        }


    }
}

