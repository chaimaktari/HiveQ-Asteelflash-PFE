namespace Asteel.ApplicationCore.Domain.Entite
{
    public class Pdca
    {
        public int Id { get; set; }              
        public DateTime DatePdca { get; set; } = DateTime.Now;
        public string RefProduit { get; set; } = string.Empty; 
        public int UserMatricule { get; set; }         
        public string Probleme { get; set; } = string.Empty; 
        public string Cause { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;   
        public DateTime DateDeclaration { get; set; } = DateTime.Now; 
        public DateTime Delais { get; set; }    
        public bool EstResolue { get; set; } = false;
        public string ResponsablesNoms { get; set; } = string.Empty; 
        public string Etape { get; set; } = string.Empty; 
     

    }
}