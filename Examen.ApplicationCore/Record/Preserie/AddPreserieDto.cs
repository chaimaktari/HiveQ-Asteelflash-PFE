
namespace Asteel.ApplicationCore.Record.Presserie
{
    public record AddPreserieDto(
      string RefProduit,
      string Client,
      string PCB,
      string LigneProduction,
      string? LigneProductionCms,
      string? ContenueLaser,
       DateTime Date = default
  );

}
