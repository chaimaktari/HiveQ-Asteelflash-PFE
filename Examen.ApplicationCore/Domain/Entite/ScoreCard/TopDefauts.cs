using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.Domain.Entite.ScoreCard
{
    [Table("TopDefauts")]
    public class TopDefauts
    {
        [Key]
        public int Id { get; set; }

        public int Annee { get; set; }

        [Required]
        public string Mois { get; set; } = string.Empty;

        // TOP 1 à 5 Défauts
        public string Top1Defaut { get; set; } = string.Empty;
        public int QuantiteTop1Defaut { get; set; }

        public string Top2Defaut { get; set; } = string.Empty;
        public int QuantiteTop2Defaut { get; set; }

        public string Top3Defaut { get; set; } = string.Empty;
        public int QuantiteTop3Defaut { get; set; }

        public string Top4Defaut { get; set; } = string.Empty;
        public int QuantiteTop4Defaut { get; set; }

        public string Top5Defaut { get; set; } = string.Empty;
        public int QuantiteTop5Defaut { get; set; }

        // TOP 1 à 5 Références
        public string Top1Reference { get; set; } = string.Empty;
        public int QuantiteTop1Reference { get; set; }

        public string Top2Reference { get; set; } = string.Empty;
        public int QuantiteTop2Reference { get; set; }

        public string Top3Reference { get; set; } = string.Empty;
        public int QuantiteTop3Reference { get; set; }

        public string Top4Reference { get; set; } = string.Empty;
        public int QuantiteTop4Reference { get; set; }

        public string Top5Reference { get; set; } = string.Empty;
        public int QuantiteTop5Reference { get; set; }

        public DateTime DateGeneration { get; set; } = DateTime.Now;
    }

}
