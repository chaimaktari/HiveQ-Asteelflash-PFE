using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto.Response;

namespace Asteel.ApplicationCore.IRepository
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
