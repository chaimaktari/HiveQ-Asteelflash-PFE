using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto;
using HiveQ.Core.Record.Proto.Response;

namespace HiveQ.Core.Interfaces.IProto
{
    public interface IFourService
    {
        Task<List<Four>> GetAll();
        Task<Four?> GetById(int id);
        Task<bool> Add(AddFourDto dto, int userMatricule, string refProduit);
        Task<bool> Update(Four four);
        Task<bool> Delete(int id);

        Task<FourResponse?> GetFourAvecNomByRefAsync(string refProduit);
        Task<(bool success, bool complet)> EstCompletAoi(string refProduit);
    }
}
