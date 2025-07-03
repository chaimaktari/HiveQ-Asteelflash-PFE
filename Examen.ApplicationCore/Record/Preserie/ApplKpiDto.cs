using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.Record.Preserie
{
    public class ApplKpiDto
    {
        public string RefProduit { get; set; } = string.Empty;
        public DateTime DateMesure { get; set; } = DateTime.UtcNow;
        public string Machine { get; set; } = "AOI";

        public int PcbCount { get; set; }
        public int NgPcb { get; set; }
        public double Fpy { get; set; }
        public int Ppm { get; set; }
        public int UserMatricule { get; set; }
    }
}

