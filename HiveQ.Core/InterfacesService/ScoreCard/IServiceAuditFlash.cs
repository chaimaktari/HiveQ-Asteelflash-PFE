using HiveQ.Core.Entities;
using HiveQ.Core.Record.ScoreCard;
using HiveQ.Core.Record.ScoreCard.HiveQ.Core.InterfacesService.ScoreCard;

namespace HiveQ.Core.InterfacesService.ScoreCard
{
    public interface IServiceAuditFlash
    {
        Task<List<AuditFlash>> GetTousAsync();



        Task UpdateAsync(UpdateAuditFlashDto dto, int matricule);
        Task<AuditFlashDto?> GetAuditParMoisAsync(int annee, int mois);
     

        Task AjouterAsync(AddAuditFlashDto dto, int matricule, string ligne);

        // Task<AuditFlash?> GetAuditAsync(DateTime dateEffective, string shift, int userMatricule);

       Task<AuditFlash?> GetMonAuditAsync(string ligne, int matricule);
        Task SupprimerAuditAsync(DateTime date);
        Task<bool> ExistePourLigneEtShiftActuelAsync(string ligne);

    }
}
