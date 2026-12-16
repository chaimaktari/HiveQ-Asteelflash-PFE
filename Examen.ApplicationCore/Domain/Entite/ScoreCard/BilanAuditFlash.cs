using System.ComponentModel.DataAnnotations.Schema;
namespace Asteel.ApplicationCore.Domain.Entite.ScoreCard
{
    [Table("BilanAuditFlashs")]
    public class BilanAuditFlash {
     public int Id { get; set; }
     public string Ligne { get; set; } = null!;
     public DateTime DateCalcul { get; set; }   // 🕓 Horodatage du jour/semaine/mois
     [Column(TypeName = "decimal(18,3)")]
     public decimal Score { get; set; }          
     public string Type { get; set; } = null!;  // "JOURNALIER", "HEBDOMADAIRE", "MENSUEL"
        }
    }