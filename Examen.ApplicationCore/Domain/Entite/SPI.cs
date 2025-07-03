using Examen.ApplicationCore.Domain.Entite;


namespace Asteel.ApplicationCore.Domain.Entite
{ //dek => spi => machine de pose
    public class SPI
    {
        public int Id { get; set; }
        public DateTime heur { get; set; } = DateTime.Now;
        public bool Etat_Carte { get; set; }
        public bool Tracabilite { get; set; }
        public int UserMatricule { get; set; }
        public User? User { get; set; }
        public string? RefProduit { get; set; } //avec vpp
    }
}
