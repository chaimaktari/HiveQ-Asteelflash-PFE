using System;

namespace Asteel.ApplicationCore.Interfaces
{
    public interface IEtapesCmsService
    {
        Task<(bool success, bool complet)> EstCompletPourPreserieAsync(string refProduit);

        List<string> EtapesManquantes { get; }
          }
}
