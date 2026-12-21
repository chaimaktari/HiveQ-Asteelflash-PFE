using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto.Response;

namespace HiveQ.Core.IRepository
{
    public interface IAoiRepository
    {
        Task<Aoi?> GetAoiById(int id);
        Task<List<Aoi>> GetAllAoi();
        Task AjouterAoi(Aoi aoi);
        Task UpdateAoi(Aoi aoi);
        Task DeleteAoi(Aoi aoi);
        Task<List<AoiResponse>> GetAllAoiAvecNomByRefAsync(string refProduit);
        Task<bool> EstCompletAoi(string refProduit);
       }
}
