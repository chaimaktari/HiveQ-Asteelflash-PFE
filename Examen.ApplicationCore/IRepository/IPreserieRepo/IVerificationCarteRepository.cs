using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto.Response;

namespace Asteel.ApplicationCore.IRepository.IPreserieRepo
{
    public interface IVerificationCarteRepository
    {
        Task AddAsync(VerificationCarte verification);
        Task<List<VerificationCarteResponse>> GetDetailsByRefProduitAsync(string refProduit);

    }
}
