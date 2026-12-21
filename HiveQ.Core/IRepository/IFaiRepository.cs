using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto.Response;

namespace HiveQ.Core.IRepository
{
    public interface IFaiRepository
    {
        Task AjouterFaiAsync(Fai fai);
        Task<Fai?> GetByIdAsync(int id);
        Task<List<Fai>> GetAllAsync();
        Task UpdateFaiAsync(Fai fai);
        Task DeleteFaiAsync(Fai fai);
        Task<List<FaiFullResponse>> GetFaiFullByRefAsync(string refProduit);
        Task<bool> EstCompletFais(string refProduit);
    }
}