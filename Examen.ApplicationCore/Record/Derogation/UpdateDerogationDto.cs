
namespace Asteel.ApplicationCore.Record.Derogation
{
    public record UpdateDerogationDto
    {
        public int DerogationReference { get; set; }
        public string DerogationSujet { get; set; } = string.Empty;
        public string? DerogationFichierPath { get; set; }
        public string Etape { get; set; } = string.Empty;
    }
}
