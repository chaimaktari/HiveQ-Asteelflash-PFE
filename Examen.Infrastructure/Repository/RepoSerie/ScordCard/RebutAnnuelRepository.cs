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
    public class RebutAnnuelRepository : IRebutAnnuelRepository
    {
        private readonly AsteelFlash _context;

        public RebutAnnuelRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task<List<RebutAnnuel>> GetAllAsync()
        {
            return await _context.rebutAnnuels.ToListAsync();
        }

        public async Task<RebutAnnuel?> GetByMoisAnneeAsync(int mois, int annee)
        {
            return await _context.rebutAnnuels
                .FirstOrDefaultAsync(r => r.Mois == mois && r.Annee == annee);
        }

        public async Task AjouterOuMettreAJourAsync(RebutAnnuel rebut)
        {
            var existant = await _context.rebutAnnuels
                .FirstOrDefaultAsync(r =>
                    r.Annee == rebut.Annee &&
                    r.Mois == rebut.Mois &&
                    r.Semaine == rebut.Semaine);

            if (existant != null)
            {
                existant.ValeurRebutEuros = rebut.ValeurRebutEuros;
                existant.ValeurCaEuros = rebut.ValeurCaEuros;
                existant.TauxRebutPourcent = rebut.TauxRebutPourcent;

                _context.rebutAnnuels.Update(existant);
            }
            else
            {
                _context.rebutAnnuels.Add(rebut);
            }

            await _context.SaveChangesAsync();
        }
        public async Task<RebutAnnuel?> GetByAnneeMoisSemaineAsync(int annee, int mois, int semaine)
        {
            return await _context.rebutAnnuels
                .FirstOrDefaultAsync(r => r.Annee == annee && r.Mois == mois && r.Semaine == semaine);
        }

        public async Task SupprimerAsync(int id)
        {
            var entity = await _context.rebutAnnuels.FindAsync(id);
            if (entity != null)
            {
                _context.rebutAnnuels.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task SupprimerParAnneeAsync(int annee)
        {
            var lignes = await _context.rebutAnnuels
                .Where(r => r.Annee == annee)
                .ToListAsync();

            if (lignes.Any())
            {
                _context.rebutAnnuels.RemoveRange(lignes);
                await _context.SaveChangesAsync();
            }
        }
    }
}

