
namespace Asteel.ApplicationCore.Domain.Entite
{
        public class AuditLog {
        public int Id { get; set; }
        public string? TableName { get; set; }
        public string? EntityKey { get; set; }

        public string? ResumeModifications { get; set; }
        public int UserMatricule { get; set; }
        public DateTime DateModification { get; set; }
    }
}
