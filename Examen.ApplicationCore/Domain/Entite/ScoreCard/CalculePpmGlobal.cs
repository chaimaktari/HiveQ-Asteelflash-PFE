using System.ComponentModel.DataAnnotations.Schema;

namespace Asteel.ApplicationCore.Domain.Entite.ScoreCard
{
    [Table("CalculePpmGlobal")]
    public class CalculePpmGlobal
    {
        public int Id { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public string? Frequence { get; set; }

        public int QuantiteProduiteTotale { get; set; }
        public int QuantiteNotOkTotale { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal PpmGlobale { get; set; }

        public DateTime Date { get; set; }
        public int Annee { get; set; }
        public int Mois { get; set; }
        public int Semaine { get; set; }


    }
}