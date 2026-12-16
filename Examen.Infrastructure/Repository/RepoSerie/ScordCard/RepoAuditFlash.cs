using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.Entities;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository.RepoSerie.ScordCard
{
    public class RepoAuditFlash : IRepoAuditFlash
    {
        private readonly AsteelFlash _context;

        public RepoAuditFlash(AsteelFlash context)
        {
            _context = context;
        }

        public async Task<List<AuditFlash>> GetAllAsync()
        {
            return await _context.AuditFlashs
                  .Include(a => a.User) 
                .Include(a => a.ActionsCorrectives) 
                .OrderByDescending(a => a.DateAudit)
                .ToListAsync();
        }


        //a suppr
        public async Task SupprimerParDateAsync(DateTime dateAudit, string ligne, int matricule)
        {
            var annee = dateAudit.Year;
            var mois = dateAudit.Month;

            var audit = await _context.AuditFlashs
                .FirstOrDefaultAsync(a =>
                    a.Annee == annee &&
                    a.Mois == mois &&
                    a.Ligne == ligne &&
                    a.Matricule == matricule);

            if (audit != null)
            {
                _context.AuditFlashs.Remove(audit);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<AuditFlash>> GetAuditsDansPlageAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.AuditFlashs
                .Where(a => a.DateAudit >= dateDebut && a.DateAudit < dateFin)
                .ToListAsync();
        }
        public async Task<List<AuditFlash>> GetAuditsDansPlageAsync(DateTime debut, DateTime fin, string ligne)
        {
            return await _context.AuditFlashs
                .Where(a => a.Ligne == ligne &&
                            a.DateAudit >= debut &&
                            a.DateAudit < fin)
                .ToListAsync();
        }

        public async Task<AuditFlash?> GetByDateLigneUserShiftAsync(DateTime date, string ligne, string shift, int userMatricule)
        {
            return await _context.AuditFlashs
                .Include(a => a.ActionsCorrectives)
                .FirstOrDefaultAsync(a =>
                    a.DateAudit.Date == date.Date &&
                    a.Ligne == ligne &&
                    a.Shift == shift &&
                    a.Matricule == userMatricule);
        }

        public async Task<AuditFlash?> GetByDateLigneUserAsync(DateTime date, string ligne, int userMatricule)
        {
            return await _context.AuditFlashs
                .Include(a => a.ActionsCorrectives)
                .FirstOrDefaultAsync(a =>
                    a.DateAudit.Date == date.Date &&
                    a.Ligne == ligne &&
                    a.Matricule == userMatricule);
        }

        public async Task<bool> ExistePourShiftAsync(DateTime date, string shift, string ligne, int matricule)
        {
            return await _context.AuditFlashs.AnyAsync(a =>
                a.DateCreation == date &&
                a.Shift == shift &&
                a.Ligne == ligne &&
                a.Matricule == matricule);
        }
        public async Task<bool> ExistePourLigneShiftAsync(DateTime dateEffective, string shift, string ligne)
        {
            var debut = dateEffective.Date.AddHours(6);
            var fin = debut.AddDays(1).AddMinutes(-1);

            return await _context.AuditFlashs.AnyAsync(a =>
                a.Ligne == ligne &&
                a.Shift == shift &&
                a.DateAudit >= debut &&
                a.DateAudit <= fin);
        }




        public async Task<AuditFlash?> GetAudit(DateTime dateEffective, string shift, int userMatricule)
        {
            return await _context.AuditFlashs
                .FirstOrDefaultAsync(a =>
                    a.DateCreation == dateEffective &&
                    a.Shift == shift &&
                    a.Matricule == userMatricule);
        }


        public async Task AjouterAuditFlashAsync(AuditFlash audit)
        {
            await _context.AuditFlashs.AddAsync(audit);
            await _context.SaveChangesAsync();
        }

      
        public async Task SupprimerParDateAsync(DateTime dateAudit)
        {
            var annee = dateAudit.Year;
            var mois = dateAudit.Month;

            var audit = await _context.AuditFlashs
                .FirstOrDefaultAsync(a => a.Annee == annee && a.Mois == mois);

            if (audit != null)
            {
                _context.AuditFlashs.Remove(audit);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<AuditFlash?> GetAuditFlashParMoisAsync(int annee, int mois)
        {
            return await _context.AuditFlashs
                .Include(a => a.ActionsCorrectives)
                .FirstOrDefaultAsync(a => a.Mois == mois && a.Annee == annee);
        }

        public async Task UpdateAuditFlashAsync(AuditFlash audit, List<ActionCorrectiveAudit> nouvellesActions)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var auditExistant = await _context.AuditFlashs
                    .Include(a => a.ActionsCorrectives)
                    .FirstOrDefaultAsync(a => a.Id == audit.Id); // 🔍 récupération par ID

                if (auditExistant == null)
                    throw new Exception("Audit introuvable.");

                // 👇 Pas besoin de SetValues ! Les champs sont déjà mis à jour côté service

                // 🧹 Supprimer les anciennes actions correctives
                _context.actionCorrectiveAudits.RemoveRange(auditExistant.ActionsCorrectives);
                auditExistant.ActionsCorrectives.Clear();

                // ➕ Ajouter les nouvelles
                foreach (var action in nouvellesActions)
                {
                    auditExistant.ActionsCorrectives.Add(new ActionCorrectiveAudit
                    {
                        QuestionId = action.QuestionId,
                        Description = action.Description,
                        AuditFlashId = auditExistant.Id
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


    }

}