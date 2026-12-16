using Microsoft.AspNetCore.Mvc.RazorPages;
using Asteel.ApplicationCore.InterfacesService.ScoreCard;
using Asteel.ApplicationCore.Record.ScoreCard;
using System.Globalization;
using Asteel.ApplicationCore.Record.ScoreCard.Asteel.ApplicationCore.InterfacesService.ScoreCard;
using Asteel.ApplicationCore.Entities;
using System.Security.Claims;

public class QuestionItem
{
    public string Id { get; set; }
    public string Indice { get; set; }
    public string Libelle { get; set; }
}

public class AuditFlashModel : PageModel
{
    private readonly IServiceAuditFlash _service;

    public AuditFlashModel(IServiceAuditFlash service)
    {
        _service = service;
    }

   

        public List<QuestionItem> Questions { get; set; } = new();
        public DateTime Today { get; set; }
        public int Semaine { get; set; }
        public int Mois { get; set; }
        public int Annee { get; set; }

        public AuditFlash? AuditCourant { get; set; }

        public string GetSectionTitle(string indice)
        {
            return indice switch
            {
                "1" => "Documentation",
                "2" => "Qualification",
                "3" => "Matière",
                "4" => "Sécurité",
                "5" => "Maîtrise Qualité",
                "6" => "ESD",
                "7" => "Moyens",
                "8" => "5S",
                _ => "Autres"
            };
        }
    public string Role => User?.FindFirst(ClaimTypes.Role)?.Value ?? "";

    public bool IsAdminRole =>
        Role == "ADMIN" || Role == "ING_QUALITE" || Role == "ING_PROCESS";

    public bool IsOperatorRole =>
        Role == "CONTROLEUR" || Role == "TECHNICIENNE";

    public bool? GetReponse(string questionId)
        {
            var prop = AuditCourant?.GetType().GetProperty(questionId);
            return prop?.GetValue(AuditCourant) as bool?;
        }

        public string? GetObservation(string questionId)
        {
            var action = AuditCourant?.ActionsCorrectives?.FirstOrDefault(a => a.QuestionId == questionId);
            return action?.Description;
        }

