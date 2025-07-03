using Examen.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.Domain.Entite
{
    public class Aoi
        {
            public int Id { get; set; }
            public DateTime DateAoi { get; set; } = DateTime.Now;
            public string? Carte_model { get; set; }
            public bool Tracabilite { get; set; }
        public bool Prog_valide { get; set; }
       

        public int UserMatricule { get; set; }
            public User? User { get; set; }

            public string? RefProduit { get; set; }
       
        public Proto? Proto { get; set; } //


        // Liste de défauts uniquement si EtatCarte == false
        public List<DefautAoi>? Defauts { get; set; } // peut rester vide ou null
        }

    }
