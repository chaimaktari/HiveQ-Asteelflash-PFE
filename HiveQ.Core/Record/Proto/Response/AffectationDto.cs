using HiveQ.Core.Domain.Entite;


namespace HiveQ.Core.Record.Proto.Response
{
    public record AffectationDto
    {
        public string? RefProduit { get; set; }   
        public int Matricule { get; set; }
        public StatutAffectation? StatutAffectation { get; set; }
    }

}