        public async Task OnGetAsync()
        {
            Today = DateTime.Today;
            CultureInfo culture = CultureInfo.CurrentCulture;
            Semaine = culture.Calendar.GetWeekOfYear(Today, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            Mois = Today.Month;
            Annee = Today.Year;

            // 🧠 Vérifie utilisateur connecté
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
            {
                AuditCourant = null;
                return;
            }

            // 📦 Vérifie ligne
            var ligne = HttpContext.Session.GetString("LigneTravail");
            if (string.IsNullOrEmpty(ligne))
            {
                AuditCourant = null;
                return;
            }

            // 🔍 Récupération de l’audit du shift
            AuditCourant = await _service.GetMonAuditAsync(ligne, matricule);
            Questions = new List<QuestionItem>
  {
      // 1. Documentation
      new() { Id = "Doc1_1", Indice = "1", Libelle = "1-1 Il existe une fiche d’instruction au poste au dernier indice et validée" },
      new() { Id = "Doc1_2", Indice = "1", Libelle = "1-2 L’application est conforme à ce qui est décrit dans la fiche d’instruction sauf dérogation" },
      new() { Id = "Doc1_3", Indice = "1", Libelle = "1-3 Les check-lists et Ok-démarrage sont correctement remplis" },
      new() { Id = "Doc1_4", Indice = "1", Libelle = "1-4 Les cahiers de suivi de nettoyage des pochoirs/racles sont correctement remplis" },
      new() { Id = "Doc1_5", Indice = "1", Libelle = "1-5 Le cahier de suivi d'étuvage est correctement rempli" },
      new() { Id = "Doc1_6", Indice = "1", Libelle = "1-6 Le cahier de suivi du poste étiquetage est correctement rempli" },
      new() { Id = "Doc1_7", Indice = "1", Libelle = "1-7 Les suivi MSL sont correctement remplis" },

      // 2. Qualification
      new() { Id = "Qual2_1", Indice = "2", Libelle = "2-1 L'opérateur figure bien sur la grille de compétences pour le poste occupé" },
      new() { Id = "Qual2_2", Indice = "2", Libelle = "2-2 La grille de compétences est à jour, validée et la date de validation ne dépasse pas un mois" },
      new() { Id = "Qual2_3", Indice = "2", Libelle = "2-3 L'opérateur porte-t-il un badge" },

      // 3. Matière
      new() { Id = "Mat3_1", Indice = "3", Libelle = "3-1 Les bacs de composants et de cartes sont identifiés et rangés dans leurs emplacements dédiés" },
      new() { Id = "Mat3_2", Indice = "3", Libelle = "3-2 Pas de mélange de composants ou de références dans le même bac" },
      new() { Id = "Mat3_3", Indice = "3", Libelle = "3-3 Les cartes sont bien rangées dans les bacs (pas de cartes placées les unes sur les autres)" },
      new() { Id = "Mat3_4", Indice = "3", Libelle = "3-4 Les produits non conformes sont identifiés et placés dans l'emplacement dédié" },
      new() { Id = "Mat3_5", Indice = "3", Libelle = "3-5 Respect du délai d'ouverture des pots de crème/colle et délai de stabilisation" },
      new() { Id = "Mat3_6", Indice = "3", Libelle = "3-6 Les dates d'expiration des consommables (crème, colle) sont valables" },
      new() { Id = "Mat3_7", Indice = "3", Libelle = "3-7 Le rebut est identifié et placé dans son emplacement dédié" },
      new() { Id = "Mat3_8", Indice = "3", Libelle = "3-8 Le rebut de l'équipe précédente est déclaré" },
      new() { Id = "Mat3_9", Indice = "3", Libelle = "3-9 Les composants et les cartes au poste dépannage sont rangés et identifiés" },

      // 4. Sécurité
      new() { Id = "Secu4_1", Indice = "4", Libelle = "4-1 Les câbles, prises et raccordements sont en bon état et sécurisés" },
      new() { Id = "Secu4_2", Indice = "4", Libelle = "4-2 Les lampes au niveau des postes de travail sont fonctionnelles" },
      new() { Id = "Secu4_3", Indice = "4", Libelle = "4-3 Le poste ne comporte pas de parties acérées pouvant blesser" },
      new() { Id = "Secu4_4", Indice = "4", Libelle = "4-4 Les équipements de protection sont utilisés si besoin (gants...)" },
      new() { Id = "Secu4_5", Indice = "4", Libelle = "4-5 Les arrêts d'urgence/zones dangereuses sont signalés et accessibles" },
      new() { Id = "Secu4_6", Indice = "4", Libelle = "4-6 Les postes de travail sont ergonomiques" },

      // 5. Qualité
      new() { Id = "Qual5_1", Indice = "5", Libelle = "5-1 Présence de la première pièce validée à son emplacement dédié" },
      new() { Id = "Qual5_2", Indice = "5", Libelle = "5-2 Présence des cartes modèles dans leurs emplacements dédiés" },
      new() { Id = "Qual5_3", Indice = "5", Libelle = "5-3 L’opérateur connaît les résultats qualité et production de la ligne" },
      new() { Id = "Qual5_4", Indice = "5", Libelle = "5-4 QRQCs ligne réalisés régulièrement avec mesure d'efficacité" },
      new() { Id = "Qual5_5", Indice = "5", Libelle = "5-5 L'opérateur connaît les objectifs et la politique qualité" },
      new() { Id = "Qual5_6", Indice = "5", Libelle = "5-6 Présence des bacs rouges sur chaque poste" },
      new() { Id = "Qual5_7", Indice = "5", Libelle = "5-7 Armoire des cartes modèles identifiée avec liste affichée à jour" },
      new() { Id = "Qual5_8", Indice = "5", Libelle = "5-8 Le tableau QCDM de la ZAP est bien rempli et à jour" },
      new() { Id = "Qual5_9", Indice = "5", Libelle = "5-9 Le produit conforme/non conforme est identifié tout au long du process" },
      new() { Id = "Qual5_10", Indice = "5", Libelle = "5-10 Les tableaux de marche ligne sont bien remplis et à jour" },

      // 6. ESD
      new() { Id = "Esd6_1", Indice = "6", Libelle = "6-1 Le personnel porte une blouse fermée" },
      new() { Id = "Esd6_2", Indice = "6", Libelle = "6-2 L’opérateur porte bracelet (assis) et sabots ou 2 talonnettes" },
      new() { Id = "Esd6_3", Indice = "6", Libelle = "6-3 Les cheveux sont couverts ou attachés" },
      new() { Id = "Esd6_4", Indice = "6", Libelle = "6-4 Les postes/chaises/chariots/fers sont reliés à la terre" },

      // 7. Moyens
      new() { Id = "Moy7_1", Indice = "7", Libelle = "7-1 L'opérateur sait interpréter les messages machine" },
      new() { Id = "Moy7_2", Indice = "7", Libelle = "7-2 Les moyens de mesure sont vérifiés/étalonnés avec étiquette" },
      new() { Id = "Moy7_3", Indice = "7", Libelle = "7-3 La maintenance 1er niveau est effectuée et tracée" },
      new() { Id = "Moy7_4", Indice = "7", Libelle = "7-4 Le fer à souder utilisé est conforme (panne/température)" },
      new() { Id = "Moy7_5", Indice = "7", Libelle = "7-5 Gabarits et interfaces de test identifiés et rangés" },

      // 8. 5S
      new() { Id = "Cinq8_1", Indice = "8", Libelle = "8-1 Les postes et lignes d'intégration sont identifiés" },
      new() { Id = "Cinq8_2", Indice = "8", Libelle = "8-2 Objets inutiles éliminés systématiquement" },
      new() { Id = "Cinq8_3", Indice = "8", Libelle = "8-3 Tous les objets sont rangés et identifiés" },
      new() { Id = "Cinq8_4", Indice = "8", Libelle = "8-4 Zones ZAP identifiées et tracées (zone rouge, PF...)" },
      new() { Id = "Cinq8_5", Indice = "8", Libelle = "8-5 Poste de travail et armoires propres" },
      new() { Id = "Cinq8_6", Indice = "8", Libelle = "8-6 Le sol est propre (pas de composants...)" },
      new() { Id = "Cinq8_7", Indice = "8", Libelle = "8-7 Kit de nettoyage complet et en place" }
  };
        }
    }
