using HiveQ.Core.Domain.Entite;
namespace HiveQ.Core.Record.Proto
{
    //pr ajout fu  fai   
    public record AddFaiDto
    {
        public bool EtatCarte { get; set; }
        public List<DefautFai>? Defauts { get; set; }
    }


}
