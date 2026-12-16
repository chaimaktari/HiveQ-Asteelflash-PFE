using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Derogation;
using Asteel.ApplicationCore.Repository;

namespace Asteel.ApplicationCore.Services.ProtoService
{
        public class DerogationService : IDerogationService
        {
            private readonly IDerogationRepository _derogationRepository;
            private readonly IUserRepository _userRepository;

            public DerogationService(IDerogationRepository derogationRepository, IUserRepository userRepository)
            {
                _derogationRepository = derogationRepository;
                _userRepository = userRepository;
            }
     
        public async Task<bool> AjouterDerogationAsync(int userMatricule, AddDerogationDto dto)
            {
                if (string.IsNullOrWhiteSpace(dto.RefProduit) ||
                    dto.DerogationReference == null ||
                    string.IsNullOrWhiteSpace(dto.DerogationSujet) ||
                    string.IsNullOrWhiteSpace(dto.Etape))
                    return false;

                var user = await _userRepository.GetByMatriculeAsync(userMatricule);
                if (user == null)
                    return false;

                var derogation = new Derogation
                {
                    DerogationReference = dto.DerogationReference.Value,
                    DerogationSujet = dto.DerogationSujet!,
                    DerogationFichierPath = dto.DerogationFichierPath ?? string.Empty,
                    RefProduit = dto.RefProduit,
                    Etape = dto.Etape,
                    DateDerogation = DateTime.UtcNow,
                    UserMatricule = userMatricule,
                    User = user
                };

                await _derogationRepository.AjouterAsync(derogation);
                return true;
            }
        public async Task<bool> MettreAJourDerogationAsync(int derogationReference, UpdateDerogationDto dto)
        {
            var derogation = await _derogationRepository.ObtenirParIdAsync(derogationReference);
            if (derogation == null)
                return false;

            derogation.DerogationSujet = dto.DerogationSujet ?? derogation.DerogationSujet;
            derogation.DerogationFichierPath = dto.DerogationFichierPath ?? derogation.DerogationFichierPath;
            derogation.Etape = dto.Etape ?? derogation.Etape;
            derogation.DateDerogation = DateTime.UtcNow;

            await _derogationRepository.MettreAJourAsync(derogation);
            return true;
        }


        public async Task<bool> SupprimerDerogationAsync(int DerogationReference)
        {
            var derogation = await _derogationRepository.ObtenirParIdAsync(DerogationReference);
            if (derogation == null)
                return false;

            await _derogationRepository.SupprimerAsync(DerogationReference);
            return true;
        }
        public async Task<List<Derogation>> ObtenirParRefAsync(string refProduit)
        {
            return await _derogationRepository.ObtenirParRefAsync(refProduit);
        }


        public async Task<List<Derogation>> ObtenirParRefProduitAsync(string refProduit)
        {
            return await _derogationRepository.ObtenirParRefProduitAsync(refProduit);
        }

        public async Task<List<Derogation>> ObtenirParEtapeAsync(string refProduit, string etape)
        {
            return await _derogationRepository.ObtenirParEtapeAsync(refProduit, etape);
        }

        public async Task<Derogation?> ObtenirParIdAsync(int DerogationReference)
        {
            return await _derogationRepository.ObtenirParIdAsync(DerogationReference);
        }



    }
    }

