
namespace Asteel.ApplicationCore.Record.Proto
{
    public record AffectationRequestDto
    {
        public List<int> Utilisateurs { get; set; } = new();
        public string? NomExterne { get; set; } 
    }

}
