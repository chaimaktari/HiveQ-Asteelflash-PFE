using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Asteel.ApplicationCore.InterfacesService.ScoreCard;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.Services.ScoreCardService
{
    public class ServiceCalculePpm : IServiceCalculePpm

    {
        private readonly ISuiviHoraireService _suiviService;
        private readonly IRepoCalculePpm _ppmRepo;

        public ServiceCalculePpm(ISuiviHoraireService suiviService, IRepoCalculePpm ppmRepo)
        {
            _suiviService = suiviService;
            _ppmRepo = ppmRepo;
        }

        public async Task<List<CalculePpm>> GetAllByDateAsync(DateTime dateDebut, DateTime dateFin, string frequence)
        {
            return await _ppmRepo.GetAllByDateAsync(dateDebut, dateFin, frequence);
        }



        public async Task DeleteCalculPpmsAsync(List<int> ids)
        {
            await _ppmRepo.DeleteManyAsync(ids);
        }


        public async Task<IEnumerable<CalculePpm>> GetPpmByFrequenceAsync(string frequence)
        {
            return await _ppmRepo.GetByFrequenceAsync(frequence);
        }
        public async Task<CalculePpm?> GetTotalLigneAsync(string frequence)
        {
            return await _ppmRepo.GetTotalLigneAsync(frequence);
        }


    }
}

