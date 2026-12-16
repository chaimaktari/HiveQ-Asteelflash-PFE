using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.InterfacesService.ScoreCard
{
    public interface IRebutAnnuelService
    {
        Task<RebutAnnuel?> GetByMoisAnneeAsync(int mois, int annee);

        Task<List<RebutAnnuel>> RecupererToutAsync();
        Task AjouterOuMettreAJourAsync(RebutAnnuel rebut);
        Task SupprimerAsync(int id);
        Task SupprimerParAnneeAsync(int annee);
        //ca 
        Task AjouterRebutAsync(decimal valeurRebut, decimal valeurCa);
    }



}
