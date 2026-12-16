using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces;
using Asteel.ApplicationCore.Interfaces.IAuthentication;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.IRepository.IPreserieRepo;
using Asteel.ApplicationCore.Record.Derogation;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Repository;
using Examen.ApplicationCore.Domain.Entite;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using System.Security.Claims;
using System.Text;

namespace Asteel.ApplicationCore.Services.ProtoService
{
    public class ProtoService : IProtoService
    {
        private readonly IProtoRepository _protoRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _env; 
        private readonly IAuditLogService _auditLogService;
        private readonly IEtapesCmsService _etapesCmsService;
        private readonly IPreserieRepository _preserieRepo;
        private readonly IDerogationService _derogationService;
        private readonly IUserRepository _userRepository;
        private readonly IUserService _userService;

        public ProtoService(IProtoRepository protoRepository,
                     IHttpContextAccessor httpContextAccessor,
                     IWebHostEnvironment env,
                     IAuditLogService audit,
                     IEtapesCmsService etapesCmsService,
                      IPreserieRepository preserieRepo,
                      IDerogationService derogationService,
                      IUserRepository userRepository,
                     IUserService userService)
        {
            _protoRepository = protoRepository;
            _httpContextAccessor = httpContextAccessor;
            _env = env;
            _auditLogService = audit;
            _etapesCmsService = etapesCmsService;
            _preserieRepo = preserieRepo;
            _derogationService = derogationService;
            _userRepository = userRepository;
            _userService = userService;
        }
        public async Task<User?> FindByNomPrenomAsync(string nomPrenom)
        {
            return await _userRepository.FindByNomPrenomAsync(nomPrenom);
        }


        public void AjouterProto(AddProtoDto protoDto)
        {

            var userMatriculeClaim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier);
            if (userMatriculeClaim == null)
                throw new Exception("Utilisateur non authentifié ou token invalide.");

            int userMatricule = int.Parse(userMatriculeClaim.Value);

            var proto = new Proto
            {
                RefProduit = protoDto.RefProduit,
                Date = protoDto.Date,
                LigneProduction = protoDto.LigneProduction,
                LigneProductionCms = protoDto.LigneProductionCms,
                Client = protoDto.Client,
                PCB = protoDto.PCB,
                ContenueLaser = protoDto.ContenueLaser,
                Statut = "inactive",
                Reunion = false,
                ValidationNomenclature = false,
                UserMatricule = userMatricule
            };

            _protoRepository.Ajouter(proto);
        }

        public Proto ObtenirProtoParRef(string refProduit)
        {
            return _protoRepository.ObtenirParRef(refProduit);
        }

        public void MettreAJourProto(Proto proto)
        {
            _protoRepository.MettreAJour(proto);
        }

        public List<Proto> ObtenirTousLesProtos()
        {
            return _protoRepository.ObtenirTous();
        }
        public bool ValiderPrototype(string refProduit, bool reunion, string fichierPLM, string fichierPRG, string commentaire,
    int? derogationReference, string? derogationSujet, string? derogationFichierPath, int userMatricule, out string messageErreur)
        {
            messageErreur = "";


            var proto = _protoRepository.ObtenirParRef(refProduit);
            if (proto == null)
            {
                messageErreur = $"❌ Erreur : Aucun prototype trouvé pour la référence {refProduit}";
                return false;
            }

            if (!reunion && string.IsNullOrWhiteSpace(commentaire))
            {
                messageErreur = "❌ Merci d'ajouter un commentaire car la réunion n'a pas été faite.";
                return false;
            }

            var (valide, erreurPython) = VerifierExcelAvecPython(fichierPLM, fichierPRG);
            if (!valide)
            {
                messageErreur = $"❌ Validation échouée :\n{erreurPython}";
                return false;
            }

            proto.Reunion = reunion;
            proto.Commentaire = commentaire;
            proto.ValidationNomenclature = true;
            proto.Statut = "active";
            _protoRepository.MettreAJour(proto);

            if (derogationReference.HasValue && !string.IsNullOrWhiteSpace(derogationSujet) && !string.IsNullOrWhiteSpace(derogationFichierPath))
            {
                var dto = new AddDerogationDto
                {
                    RefProduit = refProduit,
                    DerogationReference = derogationReference.Value,
                    DerogationSujet = derogationSujet,
                    DerogationFichierPath = derogationFichierPath,
                    DateDerogation = DateTime.UtcNow,
                    Etape = "ValidationProto"
                };

                var success = _derogationService.AjouterDerogationAsync(userMatricule, dto).Result;
                if (!success)
                {
                    messageErreur = "❌ Échec lors de l'ajout de la dérogation.";
                    return false;
                }
            }

            return true;
        }


