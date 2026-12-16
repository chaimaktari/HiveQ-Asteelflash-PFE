using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Examen.Infrastructure.Repository.RepoSerie.ScordCard
{
    public class CalculePpmGlobalRepository  : ICalculePpmGlobalRepository
    {
        private readonly AsteelFlash _context;
        private readonly ILogger<CalculePpmGlobalRepository> _logger;
        public CalculePpmGlobalRepository(AsteelFlash context, ILogger<CalculePpmGlobalRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<List<CalculePpmGlobal>> GetByFrequenceAsync(string frequence)
        {
            return await _context.CalculePpmGlobals
                .Where(p => p.Frequence == frequence)
                .ToListAsync();
        }

        public async Task<List<CalculePpmGlobal>> GetAllAsync()
        {
            return await _context.CalculePpmGlobals.ToListAsync();
        }

        public async Task<List<CalculePpmGlobal>> GetAllByDateAsync(DateTime dateDebut, DateTime dateFin, string frequence)
        {
            return await _context.CalculePpmGlobals
                .Where(p =>
                    p.DateDebut >= dateDebut &&
                    p.DateDebut < dateFin &&
                    p.Frequence != null &&
                    p.Frequence.ToLower() == frequence.ToLower())
                .OrderBy(p => p.DateDebut)
                .ToListAsync();
        }
        public async Task<CalculePpmGlobal?> GetAsync(DateTime dateDebut, DateTime dateFin, string frequence)
        {
            return await _context.CalculePpmGlobals
                .Where(p => p.Frequence != null && p.Frequence.ToLower() == frequence.ToLower())
                .Where(p => p.DateDebut == dateDebut && p.DateFin == dateFin)
                .FirstOrDefaultAsync();
        }


        public async Task<CalculePpmGlobal?> GetAsync(DateTime dateDebut, string frequence)
        {
            var dateMax = dateDebut.AddMinutes(1);
            return await _context.CalculePpmGlobals
                .Where(p => p.Frequence != null && p.Frequence.ToLower() == frequence.ToLower())
                .Where(p => p.DateDebut >= dateDebut && p.DateDebut < dateMax)
                .FirstOrDefaultAsync();
        }


        public async Task AjouterAsync(CalculePpmGlobal ppmGlobal)
        {
            _logger.LogWarning("➕ AjouterAsync → Ajout PPM global pour date: {Date}", ppmGlobal.DateDebut);
            _context.CalculePpmGlobals.Add(ppmGlobal);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(CalculePpmGlobal ppmGlobal)
        {
            _logger.LogWarning("✏️ UpdateAsync → Mise à jour PPM global Id={Id} pour date: {Date}", ppmGlobal.Id, ppmGlobal.DateDebut);
            _context.CalculePpmGlobals.Update(ppmGlobal);
            await _context.SaveChangesAsync();
        }
        public async Task SupprimerAsync(int id)
        {
            var entity = await _context.CalculePpmGlobals.FindAsync(id);
            if (entity != null)
            {
                _context.CalculePpmGlobals.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        //pr dashbord
        public async Task<CalculePpmGlobal?> GetDernierJournalierAsync()
        {
            return await _context.CalculePpmGlobals
                .Where(p => p.Frequence != null && p.Frequence.Trim().ToLower() == "journalier")
                .OrderByDescending(p => p.DateDebut)
                .FirstOrDefaultAsync();
        }



    }
}
