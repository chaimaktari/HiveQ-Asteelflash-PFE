using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces;
using Asteel.ApplicationCore.IRepository;

namespace Asteel.ApplicationCore.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _auditLogRepository;

        public AuditLogService(IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        public async Task LogChangesAsync<T>(T ancien, T nouveau, string entityKey, int userMatricule)
        {
            var tableName = typeof(T).Name;
            var properties = typeof(T).GetProperties();
            var modifications = new List<string>();

            foreach (var prop in properties)
            {
                var oldValue = prop.GetValue(ancien)?.ToString() ?? "NULL";
                var newValue = prop.GetValue(nouveau)?.ToString() ?? "NULL";

                if (oldValue != newValue)
                {
                    modifications.Add($"{prop.Name}: {oldValue} → {newValue}");
                }
            }

            if (modifications.Any())
            {
                var resume = string.Join(" | ", modifications);

                var log = new AuditLog
                {
                    TableName = tableName,
                    EntityKey = entityKey,
                    ResumeModifications = resume,
                    UserMatricule = userMatricule,
                    DateModification = DateTime.UtcNow
                };

                await _auditLogRepository.AjouterAuditLogAsync(log);
            }
        }
        public async Task<List<AuditLog>> ObtenirParRefEntityEtNomAsync(string entityKey, string tableName)
        {
            var logs = await _auditLogRepository.ObtenirToutAsync();
            return logs
                .Where(l => l.TableName == tableName && l.EntityKey == entityKey)
                .OrderByDescending(l => l.DateModification)
                .ToList();
        }


    }
}