using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto.Response;


namespace HiveQ.Core.Interfaces
{
    public interface IVerificationCarteService
    {
        Task<bool> AddVerificationAsync(string imageBase64, int userMatricule, string refProduit);
       
        Task<List<VerificationCarteResponse>> GetDetailsByRefProduitAsync(string refProduit);
    }
}
