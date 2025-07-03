using Examen.ApplicationCore.Domain.Entite;


namespace Asteel.ApplicationCore.Domain.Entite
{
    public class Dek
    { //laser ==> DEK ==> SPI
        public int Id { get; set; }
        public DateTime DateDek { get; set; } = DateTime.Now;
        public string? Caisson { get; set; }
        public string? RefCreme { get; set; }
        public string? Pouchoir { get; set; }
        public string? Force_racle_avant { get; set; }
        public string? Force_racle_arriere { get; set; }
        public string? Vitesse_racle_avant { get; set; }
        public string? Vitesse_racle_arrier { get; set; }
        public string? Vitesse_demoulage { get; set; }
        public int UserMatricule { get; set; } //cle pr user
        public User? User { get; set; }
        public string? RefProduit { get; set; } //cle vers proto 
    }
}
