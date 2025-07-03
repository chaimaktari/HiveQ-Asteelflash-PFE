
namespace Asteel.ApplicationCore.Record.Proto
{
    public record AddKpiDto
    {
        public DateTime DateMesure { get; set; }
        public int CartesProduites { get; set; }
        public int CartesControlees { get; set; }
        public int CartesEnDefaut { get; set; }
        public int PpmComposant { get; set; }
        public int Ppm { get; set; }
        public double Fpy { get; set; }
        public double Yield { get; set; }
        public string FichierPath { get; set; } 
    }
}
