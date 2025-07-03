using System.Text.Json.Serialization;
namespace Asteel.ApplicationCore.Domain.Entite
{
    public class DefautFai
    {
        public int Id { get; set; }
        public string? RepereTopo { get; set; } = string.Empty;
        public string? Defaut { get; set; } = string.Empty;
        public int FaiId { get; set; }
        [JsonIgnore]
        public Fai? Fai { get; set; }
    }
}