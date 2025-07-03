using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
