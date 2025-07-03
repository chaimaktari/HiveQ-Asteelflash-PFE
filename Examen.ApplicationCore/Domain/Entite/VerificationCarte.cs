using Examen.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.Domain.Entite
{
    public class VerificationCarte
    {
        public int Id { get; set; }
        public int UserMatricule { get; set; }
        public string? ImageBase64 { get; set; } //photo pr la carte a etat final
        public DateTime DateImage { get; set; } = DateTime.Now;
        public User? User { get; set; }

        public string? RefProduit { get; set; }
    }
}
