using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveQ.Core.InterfacesService
{
    public interface IDashboardService
    {
        Task<double> CalculerFpyMensuelGlobalAsync();
        Task<decimal> GetRebutMensuelAsync();
        Task<int> CountDefautsDuMoisAsync();
        Task<decimal> GetPpmGlobalJournalierAsync();
    }
}
