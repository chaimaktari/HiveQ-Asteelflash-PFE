using Asteel.ApplicationCore.Domain.Entite.serie;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asteel.ApplicationCore.Domain.Entite.ScoreCard
{
    [Table("CalculePpm")]
    public class CalculePpm
    {
        public int Id { get; set; }
        public string? Ligne { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public string? Frequence { get; set; } // "Journalier", "Hebdo", "Mensuel"
        // Données par ligne
        public int QuantiteNotOk { get; set; }
        public int QuantiteProduite { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal PpmLigne { get; set; }
        // Données globales
        public int QuantiteNotOkTotale { get; set; }
        public int QuantiteProduiteTotale { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal PpmGlobale { get; set; }

        // Champs techniques pour Power BI (stockés en base)
        public DateTime Date { get; set; }     // correspond à DateDebut ou autre repère
        public int Annee { get; set; }
        public int Mois { get; set; }
        public int Semaine { get; set; }
        //relation 
        public int? SuiviParReferenceId { get; set; }
        public SuiviParReference? SuiviParReference { get; set; }

    }
}
