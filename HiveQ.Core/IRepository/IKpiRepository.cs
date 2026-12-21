using HiveQ.Core.Domain.Entite;

using System.Threading.Tasks;

namespace HiveQ.Core.IRepository
{
    public interface IKpiRepository
    {
        Task AjouterKpiAsync(KPI kpi);
        Task<List<KPI>> GetAllKpiAsync();
    }



}
