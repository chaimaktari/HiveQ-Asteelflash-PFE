using Asteel.ApplicationCore.InterfacesService;
using Asteel.ApplicationCore.InterfacesService.ScoreCard;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Microsoft.EntityFrameworkCore;
using System;

namespace Asteel.ApplicationCore.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IFpyMensuelRepository _fpyMensuelRepo;
        private readonly IRebutAnnuelService _rebutAnnuelService;
        private readonly IDefautDetecteSerieRepository _defautSerieRepo;
        private readonly IRebutAnnuelRepository _rebutRepo;
        private readonly ICalculePpmGlobalRepository _ppmGlobalRepo;

        public DashboardService(
            IFpyMensuelRepository fpyMensuelRepo,
            IRebutAnnuelService rebutAnnuelService,
            IDefautDetecteSerieRepository defautSerieRepo,
            IRebutAnnuelRepository rebutRepo,
            ICalculePpmGlobalRepository ppmGlobalRepo)
        {
            _fpyMensuelRepo = fpyMensuelRepo;
            _rebutAnnuelService = rebutAnnuelService;
            _defautSerieRepo = defautSerieRepo;
            _rebutRepo = rebutRepo;
            _ppmGlobalRepo = ppmGlobalRepo;
        }
        public async Task<double> CalculerFpyMensuelGlobalAsync()
        {
            var mois = DateTime.Now.Month;
            var annee = DateTime.Now.Year;

            var tous = await _fpyMensuelRepo.GetAllAsync();
            var fpyDuMois = tous
                .Where(f => f.Mois == mois && f.Annee == annee)
                .ToList();

            if (!fpyDuMois.Any()) return 0;
            return (double)fpyDuMois.Average(f => f.Fpy);
        }
        public async Task<decimal> GetRebutMensuelAsync()
        {
            var mois = DateTime.Now.Month;
            var annee = DateTime.Now.Year;

            var tousRebuts = await _rebutRepo.GetAllAsync();

            var rebutsDuMois = tousRebuts
                .Where(r => r.Mois == mois && r.Annee == annee)
                .ToList();

            if (!rebutsDuMois.Any())
                return 0;

            decimal totalRebut = rebutsDuMois.Sum(r => r.ValeurRebutEuros);
            decimal totalCA = rebutsDuMois.Sum(r => r.ValeurCaEuros);

            if (totalCA == 0) return 0;

            return Math.Round((totalRebut / totalCA) * 100, 2);
        }
        public async Task<int> CountDefautsDuMoisAsync()
        {
            var maintenant = DateTime.Now;

            var defauts = await _defautSerieRepo.GetAllDefautsAsync();

            return defauts
                .Where(d =>
                    d.HeureDetection.Month == maintenant.Month &&
                    d.HeureDetection.Year == maintenant.Year)
                .Sum(d => d.Quantite); 
        }
        //pr dashbord
        public async Task<decimal> GetPpmGlobalJournalierAsync()
        {
            var ppmGlobal = await _ppmGlobalRepo.GetDernierJournalierAsync();
            return ppmGlobal?.PpmGlobale ?? 0;
        }



    }
}
