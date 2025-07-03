using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion
{
    public class SuiviHoraireDto
{
    public string Heure { get; set; } = ""; // ex: "06h00 - 07h00"
    public List<string> References { get; set; } = new();
    public int CartesKO { get; set; }
    public int ProduitTotal { get; set; }
    public double PPM { get; set; }
    public double FPY { get; set; }
}

}
