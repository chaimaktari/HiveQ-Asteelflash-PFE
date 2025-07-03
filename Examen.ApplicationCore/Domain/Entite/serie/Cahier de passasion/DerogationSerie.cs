
using System.ComponentModel.DataAnnotations;

namespace Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion
{
    public class DerogationSerie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int Numero { get; set; }
        public string? Objet { get; set; }
        // Clé étrangère vers SuiviParReference
        [Required]
        public int SuiviParReferenceId { get; set; }
        public SuiviParReference? SuiviParReference { get; set; }
        public int Matricule { get; set; }  // Matricule de l'opérateur
    }
}
