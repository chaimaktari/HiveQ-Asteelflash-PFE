using Examen.ApplicationCore.Domain.Entite;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Asteel.ApplicationCore.Domain.Entite
{
    public class Proto
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? RefProduit { get; set; } 
        public DateTime Date { get; set; }
        [Required]
        public string? LigneProduction { get; set; } = string.Empty;
        public string? LigneProductionCms { get; set; }
        [Required]
        public string Client { get; set; } = string.Empty;
        [Required]
        public string PCB { get; set; } = string.Empty;
        public bool Reunion { get; set; } = false;
        public string? Commentaire { get; set; } = string.Empty;
        public bool ValidationNomenclature { get; set; } = false; // Validation du plan Excel
        public string? ContenueLaser { get; set; } = null;
        public string Statut { get; set; } = "inactive"; // Par défaut : création
        public int UserMatricule { get; set; }
        public User? User { get; set; }
        [NotMapped]
        public StatutAffectation? Presences { get; set; }

        public ICollection<Aoi> Aois { get; set; } = new List<Aoi>();
        public ICollection<User> UtilisateursAffectes { get; set; } = new List<User>();
        public ICollection<Derogation> Derogations { get; set; } = new List<Derogation>();
       // public ICollection<Absence>? Presences { get; set; }
        public ICollection<DefautDetectes>? DefautsDetectes { get; set; }
        [NotMapped]
        public string? AffectePar { get; set; }
    }
}