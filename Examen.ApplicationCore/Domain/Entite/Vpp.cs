using System.ComponentModel.DataAnnotations;
using Examen.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.Domain.Entite
{
    public class Vpp
    {
        [Key]
        public int Id { get; set; }
        public string? CodeArticle { get; set; }
        public DateTime DateVpp { get; set; } = DateTime.Now;

        public string? Description { get; set; }
        public string? Commentaire { get; set; }
        public string? Valeur_mesure { get; set; }
        public string? Test { get; set; }

        // Relation avec User
        public int UserMatricule { get; set; }
        public User? User { get; set; }
        
        public string? RefProduit { get; set; }  // FK vers Proto
      
    }
}