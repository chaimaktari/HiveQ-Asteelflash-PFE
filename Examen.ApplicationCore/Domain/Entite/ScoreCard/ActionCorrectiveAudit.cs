using Asteel.ApplicationCore.Entities;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Asteel.ApplicationCore.Domain.Entite.ScoreCard
{
    [Table("ActionCorrectiveAudit")]
    public class ActionCorrectiveAudit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string QuestionId { get; set; } = string.Empty; // ex : Doc1_1

        public string Description { get; set; } = string.Empty;

        // Clé étrangère vers AuditFlash
        public int AuditFlashId { get; set; }
        public AuditFlash? AuditFlash { get; set; }
    }

}
