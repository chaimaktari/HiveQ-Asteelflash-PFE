using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto;

namespace HiveQ.Core.Interfaces.IProto
{
    public interface IPdcaService
    {
        Task AjouterPdcaAsync(AddPdcaDto dto, int userMatricule);
        Task<List<PdcaGroupByEtapeDto>> GetPdcasGroupesParEtapeAsync(string refProduit);
        Task<List<Pdca>> GetPdcasEnRetardAsync();
        Task<bool> UpdatePdcaAsync(int id, UpdatePdcaDto dto);
        Task<bool> DeletePdcaAsync(int id);
        Task EnvoyerAlertesPdcasAsync();
        //count par proto
        Task<int> CountByRefProduitAsync(string refProduit);
        //count par proto et etapes
        Task<int> CountByRefProduitAndEtapeAsync(string refProduit, string etape);
        //pr changer etat du pdca
        Task<bool> ModifierEtatResolutionAsync(int id, bool estResolue);
        Task<Pdca?> GetByIdAsync(int id);


    }
}
