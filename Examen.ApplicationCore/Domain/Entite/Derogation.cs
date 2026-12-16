using Examen.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.Domain.Entite
{
    public class Derogation
    {
        public int Id { get; set; }
       
        public int? DerogationReference { get; set; }
        public string? DerogationSujet { get; set; }
        public string? DerogationFichierPath { get; set; }

        public DateTime DateDerogation { get; set; }
     
        public string? RefProduit { get; set; }

        public string? Etape { get; set; }   // Ex: "AOI", "RX", "FAI"
        public int? UserMatricule { get; set; }
        public User? User { get; set; }

     
    }
}