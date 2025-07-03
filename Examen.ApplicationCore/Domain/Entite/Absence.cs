using Examen.ApplicationCore.Domain.Entite;


namespace Asteel.ApplicationCore.Domain.Entite
{
    public class Absence
    {
        public int Id { get; set; }

        public int UserMatricule { get; set; }
        public User? User { get; set; }
       
        public string RefProduit { get; set; } = string.Empty;
     //   public Proto Proto { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;
        public bool EstPresent { get; set; } // true = présent, false = absent

        public string Motif { get; set; } = string.Empty;   // optionnel : maladie, congé, etc.
    }
}
