using Asteel.ApplicationCore.Domain.Entite.ScoreCard;

namespace Asteel.ApplicationCore.IRepository.IScoreCardRepo
{
    public interface IAuditFlashScoreService
    {
        // ✅ Calculs par ligne
        Task CalculerJournalierAsync(DateTime date, string ligne);
        Task CalculerHebdomadaireAsync(DateTime date, string ligne);
        Task CalculerMensuelAsync(DateTime date, string ligne);

        // ✅ Création du score GLOBAL-Lx (pour chaque ligne individuellement)
        Task CalculerJournalierGlobalAsync(DateTime date);

        // ✅ Recalcul complet pour UNE ligne (JOURNALIER + HEBDO + MENSUEL)
        Task RecalculerTousAsync(DateTime date, string ligne);

        // ✅ Recalcul GLOBAL (GLOBAL-L1, GLOBAL-L2...) pour toutes les lignes
        Task RecalculerGlobauxAsync(DateTime date);

        // ✅ Suppression des bilans pour une ligne
        Task SupprimerBilansPourLigneAsync(string ligne);                     // toutes dates
        Task SupprimerBilansPourLigneAsync(string ligne, DateTime date);     // date précise
        Task SupprimerParIdAsync(int id);                                     // par ID

        // ✅ Accès aux bilans
        Task<List<BilanAuditFlash>> GetBilanJournalierAsync(string ligne);
        Task<List<BilanAuditFlash>> GetBilanHebdomadaireAsync(string ligne);
        Task<List<BilanAuditFlash>> GetBilanMensuelAsync(string ligne);
        Task<List<BilanAuditFlash>> GetAllBilansAsync();
        Task CalculerMensuelGlobalAsync(DateTime dateEffective);
        Task CalculerHebdomadaireGlobalAsync(DateTime dateEffective);
    }

}
