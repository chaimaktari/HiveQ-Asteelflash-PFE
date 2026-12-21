
namespace HiveQ.Core.Record.Proto.Response
{
    public record MachineDePoseResponse(
      DateTime Horaire,
      bool Tracabilite,
      int UserMatricule,
      string RefProduit,
      string NomComplet
  );

}
