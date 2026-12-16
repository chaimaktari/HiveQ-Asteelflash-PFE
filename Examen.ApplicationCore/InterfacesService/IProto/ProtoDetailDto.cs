namespace Asteel.ApplicationCore.Interfaces.IProto
{
    public record ProtoDetailDto(
     string RefProduit,
     string Client,
     DateTime Date,
     string LigneProduction,
     string LigneProductionCms,
     string PCB,
     bool ValidationPlan,
     bool reunion,
     string? commentaire,
     string? FilePathPlm,
     string? FilePathPrg

 );

}