using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Examen.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.Domain.Entite
{
    public class Laser
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string? Contenue { get; set; } // Champ scanné (clé primaire)
        public DateTime DateLaser { get; set; } = DateTime.Now;

        public DateTime Horaire { get; set; } = DateTime.Now;
        public string? ImageBase64 { get; set; }

        public int UserMatricule { get; set; }

        public User? User { get; set; }

        public string? RefProduit { get; set; }
     
        public string? CodeArticle { get; set; } // Clé étrangère vers VPP

    }
}
