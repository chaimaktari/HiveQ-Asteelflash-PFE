using Asteel.ApplicationCore.Domain.Entite;
namespace Asteel.ApplicationCore.Record.Proto
{
    //pr ajout fu  fai   
    public record AddFaiDto
    {
        public bool EtatCarte { get; set; }
        public List<DefautFai>? Defauts { get; set; }
    }


}
