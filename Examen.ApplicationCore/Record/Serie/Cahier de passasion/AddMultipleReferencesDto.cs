
namespace Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion
{
    public record AddMultipleReferencesDto
    {
        public string ReferanceCartes { get; set; } = string.Empty;
        public List<ReferenceDto> References { get; set; } = new();
    }

}
