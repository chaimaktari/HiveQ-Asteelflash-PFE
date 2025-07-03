using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.Interfaces.IProto
{
    public interface IEtapeSuivanteService
    {
        Task<string> GetEtapeManquante(string refProduit);
    }

}
