using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.Interfaces
{
    public interface IEtapesCmsService
    {
        Task<(bool success, bool complet)> EstCompletPourPreserieAsync(string refProduit);

        List<string> EtapesManquantes { get; }
          }
}
