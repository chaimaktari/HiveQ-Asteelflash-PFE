using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Record.Proto.Response;
namespace Asteel.ApplicationCore.Interfaces.IProto
{
    public interface IFaiService
    {
        Task<bool> AjouterFaiAsync(AddFaiDto dto, int userMatricule, string refProduit);
        Task<Fai?> GetByIdAsync(int id);
        Task<List<Fai>> GetAllAsync();
        Task<bool> UpdateFaiAsync(Fai fai);
        Task<bool> DeleteFaiAsync(int id);
        Task<List<FaiFullResponse>> GetFaiFullByRefAsync(string refProduit);


        Task<(bool success, bool complet)> EstCompletFais(string refProduit);
        


        }
}