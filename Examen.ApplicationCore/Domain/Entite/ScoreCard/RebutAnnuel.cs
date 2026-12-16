
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asteel.ApplicationCore.Domain.Entite.ScoreCard
{
    

    [Table("RebutAnnuel")]
    public class RebutAnnuel
    {
        [Key]
        public int Id { get; set; }

        public int Annee { get; set; }

        public int Semaine { get; set; }

        public int Mois { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal ValeurRebutEuros { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal ValeurCaEuros { get; set; }

        [Column(TypeName = "decimal(5,3)")]
        public decimal TauxRebutPourcent { get; set; }
    }

}
