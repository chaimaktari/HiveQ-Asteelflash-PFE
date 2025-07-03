using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Record.Serie.avis_de_modif;
using Microsoft.FSharp.Core;

namespace Asteel.ApplicationCore.Services.ProtoService
{
    public class LaserService : ILaserService
    {
        private readonly ILaserRepository _laserRepository;
        private readonly IVppRepository _vppRepository;
        private readonly IProtoRepository _protoRepository;
        private readonly IAuditLogService _audit;
        public LaserService(ILaserRepository laserRepository, IVppRepository vppRepository, IProtoRepository protoRepository, IAuditLogService audit)
        {
            _laserRepository = laserRepository;
            _vppRepository = vppRepository;
            _protoRepository = protoRepository;
            _audit = audit;
        }

        // 📸 Ajouter un laser après vérification
        public async Task<(bool Success, string Message)> AjouterLaser(string refProduit, string contenue, int userMatricule, string? imageBase64)
        {
            var proto = await _protoRepository.ObtenirParRefAsync(refProduit);
            if (proto == null)
                return (false, "❌ Prototype introuvable.");

            if (!string.Equals(proto.ContenueLaser?.Trim(), contenue?.Trim(), StringComparison.OrdinalIgnoreCase))
                return (false, "❌ Le contenu scanné ne correspond pas au contenu défini pour ce prototype.");

            var existeDeja = await _laserRepository.ExisteContenue(refProduit, contenue);
            if (existeDeja)
                return (false, "❌ Ce contenu a déjà été scanné pour ce prototype.");

            var laser = new Laser
            {
                RefProduit = refProduit,
                Contenue = contenue,
                ImageBase64 = imageBase64,
                UserMatricule = userMatricule,
                Horaire = DateTime.Now,
                CodeArticle = contenue
            };

            await _laserRepository.AjouterAsync(laser);
            await _laserRepository.SaveAsync();

            return (true, "✅ Contenu Laser ajouté avec succès !");
        }

        // ✅ Vérifier si tous les contenus attendus sont scannés
        public async Task<(bool success, bool complet)> EstCompletLaser(string refProduit)
        {
            try
            {
                // Vérifie simplement que le contenu attendu (ContenueLaser) est scanné
                var proto = await _protoRepository.ObtenirParRefAsync(refProduit);
                if (proto == null || string.IsNullOrWhiteSpace(proto.ContenueLaser))
                    return (false, false);

                var existe = await _laserRepository.ExisteContenue(refProduit, proto.ContenueLaser);
                return (true, existe);
            }
            catch
            {
                return (false, false);
            }
        }


        // 🗑️ Supprimer un contenu scanné
        public async Task<(bool Success, string Message)> SupprimerContenueLaser(string refProduit, string contenue)
        {
            var laser = await _laserRepository.GetByContenuAndRefProduit(contenue, refProduit);
            if (laser == null)
            {
                return (false, $"❌ Aucun enregistrement trouvé pour '{contenue}' dans '{refProduit}'.");
            }

            _laserRepository.Supprimer(laser);
            await _laserRepository.SaveAsync();

            return (true, $"🗑️ Contenu '{contenue}' supprimé avec succès.");
        }



        public async Task<(bool Success, string Message)> VerifierContenuLaserAsync(string refProduit, string contenue)
        {
            // 1. Vérifier que le prototype existe
            var proto = await _protoRepository.ObtenirParRefAsync(refProduit);
            if (proto == null)
                return (false, "❌ Prototype introuvable.");

            // 2. Vérifier que le contenu correspond à celui attendu
            if (!string.Equals(proto.ContenueLaser?.Trim(), contenue?.Trim(), StringComparison.OrdinalIgnoreCase))
                return (false, "❌ Le contenu scanné ne correspond pas au contenu attendu.");

            // 3. Vérifier que le contenu n’a pas déjà été scanné
            var existe = await _laserRepository.ExisteContenue(refProduit, contenue);
            if (existe)
                return (false, "❌ Ce contenu a déjà été scanné.");

            // 4. Tout est OK
            return (true, "✅ Contenu valide, vous pouvez capturer l’image.");
        }



        public async Task<List<LaserWithUserDto>> GetAllLaserByRefProduit(string refProduit)
        {
            var lasers = await _laserRepository.GetAllLaserWithUserByRefProduit(refProduit);
            return lasers.Select(l => new LaserWithUserDto
            (
                l.Contenue,
                l.Horaire,
                l.UserMatricule,
                l.User.Nom + " " + l.User.Prenom,
                l.ImageBase64
            )).ToList();
        }


        //pr avis de modif 
        /* public async Task<(bool Success, string Message)> UpdateLaserAsync(string contenue, UpdateLaserDto dto, int userMatricule)
          {
              var laser = await _laserRepository.ObtenirParContenueAsync(contenue);
              if (laser == null)
                  return (false, "Laser introuvable.");

              string ancienContenu = laser.Contenue;
              laser.Contenue = dto.NouveauContenu;
              laser.Horaire = DateTime.Now;

              // 🔍 Log
              await _audit.LogChangesAsync(new AuditLog
              {
                  Action = "Modification Laser",
                  Entity = "Laser",
                  EntityId = laserId.ToString(),
                  ResumeModification = $"Contenu: {ancienContenu} → {dto.NouveauContenu}",
                  UserMatricule = userMatricule,
                  Horodatage = DateTime.Now
              });

              await _laserRepo.UpdateAsync(laser);

              return (true, "✅ Laser modifié.");
          }
      }*/
    }
}
