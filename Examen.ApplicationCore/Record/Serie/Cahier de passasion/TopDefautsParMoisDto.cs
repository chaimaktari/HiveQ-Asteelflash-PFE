using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion
{
    public class TopDefautsParMoisDto
    {
        public int Annee { get; set; }
        public string Mois { get; set; }

        public List<DetailDefautDto> Top5Typologies { get; set; } = new();
        public List<DetailDefautDto> Top5References { get; set; } = new();
    }
}
