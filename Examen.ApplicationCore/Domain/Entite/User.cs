
using Asteel.ApplicationCore.Domain.Entite;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Examen.ApplicationCore.Domain.Entite
{
    public enum UserRole
    {

        ADMIN,
        ING_QUALITE,
        ING_PROCESS,
        CONTROLEUR,
        TECHNICIENNE,
        CONDUCTEUR
    }
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Matricule { get; set; }
     
        public string? Nom { get; set; }
        public string? Prenom { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public DateTime HeurCx { get; set; } = DateTime.Now;
        [Required]
        [DataType(DataType.Password)]
        [MinLength(6)]
        public string? MotDePasse { get; set; }
        public string? Role { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

        public ICollection<Absence>? Absences { get; set; }

        public ICollection<Proto> Protos { get; set; } = new List<Proto>();

        public ICollection<Proto> ProtosAffectes { get; set; } = new List<Proto>();
        public ICollection<Vpp>? Vpps { get; set; }
        [NotMapped]
        public StatutAffectation? StatutAffectationPourProto { get; set; } // juste pour l'affichage
        [NotMapped]
        public string? NomExterneAffectation { get; set; }

    }
}