using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto;
using HiveQ.Core.Record.Proto.Response;

namespace HiveQ.Core.Interfaces.IProto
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
