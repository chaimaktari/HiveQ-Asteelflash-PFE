
using HiveQ.Core.Domain.Entite;

namespace HiveQ.Core.Record.Proto
{//pr ajt du rx
    public record class AddRxDto
    { 
       public bool Etat { get; set; }
        public List<RxDefaut>? Defauts { get; set; } = new();
    }
}

