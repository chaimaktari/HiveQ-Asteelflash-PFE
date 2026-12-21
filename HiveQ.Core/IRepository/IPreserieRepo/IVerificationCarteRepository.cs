using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto.Response;

namespace HiveQ.Core.IRepository.IPreserieRepo
{
    public interface IVerificationCarteRepository
    {
        Task AddAsync(VerificationCarte verification);
        Task<List<VerificationCarteResponse>> GetDetailsByRefProduitAsync(string refProduit);

    }
}