        private (bool isValid, string erreurPython) VerifierExcelAvecPython(string fichierPLM, string fichierPRG)
        {
            try
            {
                string pythonScript = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "Examen.ApplicationCore", "PythonScripts", "comparer_excel.py"));
                string pythonExe = "python";

                if (!File.Exists(fichierPLM) || !File.Exists(fichierPRG))
                {
                    return (false, "❌ Erreur : Un ou les deux fichiers Excel sont introuvables.");
                }

                var start = new ProcessStartInfo
                {
                    FileName = pythonExe,
                    Arguments = $"\"{pythonScript}\" \"{fichierPLM}\" \"{fichierPRG}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8
                };

                using var process = new Process { StartInfo = start };
                process.Start();

                string stdout = process.StandardOutput.ReadToEnd().Trim();
                string stderr = process.StandardError.ReadToEnd().Trim();
                process.WaitForExit();

                Console.WriteLine("🔹 LOGS SCRIPT PYTHON 🔹");
                Console.WriteLine("STDOUT:\n" + stdout);
                Console.WriteLine("STDERR:\n" + stderr);

                if (process.ExitCode != 0 || !string.IsNullOrEmpty(stderr))
                {
                    return (false, stderr);
                }

                return (true, "");
            }
            catch (Exception ex)
            {
                return (false, $"❌ Erreur d'exécution du script Python : {ex.Message}");
            }
        }

        public async Task<bool> SupprimerProtoAsync(string refProduit)
        {
            var proto = await _protoRepository.ObtenirParRefAsync(refProduit);
            if (proto == null)
                return false;

            await _protoRepository.SupprimerProtoAsync(proto);
            return true;
        }

        public async Task<ProtoDetailDto?> GetDetailProtoAsync(string refProduit)
        {
            var proto = await _protoRepository.GetByRefProduitAsync(refProduit);
            if (proto == null)
                return null;

            //  Dossier dans wwwroot/Uploads/RefProduit
            var dossier = Path.Combine("Uploads", refProduit);

            var cheminPlm = Path.Combine(dossier, $"PLM_{refProduit}.xlsx");
            var cheminPrg = Path.Combine(dossier, $"PRG_{refProduit}.xlsx");

            var cheminPhysiquePlm = Path.Combine(_env.WebRootPath, cheminPlm);
            var cheminPhysiquePrg = Path.Combine(_env.WebRootPath, cheminPrg);

            return new ProtoDetailDto(
                proto.RefProduit,
                proto.Client,
                proto.Date,
                proto.LigneProduction,
                proto.LigneProductionCms,
                proto.PCB,
               
                proto.ValidationNomenclature,
                proto.Reunion,
                proto.Commentaire,
                System.IO.File.Exists(cheminPhysiquePlm) ? cheminPlm.Replace("\\", "/") : null,
                System.IO.File.Exists(cheminPhysiquePrg) ? cheminPrg.Replace("\\", "/") : null
            );
        }
        public async Task UpdateProtoAsync(string refProduit, UpdateProtoDto dto, int userMatricule)
        {
            var proto = await _protoRepository.GetByRefProduitAsync(refProduit.Trim());
            if (proto == null) throw new Exception("Proto introuvable.");

            var ancienProto = new Proto
            {
                PCB = proto.PCB,
                Client = proto.Client,
                Date = proto.Date,
                LigneProduction = proto.LigneProduction,
                LigneProductionCms = proto.LigneProductionCms,
                Statut = proto.Statut,
                ContenueLaser = proto.ContenueLaser,
                Commentaire = proto.Commentaire,
                Reunion = proto.Reunion
            };

            proto.PCB = dto.PCB;
            if (dto.Client != null) proto.Client = dto.Client;
            if (dto.Date.HasValue) proto.Date = dto.Date.Value;

            if (!string.IsNullOrWhiteSpace(dto.LigneProduction))
                proto.LigneProduction = dto.LigneProduction;

            if (!string.IsNullOrWhiteSpace(dto.LigneProductionCms))
                proto.LigneProductionCms = dto.LigneProductionCms;

            if (!string.IsNullOrWhiteSpace(dto.Statut))
                proto.Statut = dto.Statut;

            if (!string.IsNullOrWhiteSpace(dto.ContenueLaser))
                proto.ContenueLaser = dto.ContenueLaser;

            if (dto.Reunion.HasValue)
            {
                if (!dto.Reunion.Value && string.IsNullOrWhiteSpace(dto.Commentaire))
                {
                    throw new Exception("❌ Un commentaire est requis si la réunion J-1 n'a pas été faite.");
                }

                proto.Reunion = dto.Reunion.Value;
            }

            if (!string.IsNullOrWhiteSpace(dto.Commentaire))
                proto.Commentaire = dto.Commentaire;

            await _auditLogService.LogChangesAsync(ancienProto, proto, proto.RefProduit, userMatricule);
            await _protoRepository.MettreAJourAsync(proto);
        }


        public async Task<(bool success, string message)> MigrerVersPreserieAsync(string refProduit, int userMatricule)
        {
            var (checkSuccess, isComplet) = await _etapesCmsService.EstCompletPourPreserieAsync(refProduit);

            if (!checkSuccess)
                return (false, "❌ Erreur technique lors de la vérification des étapes CMS.");

            if (!isComplet)
            {
                var manquantes = string.Join(", ", _etapesCmsService.EtapesManquantes);
                return (false, $"❌ Étapes CMS incomplètes : {manquantes}");
            }

            var proto = await _protoRepository.GetByRefProduitAsync(refProduit);
            if (proto == null)
                return (false, "❌ Prototype introuvable.");

            var deja = await _preserieRepo.ExisteAsync(refProduit);
            if (deja)
                return (false, "⚠️ Ce prototype est déjà en présérie.");

            var preserie = new Preserie
            {
                RefProduit = proto.RefProduit,
                Client = proto.Client,
                PCB = proto.PCB,
                LigneProduction = proto.LigneProduction ?? "",              
                LigneProductionCms = proto.LigneProductionCms ?? "",       
                DateMigration = DateTime.UtcNow,
                UserMatricule = userMatricule
            };
            await _preserieRepo.AjouterAsync(preserie);
            return (true, "✅ Migration vers présérie effectuée avec succès.");
        }

        //methode qui fonctionne sans nom externe
        
        public async Task<bool> AffecterUtilisateursAsync(string refProduit, List<int> matricules, int matriculeAffecteur)
        {
            // 1️⃣ Vérification du prototype
            var proto = await _protoRepository.ObtenirParIdAsync(refProduit);
            if (proto == null)
                return false;
            // 2️⃣ Récupération des utilisateurs à affecter
            var users = await _userRepository.GetUsersByMatriculesAsync(matricules);
            if (users == null || !users.Any())
                return false;
            // 3️⃣ Récupération du nom du pilote
            var nomAffecteur = await _userService.GetNomByMatriculeAsync(matriculeAffecteur)
                               ?? "Utilisateur inconnu";
            // 4️⃣ Récupération des absences existantes pour ces utilisateurs
            var absencesExistantes = await _userRepository.GetAbsencesByRefProduitAndMatriculesAsync(refProduit, matricules);
            // 5️⃣ Parcours des utilisateurs
            foreach (var user in users)
            {
                // Ajouter dans la liste des affectés s’il n’y est pas déjà
                if (!proto.UtilisateursAffectes.Any(u => u.Matricule == user.Matricule))
                    proto.UtilisateursAffectes.Add(user);
                // Vérifier si une absence existe déjà
                var absence = absencesExistantes.FirstOrDefault(a => a.UserMatricule == user.Matricule);
                if (absence == null)
                {
                    // Création nouvelle absence avec le pilote
                    await _userRepository.AjouterAsync(new Absence
                    {
                        UserMatricule = user.Matricule,
                        RefProduit = refProduit,
                        Statut = StatutAffectation.EN_ATTENTE,
                        EstPresent = false,
                        Motif = "AFFECTATION",
                        Date = DateTime.UtcNow,
                        AffectePar = nomAffecteur
                    });
                }
                else if (string.IsNullOrEmpty(absence.AffectePar))
                {
                    // Mise à jour du pilote si non renseigné
                    absence.AffectePar = nomAffecteur;
                }
            }
            // 6️⃣ Sauvegarde finale
            await _protoRepository.MettreAJourAsync(proto);
            await _userRepository.SaveAsync();
            return true;
        }

        //avec nom externe 
              public async Task<bool> AffecterUtilisateursAsync(string refProduit, List<int> matricules, int matriculeAffecteur, string? nomExterne)
        {
            var proto = await _protoRepository.ObtenirParIdAsync(refProduit);
            if (proto == null) return false;

            var users = await _userRepository.GetUsersByMatriculesAsync(matricules);
            if (users == null || !users.Any()) return false;

            var nomAffecteur = await _userService.GetNomByMatriculeAsync(matriculeAffecteur) ?? "Utilisateur inconnu";

            var absencesExistantes = await _userRepository.GetAbsencesByRefProduitAndMatriculesAsync(refProduit, matricules);

            foreach (var user in users)
            {
                if (!proto.UtilisateursAffectes.Any(u => u.Matricule == user.Matricule))
                    proto.UtilisateursAffectes.Add(user);

                var absence = absencesExistantes.FirstOrDefault(a => a.UserMatricule == user.Matricule);
                if (absence == null)
                {
                    await _userRepository.AjouterAsync(new Absence
                    {
                        UserMatricule = user.Matricule,
                        RefProduit = refProduit,
                        Statut = StatutAffectation.EN_ATTENTE,
                        EstPresent = false,
                        Motif = "AFFECTATION",
                        Date = DateTime.UtcNow,
                        AffectePar = nomAffecteur,
                        NomExterne = nomExterne 
                    });
                }
                else if (string.IsNullOrEmpty(absence.AffectePar))
                {
                    absence.AffectePar = nomAffecteur;
                    absence.NomExterne = nomExterne;
                }
            }

            await _protoRepository.MettreAJourAsync(proto);
            await _userRepository.SaveAsync();
            return true;
        }

        public async Task<List<string>> ObtenirNomsExternesGlobauxAsync(string refProduit)
        {
            return await _userRepository.GetNomsExternesParRefProduitAsync(refProduit);
        }



        public async Task<List<Proto>> ObtenirTousAvecStatutPour(int matriculeUser)
        {
            var protos = await _protoRepository.ObtenirTousLesProtos();
            var affectations = await _userRepository.GetAbsencesParUserAsync(matriculeUser);

            foreach (var proto in protos)
            {
                var absence = affectations.FirstOrDefault(a => a.RefProduit == proto.RefProduit);
                proto.Presences = absence?.Statut;

                // 🔹 AffectePar est déjà un nom dans la BD
                if (!string.IsNullOrEmpty(absence?.AffectePar))
                {
                    proto.AffectePar = absence.AffectePar;
                }
            }

            return protos;
        }







    }
}