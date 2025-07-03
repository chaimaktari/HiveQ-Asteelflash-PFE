
namespace Asteel.ApplicationCore.Record.Proto
{
    public record AddProtoDto(

    string RefProduit, // Clé primaire
    DateTime Date,
    string LigneProduction,
    string LigneProductionCms,
    string Client,
    string PCB,
    string? ContenueLaser
  );

}
