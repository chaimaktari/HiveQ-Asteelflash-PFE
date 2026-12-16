using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.Entities;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository.RepoSerie.ScordCard
{
    public class BilanAuditFlashRepository : IBilanAuditFlashRepository
    {
        private readonly AsteelFlash _context;

        public BilanAuditFlashRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task AjouterAsync(BilanAuditFlash bilan)
        {
            await _context.bilanAuditFlashs.AddAsync(bilan);
            await _context.SaveChangesAsync();
        }

        public async Task<BilanAuditFlash?> GetByIdAsync(int id)
        {
            return await _context.bilanAuditFlashs.FindAsync(id);
        }

        public async Task<List<BilanAuditFlash>> GetAllAsync()
        {
            return await _context.bilanAuditFlashs
                .OrderByDescending(b => b.DateCalcul)
                .ToListAsync();
        }

        // a suppr
        public async Task<List<BilanAuditFlash>> GetParLigneEtTypeAsync(string ligne, string type)
        {
            return await _context.bilanAuditFlashs
                .Where(b => b.Ligne == ligne && b.Type == type)
                .OrderByDescending(b => b.DateCalcul)
                .ToListAsync();
        }


        public async Task<List<BilanAuditFlash>> GetParDateEtTypeAsync(DateTime date, string type)
        {
            return await _context.bilanAuditFlashs
                .Where(b => b.DateCalcul.Date == date.Date && b.Type == type)
                .ToListAsync();
        }

        public async Task SupprimerAsync(int id)
        {
            var bilan = await _context.bilanAuditFlashs.FindAsync(id);
            if (bilan != null)
            {
                _context.bilanAuditFlashs.Remove(bilan);
                await _context.SaveChangesAsync();
            }
        }
        public async Task SupprimerParLigneEtDateAsync(string ligne, DateTime dateCalcul)
        {
            var bilans = await _context.bilanAuditFlashs
                .Where(b => b.Ligne == ligne && b.DateCalcul == dateCalcul)
                .ToListAsync();

            if (bilans.Any())
            {
                _context.bilanAuditFlashs.RemoveRange(bilans);
                await _context.SaveChangesAsync();
            }
        }

        public async Task SupprimerTousParLigneAsync(string ligne)
        {
            var bilans = await _context.bilanAuditFlashs
                .Where(b => b.Ligne == ligne)
                .ToListAsync();

            if (bilans.Any())
            {
                _context.bilanAuditFlashs.RemoveRange(bilans);
                await _context.SaveChangesAsync();
            }
        }

        public async Task MettreAJourAsync(BilanAuditFlash bilan)
        {
            _context.bilanAuditFlashs.Update(bilan);
            await _context.SaveChangesAsync();
        }

        public async Task<List<BilanAuditFlash>> GetBilansDansIntervalleAsync(DateTime debut, DateTime fin, string ligne, string type)
        {
            return await _context.bilanAuditFlashs
                .Where(b => b.Ligne == ligne && b.Type.ToUpper() == type.ToUpper() && b.DateCalcul >= debut && b.DateCalcul < fin)
                .ToListAsync();
        }


        public async Task<bool> ExisteDejaAsync(string ligne, DateTime dateCalcul, string type)
        {
            return await _context.bilanAuditFlashs.AnyAsync(b =>
                b.Ligne == ligne &&
                b.DateCalcul == dateCalcul &&
                b.Type.ToUpper() == type.ToUpper());
        }
        public async Task<List<string>> GetLignesAvecAuditsAsync(DateTime date)
        {
            var debut = date.Date.AddHours(6);
            var fin = debut.AddDays(1);

            return await _context.AuditFlashs
                .Where(a => a.DateAudit >= debut && a.DateAudit < fin)
                .Select(a => a.Ligne)
                .Distinct()
                .ToListAsync();
        }
        public async Task<List<AuditFlash>> GetParDateEtLigneAsync(DateTime date, string ligne)
        {
            var debut = date.Date.AddHours(6);
            var fin = debut.AddDays(1);

            return await _context.AuditFlashs
                .Where(a => a.Ligne == ligne && a.DateAudit >= debut && a.DateAudit < fin)
                .ToListAsync();
        }


        public async Task<BilanAuditFlash?> GetBilanAsync(string ligne, DateTime date, string type)
        {
            var dateFixe = date.Date.AddHours(6);

            return await _context.bilanAuditFlashs
                .FirstOrDefaultAsync(b =>
                    b.Ligne == ligne &&
                    b.DateCalcul == dateFixe &&
                    b.Type == type);
        }

    }

}
