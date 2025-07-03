using Asteel.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.Interfaces.IProto
{
    public interface IKpiService
    {
        Task AjouterKpiAsync(KPI kpi);                         // Ajout direct d’un KPI
        Task<KPI> AjouterKpiDepuisFichierAsync(string cheminFichier, int userMatricule, string refProduit);
            Task<List<KPI>> GetAllKpiAsync();                      // Récupérer tt
    }

}
