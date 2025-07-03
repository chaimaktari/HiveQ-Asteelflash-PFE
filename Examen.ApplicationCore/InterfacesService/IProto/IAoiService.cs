using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Record.Proto.Response;

namespace Asteel.ApplicationCore.Interfaces.IProto
{
    public interface IAoiService
    {
        Task<Aoi?> GetAoiById(int id);
        Task<List<Aoi>> GetAllAoi();
        //add aoi 
        //Task<bool> AjouterAoi(Aoi aoi, List<DefautAoi>? defauts);
         Task<bool> AjouterAoi(AddAoiDto dto, string refProduit, int userMatricule);
        //affecter probleme  a aoi
        Task<bool> AffecterDefautsModeleAsync(string refProduit, AffecterDefautDto dto, int userMatricule);
        
        Task<bool> UpdateAoi(Aoi aoi);
        Task<bool> DeleteAoi(int id);

        Task<List<AoiResponse>> GetAllAoiAvecNomByRefAsync(string refProduit);
      //  Task<bool> EstCompletAoi(string refProduit);
        Task<(bool success, bool complet)> EstCompletAoi(string refProduit);
    }
}