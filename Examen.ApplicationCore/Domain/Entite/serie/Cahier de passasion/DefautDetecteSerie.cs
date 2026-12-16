using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion
{
    public class DefautDetecteSerie
    {
        [Key]
        public int Id { get; set; }

        // Clé étrangère vers SuiviParReference
        public int SuiviParReferenceId { get; set; }
        public SuiviParReference? SuiviParReference { get; set; }

        // Champ duplicatif pour affichage
        public string? ReferanceCartes { get; set; }

        [Required]

        public string? RefComposant { get; set; } = string.Empty;

        [Required]
        public string? Typologie { get; set; } = string.Empty;

        public int Quantite { get; set; } = 1;

        public DateTime HeureDetection { get; set; } = DateTime.Now;

        public string? PartNumber { get; set; }

        public int NumIntervention { get; set; }

        [StringLength(100)]
        public string? ActionPilote { get; set; }

        [StringLength(500)]
        public string? Commentaire { get; set; }
        public string? ImageBase64 { get; set; }

    }
}
