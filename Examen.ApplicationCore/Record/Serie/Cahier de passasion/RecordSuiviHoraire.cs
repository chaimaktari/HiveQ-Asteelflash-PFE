using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;


namespace Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion
{
    public record RecordSuiviHoraire
    {
        public string Heure { get; set; } = string.Empty;
        public HashSet<string> References { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public string Ligne { get; set; }
        public int CartesKO { get; set; }
        [JsonPropertyName("goodPcb")]
        public int GoodPcb { get; set; }
        public int ProduitTotal { get; set; }
        public double PPM_Composant { get; set; }  
        public double PPM { get; set; } 
        public double FPY { get; set; }
        public DateTime DateImport { get; set; }


    }
}
