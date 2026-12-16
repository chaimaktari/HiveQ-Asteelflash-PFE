using Examen.ApplicationCore.Domain.Entite;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asteel.ApplicationCore.Domain.Entite
{
    public enum StatutAffectation
    {
        EN_ATTENTE,
        ACCEPTE,
        REFUSE
    }
    public class Absence
    {
        public int Id { get; set; }
        public int UserMatricule { get; set; }
        public User? User { get; set; }   
        public string RefProduit { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public bool EstPresent { get; set; } 
        public string Motif { get; set; } = string.Empty;   // optionnel : maladie, congé, etc.
        public StatutAffectation Statut { get; set; } = StatutAffectation.EN_ATTENTE;
        public string? NomExterne { get; set; } // nvarchar(max)
      
        public string? AffectePar { get; set; } // nvarchar(max)

    }
}
