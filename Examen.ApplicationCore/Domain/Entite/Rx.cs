using Examen.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.Domain.Entite
{
    public class Rx
    {
        public int Id { get; set; }

        public DateTime DateRx { get; set; } = DateTime.Now;

        public bool Etat { get; set; }
        
        public int UserMatricule { get; set; }

        public User? User { get; set; }

        public string RefProduit { get; set; } = string.Empty;

        public ICollection<RxDefaut>? Defauts { get; set; }
    }
}
