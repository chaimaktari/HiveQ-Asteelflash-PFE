using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.Entities;
using Microsoft.EntityFrameworkCore;

namespace Asteel.ApplicationCore.IRepository.IScoreCardRepo
{
    public interface IRepoAuditFlash
    {
        Task AjouterAuditFlashAsync(AuditFlash audit);
      
        Task<AuditFlash?> GetAuditFlashParMoisAsync(int annee, int mois);
        Task UpdateAuditFlashAsync(AuditFlash audit, List<ActionCorrectiveAudit> nouvellesActions);
        Task SupprimerParDateAsync(DateTime dateAudit);
    
      //  Task<AuditFlash?> GetByDateShiftLigneAsync(DateTime date, string shift, string ligne);
        Task<AuditFlash?> GetByDateLigneUserAsync(DateTime date, string ligne, int userMatricule);
        Task<AuditFlash?> GetAudit(DateTime dateEffective, string shift, int userMatricule);

        Task<bool> ExistePourShiftAsync(DateTime date, string shift, string ligne, int matricule);

         // ✅ Méthode complète et bien nommée pour audit par shift
    Task<AuditFlash?> GetByDateLigneUserShiftAsync(DateTime date, string ligne, string shift, int userMatricule);
        Task<List<AuditFlash>> GetAuditsDansPlageAsync(DateTime dateDebut, DateTime dateFin, string ligne);

        Task<List<AuditFlash>> GetAuditsDansPlageAsync(DateTime dateDebut, DateTime dateFin);
        Task SupprimerParDateAsync(DateTime dateAudit, string ligne, int matricule);
        Task<List<AuditFlash>> GetAllAsync();
        Task<bool> ExistePourLigneShiftAsync(DateTime dateEffective, string shift, string ligne);



    }
}
 