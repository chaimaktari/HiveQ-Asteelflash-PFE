
using HiveQ.Core.Domain.Entite;

namespace HiveQ.Core.Record.Proto
{
    public record AffectationDto
    {//pr affectatio de user a proto si il va accpt ou ref 
        public string? RefProduit { get; set; }
        public int Matricule { get; set; }


    }

}
