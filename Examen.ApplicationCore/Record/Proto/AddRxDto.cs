
using Asteel.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.Record.Proto
{//pr ajt du rx
    public record class AddRxDto
    { 
       public bool Etat { get; set; }
        public List<RxDefaut>? Defauts { get; set; } = new();
    }
}

