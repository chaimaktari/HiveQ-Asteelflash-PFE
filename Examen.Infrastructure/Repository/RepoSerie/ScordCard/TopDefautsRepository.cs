using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Infrastructure.Repository.RepoSerie.ScordCard
{
    public class TopDefautsRepository : ITopDefautsRepository
    {
        private readonly AsteelFlash _context;

        public TopDefautsRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task<List<TopDefauts>> GetAllAsync()
        {
            return await _context.topDefauts
                .OrderByDescending(t => t.Annee)
                .ThenByDescending(t => t.Mois)
                .ToListAsync();
        }

        public async Task<TopDefauts?> GetByIdAsync(int id)
        {
            return await _context.topDefauts.FindAsync(id);
        }

        public async Task AjouterAsync(TopDefauts topDefaut)
        {
            _context.topDefauts.Add(topDefaut);
            await _context.SaveChangesAsync();
        }

        public async Task MettreAJourAsync(TopDefauts topDefaut)
        {
            _context.topDefauts.Update(topDefaut);
            await _context.SaveChangesAsync();
        }

        public async Task SupprimerAsync(int id)
        {
            var entity = await _context.topDefauts.FindAsync(id);
            if (entity != null)
            {
                _context.topDefauts.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
        //
        public async Task<TopDefauts?> GetByAnneeEtMoisAsync(int annee, string mois)
        {
            return await _context.topDefauts
                  .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Annee == annee && t.Mois == mois);
        }

    }

}
