using Microsoft.AspNetCore.Mvc.RazorPages;
using Asteel.ApplicationCore.InterfacesService.ScoreCard;
using Microsoft.AspNetCore.Mvc;
using Asteel.ApplicationCore.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;

public class TousAuditFlashModel : PageModel
{
    private readonly IServiceAuditFlash _auditService;

    public TousAuditFlashModel(IServiceAuditFlash auditService)
    {
        _auditService = auditService;
    }
    public string Role => User?.FindFirst(ClaimTypes.Role)?.Value ?? "";

    public bool IsAdminRole =>
        Role == "ADMIN" || Role == "ING_QUALITE" || Role == "ING_PROCESS";

    public bool IsOperatorRole =>
        Role == "CONTROLEUR" || Role == "TECHNICIENNE";
    public List<AuditFlash> Audits { get; set; } = new();

    public async Task OnGetAsync()
    {
        Audits = await _auditService.GetTousAsync();
    }

    // 🔁 Renvoie la liste des questions, résultats OK/NOK, et observation pour un audit donné
    public IEnumerable<(int Groupe, string Question, int Ok, int Nok, string Observation)> GetQuestions(AuditFlash audit)
    {
        yield return (1, "1-1 Il existe une fiche d’instruction au poste au dernier indice et validée", B(audit.Doc1_1), N(audit.Doc1_1), Obs(audit, "Doc1_1"));
        yield return (1, "1-2 L’application est conforme sauf dérogation", B(audit.Doc1_2), N(audit.Doc1_2), Obs(audit, "Doc1_2"));
        yield return (1, "1-3 Les fiches d’instruction sont utilisées pendant la production", B(audit.Doc1_3), N(audit.Doc1_3), Obs(audit, "Doc1_3"));
        yield return (1, "1-4 L’opérateur a connaissance du défaut client", B(audit.Doc1_4), N(audit.Doc1_4), Obs(audit, "Doc1_4"));
        yield return (1, "1-5 Il existe un suivi qualité client", B(audit.Doc1_5), N(audit.Doc1_5), Obs(audit, "Doc1_5"));
        yield return (1, "1-6 Les dérives sont connues et les actions prises", B(audit.Doc1_6), N(audit.Doc1_6), Obs(audit, "Doc1_6"));
        yield return (1, "1-7 Le Plan d’actions est à jour", B(audit.Doc1_7), N(audit.Doc1_7), Obs(audit, "Doc1_7"));

        yield return (2, "2-1 L’opérateur est habilité", B(audit.Qual2_1), N(audit.Qual2_1), Obs(audit, "Qual2_1"));
        yield return (2, "2-2 Le personnel est habilité pour les opérations ESD", B(audit.Qual2_2), N(audit.Qual2_2), Obs(audit, "Qual2_2"));
        yield return (2, "2-3 La polyvalence est conforme au tableau de polyvalence", B(audit.Qual2_3), N(audit.Qual2_3), Obs(audit, "Qual2_3"));

        yield return (3, "3-1 Le FIFO est respecté", B(audit.Mat3_1), N(audit.Mat3_1), Obs(audit, "Mat3_1"));
        yield return (3, "3-2 Les composants sont conformes et rangés", B(audit.Mat3_2), N(audit.Mat3_2), Obs(audit, "Mat3_2"));
        yield return (3, "3-3 Les lots sont identifiables et en bon état", B(audit.Mat3_3), N(audit.Mat3_3), Obs(audit, "Mat3_3"));
        yield return (3, "3-4 Pas de mélange de lots/composants", B(audit.Mat3_4), N(audit.Mat3_4), Obs(audit, "Mat3_4"));
        yield return (3, "3-5 La quantité engagée est maîtrisée", B(audit.Mat3_5), N(audit.Mat3_5), Obs(audit, "Mat3_5"));
        yield return (3, "3-6 Les PCB sont en bon état", B(audit.Mat3_6), N(audit.Mat3_6), Obs(audit, "Mat3_6"));
        yield return (3, "3-7 Les PCB sont bien rangés", B(audit.Mat3_7), N(audit.Mat3_7), Obs(audit, "Mat3_7"));
        yield return (3, "3-8 Pas de composants périmés", B(audit.Mat3_8), N(audit.Mat3_8), Obs(audit, "Mat3_8"));
        yield return (3, "3-9 Pas de composants en souffrance", B(audit.Mat3_9), N(audit.Mat3_9), Obs(audit, "Mat3_9"));

        yield return (4, "4-1 L’opérateur porte les EPI", B(audit.Secu4_1), N(audit.Secu4_1), Obs(audit, "Secu4_1"));
        yield return (4, "4-2 Le poste est sécurisé", B(audit.Secu4_2), N(audit.Secu4_2), Obs(audit, "Secu4_2"));
        yield return (4, "4-3 Pas d’outillage endommagé", B(audit.Secu4_3), N(audit.Secu4_3), Obs(audit, "Secu4_3"));
        yield return (4, "4-4 Les outils sont rangés", B(audit.Secu4_4), N(audit.Secu4_4), Obs(audit, "Secu4_4"));
        yield return (4, "4-5 Aucun danger visible sur le poste", B(audit.Secu4_5), N(audit.Secu4_5), Obs(audit, "Secu4_5"));
        yield return (4, "4-6 Les instructions sécurité sont affichées", B(audit.Secu4_6), N(audit.Secu4_6), Obs(audit, "Secu4_6"));

        yield return (5, "5-1 Les défauts sont détectés", B(audit.Qual5_1), N(audit.Qual5_1), Obs(audit, "Qual5_1"));
        yield return (5, "5-2 Les défauts sont enregistrés", B(audit.Qual5_2), N(audit.Qual5_2), Obs(audit, "Qual5_2"));
        yield return (5, "5-3 Les rebuts sont identifiés", B(audit.Qual5_3), N(audit.Qual5_3), Obs(audit, "Qual5_3"));
        yield return (5, "5-4 Les défauts sont tracés", B(audit.Qual5_4), N(audit.Qual5_4), Obs(audit, "Qual5_4"));
        yield return (5, "5-5 Les composants NOK sont mis en quarantaine", B(audit.Qual5_5), N(audit.Qual5_5), Obs(audit, "Qual5_5"));
        yield return (5, "5-6 Les contrôles sont réalisés", B(audit.Qual5_6), N(audit.Qual5_6), Obs(audit, "Qual5_6"));
        yield return (5, "5-7 Les instructions de contrôle sont présentes", B(audit.Qual5_7), N(audit.Qual5_7), Obs(audit, "Qual5_7"));
        yield return (5, "5-8 Les pièces sont correctement manipulées", B(audit.Qual5_8), N(audit.Qual5_8), Obs(audit, "Qual5_8"));
        yield return (5, "5-9 Les mesures sont exactes", B(audit.Qual5_9), N(audit.Qual5_9), Obs(audit, "Qual5_9"));
        yield return (5, "5-10 Pas de pièce égarée sur le poste", B(audit.Qual5_10), N(audit.Qual5_10), Obs(audit, "Qual5_10"));

        yield return (6, "6-1 Poste relié à la terre", B(audit.Esd6_1), N(audit.Esd6_1), Obs(audit, "Esd6_1"));
        yield return (6, "6-2 L’opérateur porte les bracelets", B(audit.Esd6_2), N(audit.Esd6_2), Obs(audit, "Esd6_2"));
        yield return (6, "6-3 Tapis ESD présent et propre", B(audit.Esd6_3), N(audit.Esd6_3), Obs(audit, "Esd6_3"));
        yield return (6, "6-4 PCB protégés en attente", B(audit.Esd6_4), N(audit.Esd6_4), Obs(audit, "Esd6_4"));

        yield return (7, "7-1 Moyens identifiés et étalonnés", B(audit.Moy7_1), N(audit.Moy7_1), Obs(audit, "Moy7_1"));
        yield return (7, "7-2 Moyens adaptés et en bon état", B(audit.Moy7_2), N(audit.Moy7_2), Obs(audit, "Moy7_2"));
        yield return (7, "7-3 Les moyens sont utilisés", B(audit.Moy7_3), N(audit.Moy7_3), Obs(audit, "Moy7_3"));
        yield return (7, "7-4 Moyens protégés de l’ESD", B(audit.Moy7_4), N(audit.Moy7_4), Obs(audit, "Moy7_4"));
        yield return (7, "7-5 Les rapports de contrôle sont archivés", B(audit.Moy7_5), N(audit.Moy7_5), Obs(audit, "Moy7_5"));

        yield return (8, "8-1 Poste propre et rangé", B(audit.Cinq8_1), N(audit.Cinq8_1), Obs(audit, "Cinq8_1"));
        yield return (8, "8-2 Environnement propre", B(audit.Cinq8_2), N(audit.Cinq8_2), Obs(audit, "Cinq8_2"));
        yield return (8, "8-3 Outillage rangé", B(audit.Cinq8_3), N(audit.Cinq8_3), Obs(audit, "Cinq8_3"));
        yield return (8, "8-4 Consommables en ordre", B(audit.Cinq8_4), N(audit.Cinq8_4), Obs(audit, "Cinq8_4"));
        yield return (8, "8-5 Papiers ou documents triés", B(audit.Cinq8_5), N(audit.Cinq8_5), Obs(audit, "Cinq8_5"));
        yield return (8, "8-6 Affichage clair", B(audit.Cinq8_6), N(audit.Cinq8_6), Obs(audit, "Cinq8_6"));
        yield return (8, "8-7 Zone de production conforme", B(audit.Cinq8_7), N(audit.Cinq8_7), Obs(audit, "Cinq8_7"));
    }

    private int B(bool? b) => b == true ? 1 : 0;
    private int N(bool? b) => b == false ? 1 : 0;

    private string Obs(AuditFlash audit, string questionId)
    {
        return audit.ActionsCorrectives?
                   .FirstOrDefault(a => a.QuestionId == questionId)?.Description ?? "";
    }

    public string GetNomGroupe(int groupe) => groupe switch
    {
        1 => "📄 Documentation",
        2 => "👷 Qualification",
        3 => "📦 Matière",
        4 => "🛡 Sécurité",
        5 => "🧪 Qualité",
        6 => "⚡ ESD",
        7 => "🛠 Moyens",
        8 => "🧹 5S",
        _ => "Autre"
    };
}
