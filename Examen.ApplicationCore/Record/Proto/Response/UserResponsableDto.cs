using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.Record.Proto.Response
{
    public record UserResponsableDto
    {
        public int Matricule { get; set; }
        public string? nom { get; set; }
        public string? prenom { get; set; }
    }

}
