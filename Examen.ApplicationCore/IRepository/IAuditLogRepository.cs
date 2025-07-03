using Asteel.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.IRepository
{
    public interface IAuditLogRepository
    {
        Task AjouterAuditLogAsync(AuditLog log);
        Task<List<AuditLog>> ObtenirToutAsync();


    }

}
