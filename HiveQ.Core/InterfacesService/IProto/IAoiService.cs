using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto;
using HiveQ.Core.Record.Proto.Response;

namespace HiveQ.Core.Interfaces.IProto
{
    public interface IAoiService
    {
        Task<Aoi?> GetAoiById(int id);
        Task<List<Aoi>> GetAllAoi();
         Task<bool> AjouterAoi(AddAoiDto dto, string refProduit, int userMatricule);
        //affecter probleme  a Aoi
        Task<bool> AffecterDefautsModeleAsync(string refProduit, AffecterDefautDto dto, int userMatricule);
        Task<bool> UpdateAoi(Aoi aoi);
        Task<bool> DeleteAoi(int id);
        Task<List<AoiResponse>> GetAllAoiAvecNomByRefAsync(string refProduit);
        Task<(bool success, bool complet)> EstCompletAoi(string refProduit);
    }
}