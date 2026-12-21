using HiveQ.Core.Domain.Entite;

namespace HiveQ.Core.Interfaces.IProto
{
    public interface IKpiService
    {
        Task AjouterKpiAsync(KPI kpi);                 
        Task<KPI> AjouterKpiDepuisFichierAsync(string cheminFichier, int userMatricule, string refProduit);
        Task<List<KPI>> GetAllKpiAsync();                  
    }

}
