using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto;

namespace Asteel.ApplicationCore.Services.ProtoService
{
    //fichier E.I
    public class DefautService : IDefautService
    {
        private readonly IDefautDetecteRepository _repo;

        public DefautService(IDefautDetecteRepository repo)
        {
            _repo = repo;
        }
        public async Task AjouterDefautAsync(string refProduit, int userMatricule, AddDefautDetecteDto dto)
        {
            // ✅ Vérifie que la typologie demandée est autorisée
            if (!TypologieDefaut.Liste.Contains(dto.Typologie))
                throw new ArgumentException($"❌ Typologie non valide : {dto.Typologie}");
            var defaut = new DefautDetectes
            {
                RepereTopo = dto.RepereTopo,
                Description = dto.Description,
                Quantite = dto.Quantite,
                Typologie = dto.Typologie, // Validée
                Action = dto.Action,
                Commentaire = dto.Commentaire,
                RefProduit = refProduit,
                UserMatricule = userMatricule
            };

            await _repo.AjouterAsync(defaut);
        }
        public async Task<List<DefautDetectes>> GetByRefProduitAsync(string refProduit)
        {
            return await _repo.GetByRefProduitAsync(refProduit);
        }

        public async Task SupprimerAsync(int id)
        {
            await _repo.SupprimerAsync(id);
        }

        public async Task MettreAJourAsync(int id, AddDefautDetecteDto dto)
        {
            await _repo.MettreAJourAsync(id, dto);
        }

    }
}
