using HiveQ.Core.Domain.Entite.ScoreCard;
using HiveQ.Core.Interfaces_Service.Serie.Cahier_de_Passasion;
using HiveQ.Core.InterfacesService.ScoreCard;
using HiveQ.Core.IRepository.IScoreCardRepo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveQ.Core.Services.ScoreCardService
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

