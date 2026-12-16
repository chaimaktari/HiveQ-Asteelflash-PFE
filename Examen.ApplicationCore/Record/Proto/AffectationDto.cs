
using Asteel.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.Record.Proto
{
    public record AffectationDto
    {//pr affectatio de user a proto si il va accpt ou ref 
        public string? RefProduit { get; set; }
        public int Matricule { get; set; }


    }

}
