
namespace Asteel.ApplicationCore.Record.Derogation
{
    public record UpdateDerogationDto
    {
        public int DerogationReference { get; set; } // utilisé comme identifiant logique unique
        public string DerogationSujet { get; set; } = string.Empty;
        public string? DerogationFichierPath { get; set; } // peut être null si on ne change pas le fichier
        public string Etape { get; set; } = string.Empty;
    }
}
