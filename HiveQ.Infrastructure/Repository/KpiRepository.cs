using HiveQ.Core.Domain.Entite;
using HiveQ.Core.IRepository;
using Microsoft.EntityFrameworkCore;


namespace HiveQ.Infrastructure.Repository
{
    public class KpiRepository : IKpiRepository
    {
        private readonly AsteelFlash _context;

        public KpiRepository(AsteelFlash context)
        {
            _context = context;
        }


        public async Task AjouterKpiAsync(KPI kpi)
        {
            _context.KPIs.Add(kpi);
            await _context.SaveChangesAsync();
        }

        public async Task<List<KPI>> GetAllKpiAsync()
        {
            return await _context.KPIs.ToListAsync();
        }
    }

}
