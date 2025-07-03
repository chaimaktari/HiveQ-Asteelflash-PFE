using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto.Response;

namespace Asteel.ApplicationCore.IRepository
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