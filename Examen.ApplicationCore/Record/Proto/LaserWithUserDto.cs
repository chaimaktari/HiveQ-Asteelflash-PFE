namespace Asteel.ApplicationCore.Record.Proto
{
    //pr get list de laser by refProto et user
    public record LaserWithUserDto(
     string Contenue,
     DateTime Horaire,
     int UserMatricule,
     string NomPrenom,
     string? ImageBase64
 );
}
