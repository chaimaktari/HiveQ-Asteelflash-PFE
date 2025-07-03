using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Record.Proto.Response;

namespace Asteel.ApplicationCore.Interfaces.IProto
{
        public interface IDekService
        {
         Task<(bool Success, string Message)> AjouterDekAsync(string refProduit, AddDekDto dto, int userMatricule);
        Task<(bool Success, string Message)> SupprimerDekAsync(string refProduit);

        Task<Dek?> GetDekByRefProduitAsync(string refProduit);
         Task<DekResponse?> GetDekAvecNomByRefAsync(string refProduit);
        Task<(bool success, bool complet)> EstCompletDek(string refProduit);
        
        }

}
