using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto.Response;

namespace HiveQ.Core.IRepository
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
