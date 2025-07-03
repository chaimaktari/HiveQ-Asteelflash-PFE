using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto.Response;

namespace Asteel.ApplicationCore.IRepository
{
        public interface IDekRepository
        {
            Task AjouterDekAsync(Dek dek);
            Task<Dek?> ObtenirDekParRefEtMatriculeAsync(string refProduit, int userMatricule);

        Task<Dek?> GetByRefProduitAsync(string refProduit);
        Task SupprimerAsync(Dek dek);
        Task<DekResponse?> GetDekAvecNomByRefAsync(string refProduit);
        Task<bool> EstCompletDek(string refProduit);
    }
}
