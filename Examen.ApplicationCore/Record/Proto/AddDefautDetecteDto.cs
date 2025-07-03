
namespace Asteel.ApplicationCore.Record.Proto
{
    public record AddDefautDetecteDto
    {
        public string? RepereTopo { get; set; }
        public string? Description { get; set; }
        public int Quantite { get; set; }
        public string? Typologie { get; set; }
        public string? Action { get; set; }
        public string? Commentaire { get; set; }
    }

}
