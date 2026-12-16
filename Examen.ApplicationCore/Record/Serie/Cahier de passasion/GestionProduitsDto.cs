
namespace Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion
{
    public record GestionProduitsDto
    {
        public string ReferanceCartes { get; set; }
        public List<ReferenceDto> References { get; set; } = new();
    }

}
