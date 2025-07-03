
namespace Asteel.ApplicationCore.Record.Proto
{//affecter  listes des defauts ajouter par ing  a un proto pr aoi
    public record AffecterDefautDto
    {
        public List<DefautModeleDto> Defauts { get; set; } = new();
        public string Etape { get; set; } = "AOI";
        public bool? EstDetecte { get; set; } = null;
        public string NomComplet { get; set; } = string.Empty;
    }
}
