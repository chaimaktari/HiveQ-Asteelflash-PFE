
using System.Text.Json.Serialization;

namespace Asteel.ApplicationCore.Domain.Entite
{
    public class DefautAoi
    {
        public int Id { get; set; }
        public string? Repere_Topo { get; set; }
        public bool EstDetecte { get; set; }
        public string? Defaut { get; set; }
        public string? Position { get; set; }

        public int AoiId { get; set; }
        [JsonIgnore]
        public Aoi? Aoi { get; set; }

    }

}
