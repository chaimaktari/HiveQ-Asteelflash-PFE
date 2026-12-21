using HiveQ.Core.Domain.Entite;

namespace HiveQ.Core.Interfaces
{
    public interface IAuditLogService
    {
        Task LogChangesAsync<T>(T ancien, T nouveau, string entityKey, int userMatricule);
        Task<List<AuditLog>> ObtenirParRefEntityEtNomAsync(string entityKey, string tableName);

    }
}