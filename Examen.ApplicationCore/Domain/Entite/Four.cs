using Examen.ApplicationCore.Domain.Entite;


namespace Asteel.ApplicationCore.Domain.Entite
{
    public class Four
    {
        public int Id { get; set; }
        public DateTime DateFour { get; set; } = DateTime.Now;
        public float Vitesse { get; set; }
        public string? Nom_de_profil { get; set; }
        public float Zone1 { get; set; }
        public float Zone2 { get; set; }
        public float Zone3 { get; set; }
        public float Zone4 { get; set; }
        public float Zone5 { get; set; }
        public float Zone6 { get; set; }
        public float Zone7 { get; set; }
        public float Zone8 { get; set; }
        public float Zone9 { get; set; }
        public float Zone10 { get; set; }
        public int UserMatricule { get; set; } //cle pr user
        public User? User { get; set; }
        public string? RefProduit { get; set; } //cle vers proto 
    }
}
