using Examen.ApplicationCore.Domain.Entite;


namespace Asteel.ApplicationCore.Domain.Entite
{
    public class DefautDetectes  //fichierEi
    {
        public int Id { get; set; }
        public DateTime DeclareDefaut { get; set; } = DateTime.Now;
        public string? RepereTopo { get; set; }
        public string? Description { get; set; }
        public int Quantite { get; set; }
        public string? Typologie { get; set; }
        public string? Action { get; set; }
        public string? Commentaire { get; set; }

        public int UserMatricule { get; set; }
        public User? User { get; set; }
        public string? RefProduit { get; set; }
        
    }

}
