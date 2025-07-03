using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Microsoft.EntityFrameworkCore;


namespace Examen.Infrastructure.Repository
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly AsteelFlash _context;

        public AuditLogRepository(AsteelFlash context)
        {
            _context = context;
        }
        public async Task AjouterAuditLogAsync(AuditLog log)
        {
            await _context.AuditLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }

        public async Task<List<AuditLog>> ObtenirToutAsync()
        {
            return await _context.AuditLogs.ToListAsync();
        }

    }

}
