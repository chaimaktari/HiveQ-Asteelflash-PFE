using Examen.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.Domain.Entite
{
    public class Fai
    {
        public int Id { get; set; }
        public DateTime DateFAI { get; set; } = DateTime.Now;
        public bool EtatCarte { get; set; }
        public string RefProduit { get; set; } = string.Empty; 
        public int UserMatricule { get; set; }
        public User? User { get; set; }
        public ICollection<DefautFai>? Defauts { get; set; } 
    }
}
