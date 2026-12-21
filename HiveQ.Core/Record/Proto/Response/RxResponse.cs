
using HiveQ.Core.Domain.Entite;

namespace HiveQ.Core.Record.Proto.Response
{
    public record RxResponse(
     DateTime DateRx,
     string Etat,

     string RefProduit,
     int UserMatricule,
     string NomComplet,
         List<DefautRxResponse> Defauts
 );

}
