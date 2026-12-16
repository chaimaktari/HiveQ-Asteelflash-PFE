using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.Entities;
using Microsoft.EntityFrameworkCore;


namespace Asteel.ApplicationCore.IRepository.IScoreCardRepo
{
    public interface IBilanAuditFlashRepository
    {
        Task AjouterAsync(BilanAuditFlash bilan);
        Task<BilanAuditFlash?> GetByIdAsync(int id);
        Task<List<BilanAuditFlash>> GetAllAsync();
        Task<List<BilanAuditFlash>> GetParLigneEtTypeAsync(string ligne, string type);
        Task<List<BilanAuditFlash>> GetParDateEtTypeAsync(DateTime date, string type);
        Task SupprimerAsync(int id);
        Task SupprimerParLigneEtDateAsync(string ligne, DateTime dateCalcul);

        Task MettreAJourAsync(BilanAuditFlash bilan);
        Task SupprimerTousParLigneAsync(string ligne);
        Task<List<BilanAuditFlash>> GetBilansDansIntervalleAsync(DateTime debut, DateTime fin, string ligne, string type);

        Task<bool> ExisteDejaAsync(string ligne, DateTime dateCalcul, string type);
        Task<List<string>> GetLignesAvecAuditsAsync(DateTime date);
        Task<List<AuditFlash>> GetParDateEtLigneAsync(DateTime date, string ligne);
        Task<BilanAuditFlash?> GetBilanAsync(string ligne, DateTime date, string type);
    }

}
