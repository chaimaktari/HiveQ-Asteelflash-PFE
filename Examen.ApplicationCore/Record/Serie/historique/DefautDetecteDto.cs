

namespace Asteel.ApplicationCore.Record.Serie.historique
{//pr historique des defaut 
    public record DefautDetecteDto
    {
        public int Id { get; set; }
        public string? ReferanceCartes { get; set; }
        public string? RefComposant { get; set; }
        public string? Typologie { get; set; }
        public int Quantite { get; set; }
        public DateTime HeureDetection { get; set; }
        public string? PartNumber { get; set; }
        public int NumIntervention { get; set; }
        public string? ActionPilote { get; set; }
        public string? Commentaire { get; set; }
        public string? ImageBase64 { get; set; }

    }
}
