using Examen.ApplicationCore.Domain.Entite;


namespace Asteel.ApplicationCore.Domain.Entite
{//Spi => MachineDePose => FAI
    public class MachineDePose
    {
        public int Id { get; set; }
        public DateTime Horaire { get; set; } = DateTime.Now;
        public bool Tracabilite { get; set; }
        public int UserMatricule { get; set; }
        public User? User { get; set; }
        public string? RefProduit { get; set; }
    }
}
