using Examen.ApplicationCore.Domain.Entite;
namespace Asteel.ApplicationCore.Domain.Entite
{
    public class KPI
    {
        public int Id { get; set; }
        public string? RefProduit { get; set; }
        public DateTime DateMesure { get; set; } = DateTime.Now;
        public int CartesProduites { get; set; }          
        public int CartesControlees { get; set; }        
        public int CartesEnDefaut { get; set; }         
        public int PpmComposant { get; set; }            
        public int Ppm { get; set; }                        
        public double Fpy { get; set; }             
        public double Yield { get; set; }           
        public int UserMatricule { get; set; }
        public User? User { get; set; }
    }
}
