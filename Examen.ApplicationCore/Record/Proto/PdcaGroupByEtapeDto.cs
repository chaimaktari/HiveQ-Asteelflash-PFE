using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.Record.Proto
{
    public record PdcaGroupByEtapeDto(
        string Etape,
        List<PdcaDto> Pdcas
   
    );
}
