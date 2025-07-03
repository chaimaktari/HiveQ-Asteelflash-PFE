using Asteel.ApplicationCore.Domain.Entite;

using System.Threading.Tasks;

namespace Asteel.ApplicationCore.IRepository
{
    public interface IKpiRepository
    {
        Task AjouterKpiAsync(KPI kpi);
        Task<List<KPI>> GetAllKpiAsync();
    }



}
