using HiveQ.Core.Domain.Entite;

namespace HiveQ.Core.IRepository
{
    public interface IAuditLogRepository
    {
        Task AjouterAuditLogAsync(AuditLog log);
        Task<List<AuditLog>> ObtenirToutAsync();


    }

}
