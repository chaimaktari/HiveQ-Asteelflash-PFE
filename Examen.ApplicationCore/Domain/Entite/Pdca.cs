namespace Asteel.ApplicationCore.Domain.Entite
{
    public class Pdca
    {
        public int Id { get; set; }                        // Identifiant unique
        public DateTime DatePdca { get; set; } = DateTime.Now;
        public string RefProduit { get; set; } = string.Empty; // Le prototype concerné
        public int UserMatricule { get; set; }              // Qui a déclaré
        public string Probleme { get; set; } = string.Empty; //  Description du problème
        public string Cause { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;   //  Action corrective prévue
        public DateTime DateDeclaration { get; set; } = DateTime.Now; //  Date de déclaration
        public DateTime Delais { get; set; }                //  Délai prévu pour résolution
        public bool EstResolue { get; set; } = false;       //  Résolu ou non
        public string ResponsablesNoms { get; set; } = string.Empty; //  Responsables
        public string Etape { get; set; } = string.Empty;   //  Etape du process (Laser, VPP...)
     

    }
}