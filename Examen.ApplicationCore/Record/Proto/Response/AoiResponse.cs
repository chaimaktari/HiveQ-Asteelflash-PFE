
namespace Asteel.ApplicationCore.Record.Proto.Response
{
    public record AoiResponse
    {
       // public int Id { get; set; }  //a suppr
        public string? Carte_model { get; set; }
        public bool Tracabilite { get; set; }
        public bool Prog_valide { get; set; }
        public string? RefProduit { get; set; }
        public int UserMatricule { get; set; }
        public string? NomComplet { get; set; }
        public List<DefautAoiDto> Defauts { get; set; } = new();
    }
}