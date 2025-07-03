
using Asteel.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.Record.Proto.Response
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
