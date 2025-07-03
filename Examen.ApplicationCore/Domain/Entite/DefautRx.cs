
using System.Text.Json.Serialization;

namespace Asteel.ApplicationCore.Domain.Entite
{
    public class RxDefaut
    {
        public int Id { get; set; }

        public string RepereTopo { get; set; } = string.Empty;

        public string Defaut { get; set; } = string.Empty;

        public int RxId { get; set; }

        [JsonIgnore]
        public Rx? Rx { get; set; }
    }

}
