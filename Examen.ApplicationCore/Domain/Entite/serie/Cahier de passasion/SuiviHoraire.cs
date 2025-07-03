using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asteel.ApplicationCore.Domain.Entite.serie
{
    namespace Asteel.ApplicationCore.Domain.Entite.serie
    {
        public class SuiviHoraire
        {
            [Key]
            public int Id { get; set; }
            [Required]
            public TimeSpan HeureDebut { get; set; }
            [Required]
            public TimeSpan HeureFin { get; set; }
            public int Quantite { get; set; }
            public int Defauts { get; set; }
            [Column(TypeName = "decimal(18,3)")]
            public decimal PPM { get; set; }
            [Column(TypeName = "decimal(18,3)")]
            public decimal PPMCarte { get; set; }

            [Column(TypeName = "decimal(18,3)")]
            public decimal FPY { get; set; }
            public string? Ligne { get; set; }
            // Clé étrangère vers SuiviParReference
            public int SuiviParReferenceId { get; set; }
            public SuiviParReference? SuiviParReference { get; set; }
            public string? ReferanceCartes { get; set; }

        }
    }

}
