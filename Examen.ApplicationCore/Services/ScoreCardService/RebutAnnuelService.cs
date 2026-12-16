using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.InterfacesService.ScoreCard;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;

namespace Asteel.ApplicationCore.Services.ScoreCardService
{
    public class RebutAnnuelService : IRebutAnnuelService
    {
        private readonly IRebutAnnuelRepository _repository;

        public RebutAnnuelService(IRebutAnnuelRepository repository)
        {
            _repository = repository;
        }
        public async Task<RebutAnnuel?> GetByMoisAnneeAsync(int mois, int annee)
        {
            return await _repository.GetByMoisAnneeAsync(mois, annee);
        }

        public async Task<List<RebutAnnuel>> RecupererToutAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task AjouterOuMettreAJourAsync(RebutAnnuel rebut)
        {
            await _repository.AjouterOuMettreAJourAsync(rebut);
        }

        public async Task SupprimerAsync(int id)
        {
            await _repository.SupprimerAsync(id);
        }

        public async Task SupprimerParAnneeAsync(int annee)
        {
            await _repository.SupprimerParAnneeAsync(annee);
        }

        public async Task AjouterRebutAsync(decimal valeurRebut, decimal valeurCa)
        {
            if (valeurCa <= 0)
                throw new ArgumentException("❌ La valeur du chiffre d'affaires doit être > 0.");

            var maintenant = DateTime.Now;

            var annee = maintenant.Year;
            var mois = maintenant.Month;

            var calendar = System.Globalization.CultureInfo.CurrentCulture.Calendar;
            var semaine = calendar.GetWeekOfYear(
                maintenant,
                System.Globalization.CalendarWeekRule.FirstFourDayWeek,
                DayOfWeek.Monday
            );

            var taux = Math.Round((valeurRebut / valeurCa) * 100, 2);

            var rebut = new RebutAnnuel
            {
                Annee = annee,
                Mois = mois,
                Semaine = semaine,
                ValeurRebutEuros = valeurRebut,
                ValeurCaEuros = valeurCa,
                TauxRebutPourcent = taux
            };

            await _repository.AjouterOuMettreAJourAsync(rebut);
        }


    }

}
