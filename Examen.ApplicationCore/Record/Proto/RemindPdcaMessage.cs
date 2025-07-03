using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.Record.Proto
{
    public class RemindPdcaMessage
    {
        public List<string> To { get; set; } = new();
        public string RefProduit { get; set; } = string.Empty;
        public string Probleme { get; set; } = string.Empty;
        public DateTime Delais { get; set; }
        public string NomResponsable { get; set; } = string.Empty;
    }
}
