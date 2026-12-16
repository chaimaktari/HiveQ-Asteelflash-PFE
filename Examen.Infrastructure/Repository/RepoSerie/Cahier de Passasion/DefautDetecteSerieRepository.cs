using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Interfaces.ISerie.ICahier_de_Passasion;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Examen.Infrastructure.Repository.RepoSerie.Cahier_de_Passasion
{
    public class DefautDetecteSerieRepository : IDefautDetecteSerieRepository
    {
        private readonly AsteelFlash _context;

        public DefautDetecteSerieRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task<List<DefautDetecteSerie>> GetAllDefautsAsync()
        {
            return await _context.DefautsDetectesSerie.ToListAsync();
        }

        // a supp
        public async Task AddRangeAsync(List<DefautDetecteSerie> defauts)
        {
            await _context.DefautsDetectesSerie.AddRangeAsync(defauts);
            await _context.SaveChangesAsync();
        }
        public async Task AddAsync(DefautDetecteSerie defaut)
        {
            await _context.DefautsDetectesSerie.AddAsync(defaut);
            await _context.SaveChangesAsync();
        }

        public async Task<List<DefautDetecteSerie>> GetByReferanceCartesAsync(string referanceCartes)
        {
            return await _context.DefautsDetectesSerie
                .Where(d => d.ReferanceCartes == referanceCartes)
                .ToListAsync();
        }

        //crud
        public async Task<DefautDetecteSerie?> GetByIdAsync(int id)
        {
            return await _context.DefautsDetectesSerie
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        // ✅ Update
        public async Task UpdateAsync(DefautDetecteSerie defaut)
        {
            _context.DefautsDetectesSerie.Update(defaut);
            await _context.SaveChangesAsync();
        }

        // ✅ Delete
        public async Task DeleteAsync(DefautDetecteSerie defaut)
        {
            _context.DefautsDetectesSerie.Remove(defaut);
            await _context.SaveChangesAsync();
        }

        //pr la ref avec l'actions 
        public async Task<List<DefautDetecteSerie>> GetDefautsParReferenceCarteAsync(string referenceCarte)
        {
            return await _context.DefautsDetectesSerie
    .Where(d => d.ReferanceCartes == referenceCarte)
    .ToListAsync();
        }



            //pr top 5 par mois 

            public async Task<List<TopDefautsParMoisDto>> GetTop5DefautsEtReferencesParMoisAsync()
        {
            var donnees = await _context.DefautsDetectesSerie
                .Include(d => d.SuiviParReference)
                .Where(d => d.SuiviParReference != null)
                .ToListAsync();

            var groupement = donnees
                .GroupBy(d => new
                {
                    Annee = d.SuiviParReference!.DateImport.Year,
                    Mois = d.SuiviParReference.DateImport.Month
                })
                .Select(g => new TopDefautsParMoisDto
                {
                    Annee = g.Key.Annee,
                    Mois = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(g.Key.Mois),

                    Top5Typologies = g
                        .GroupBy(d => d.Typologie)
                        .Select(x => new DetailDefautDto
                        {
                            Nom = x.Key ?? "Inconnu",
                            NombreOccurrences = x.Count(),
                            SommeQuantite = x.Sum(d => d.Quantite)
                        })
                        .OrderByDescending(x => x.SommeQuantite)
                        .Take(5)
                        .ToList(),

                    Top5References = g
                        .GroupBy(d => d.ReferanceCartes)
                        .Select(x => new DetailDefautDto
                        {
                            Nom = x.Key ?? "Inconnue",
                            NombreOccurrences = x.Count(),
                            SommeQuantite = x.Sum(d => d.Quantite)
                        })
                        .OrderByDescending(x => x.SommeQuantite)
                        .Take(5)
                        .ToList()
                })
                .OrderBy(x => x.Annee)
                .ThenBy(x => DateTime.ParseExact(x.Mois, "MMMM", CultureInfo.CurrentCulture).Month)
                .ToList();

            return groupement;
        }
    }

}
