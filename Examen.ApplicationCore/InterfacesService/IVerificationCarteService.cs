using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto.Response;


namespace Asteel.ApplicationCore.Interfaces
{
    public interface IVerificationCarteService
    {
        Task<bool> AddVerificationAsync(string imageBase64, int userMatricule, string refProduit);
       
        Task<List<VerificationCarteResponse>> GetDetailsByRefProduitAsync(string refProduit);
    }
}
