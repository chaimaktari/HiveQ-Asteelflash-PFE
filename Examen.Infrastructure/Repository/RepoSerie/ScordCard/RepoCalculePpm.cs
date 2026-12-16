using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Microsoft.EntityFrameworkCore;


namespace Examen.Infrastructure.Repository.RepoSerie.ScordCard
{
    public class RepoCalculePpm : IRepoCalculePpm
    { 
  private readonly AsteelFlash _context;

        public RepoCalculePpm(AsteelFlash context)
        {
            _context = context;
        }
        public async Task<List<CalculePpm>> GetAllAsync()
        {
            return await _context.calculePpms.ToListAsync();
        }
        public async Task<CalculePpm?> GetByIdAsync(int id)
        {
            return await _context.calculePpms.FindAsync(id);
        }

        public async Task DeleteManyAsync(List<int> ids)
        {
            var ppms = await _context.calculePpms
                .Where(p => ids.Contains(p.Id))
                .ToListAsync();

            if (ppms.Any())
            {
                _context.calculePpms.RemoveRange(ppms);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<CalculePpm?> SupprimerEtRetournerAsync(int id)
        {
            var ppm = await _context.calculePpms.FindAsync(id);
            if (ppm == null)
                return null;

            _context.calculePpms.Remove(ppm);
            await _context.SaveChangesAsync(); // 🔁 attendre avant de recalculer

            return ppm;
        }



        public async Task AjouterAsync(CalculePpm ppm)
    {
            _context.calculePpms.Add(ppm);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExisteAsync(string ligne, DateTime dateDebut, string frequence)
    {
        return await _context.calculePpms.AnyAsync(p =>
            p.Ligne == ligne &&
            p.DateDebut == dateDebut &&
            p.Frequence == frequence
        );
    }


        public async Task<IEnumerable<CalculePpm>> GetByFrequenceAsync(string frequence)
        {
            return await _context.Set<CalculePpm>()
     .Where(p => p.Frequence == frequence)
     .OrderBy(p => p.DateDebut)
     .ThenBy(p => p.Ligne)
     .ToListAsync();

        }
        //hethi
        public async Task<CalculePpm?> GetTotalLigneAsync(string frequence)
        {
            return await _context.Set<CalculePpm>()
                .Where(p => p.Frequence == frequence && p.Ligne == "Total")
                .FirstOrDefaultAsync();
        }
        
           public async Task<CalculePpm?> GetAsync(string ligne, DateTime dateDebut, DateTime dateFin, string frequence)
           {
               return await _context.calculePpms
                   .FirstOrDefaultAsync(p =>
                       p.Ligne == ligne &&
                       p.DateDebut == dateDebut &&
                       p.DateFin == dateFin &&
                       p.Frequence == frequence);
           }




           public async Task<List<CalculePpm>> GetAllByDateAsync(DateTime dateDebut, DateTime dateFin, string frequence)
           {
               return await _context.calculePpms
                   .Where(p => p.DateDebut == dateDebut &&
                               p.DateFin == dateFin &&
                               p.Frequence == frequence)
                   .ToListAsync();
           }
     /*   public async Task<List<CalculePpm>> GetAllByFrequenceAndDateRangeAsync(string frequence, DateTime dateDebut, DateTime dateFin)
        {
            return await _context.calculePpms
                .Where(p => p.Frequence == frequence &&
                            p.DateDebut >= dateDebut &&
                            p.DateDebut < dateFin) // ✅ Correct
                .ToListAsync();
        } */



        //pr methode ppm  global 
        public async Task<List<CalculePpm>> GetByRefProduitAsync(int suiviParRefId)
        {
            return await _context.calculePpms
                .Where(p => p.SuiviParReferenceId == suiviParRefId)
                .ToListAsync();
        }


        public async Task UpdateAsync(CalculePpm ppm)
        {
            _context.calculePpms.Update(ppm);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> ExistePpmJournalierAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.calculePpms
                .AnyAsync(p =>
                    p.Frequence == "Journalier" &&
                    p.DateDebut >= dateDebut &&
                    p.DateDebut < dateFin
                );
        }

        public async Task<List<CalculePpm>> GetAllByDateAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.calculePpms
                .Where(p =>
                    p.Frequence == "Journalier" &&
                    p.DateDebut >= dateDebut &&
                    p.DateDebut < dateFin
                )
                .ToListAsync();
        }

       // public async Task<CalculePpm?> GetAasync(string ligne, DateTime dateDebut, string frequence)
      public async Task<CalculePpm?> GetAasync(string ligne, DateTime dateDebut, string frequence)
        {
            return await _context.calculePpms
                .FirstOrDefaultAsync(p =>
                    p.Ligne == ligne &&
                    p.Frequence.ToLower() == frequence.ToLower() &&
                    p.DateDebut == dateDebut);
        }


        public async Task AddRangeAsync(List<CalculePpm> ppms)
        {
            if (ppms == null || !ppms.Any())
                return;

            await _context.calculePpms.AddRangeAsync(ppms);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRangeAsync(List<CalculePpm> ppms)
        {
            if (ppms == null || !ppms.Any())
                return;

            _context.calculePpms.UpdateRange(ppms);
            await _context.SaveChangesAsync();
        }


        public async Task<List<CalculePpm>> GetAllByFrequenceAndDateRangeAsync(string frequence, DateTime dateDebut, DateTime dateFin)
        {
            return await _context.calculePpms
                .Where(p => p.Frequence == frequence && p.DateDebut >= dateDebut && p.DateFin <= dateFin)
                .ToListAsync();
        }
        public async Task SupprimerParPeriodeEtFrequenceAsync(DateTime debut, DateTime fin, string frequence)
        {
            var anciens = await _context.calculePpms
                .Where(p => p.Frequence == frequence &&
            p.DateDebut.Date == debut.Date &&
            p.DateDebut.Hour == 6 &&
            p.DateFin == fin)

                .ToListAsync();

            if (anciens.Any())
            {
                _context.calculePpms.RemoveRange(anciens);
                await _context.SaveChangesAsync();
            }
        }


    }
}
