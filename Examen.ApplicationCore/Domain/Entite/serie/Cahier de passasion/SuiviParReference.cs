using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Asteel.ApplicationCore.Domain.Entite.serie.Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;
using Examen.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Domain.Entite.ScoreCard;

namespace Asteel.ApplicationCore.Domain.Entite.serie
{
    public class SuiviParReference
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? ReferanceCartes { get; set; }
      
        [Required]
        public TimeSpan HeureDebut { get; set; }
        [Required]
        public TimeSpan HeureFin { get; set; }
        public int Carte_NG { get; set; }
        public int Rebut { get; set; }
        public string? ligne { get; set; }
        // Données importées depuis Excel
        public int CartesKO { get; set; }
        public int GoodPcb { get; set; }
        public int TotalProduit { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal PPM { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal PPM_Composant { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal FPY { get; set; }

        // Traceabilité
        public DateTime DateImport { get; set; } = DateTime.Now;
        public string? NomFichier { get; set; }
        [ForeignKey("User")]
        public int Matricule { get; set; }
       public User? User { get; set; }
        [Required]
        // Relation 1 to * avec SuiviHoraire
        public ICollection<SuiviHoraire> SuivisHoraires { get; set; } = new List<SuiviHoraire>();
        // Relation 1-to-many avec DefautDetecteSerie
        public ICollection<DefautDetecteSerie> DefautsDetectes { get; set; } = new List<DefautDetecteSerie>();
        //Relation 1-to-many avec DerogationSerie
        public ICollection<DerogationSerie> DerogationsSerie { get; set; } = new List<DerogationSerie>();
        public ICollection<CalculePpm> CalculesPpm { get; set; } = new List<CalculePpm>();

    }
}
