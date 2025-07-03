using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces;
using Asteel.ApplicationCore.IRepository.IPreserieRepo;
using Asteel.ApplicationCore.Record.Proto.Response;


namespace Asteel.ApplicationCore.Services.ProtoService
{
    public class VerificationCarteService : IVerificationCarteService
    {
        private readonly IVerificationCarteRepository _repository;

        public VerificationCarteService(IVerificationCarteRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> AddVerificationAsync(string imageBase64, int userMatricule, string refProduit)
        {
            if (string.IsNullOrWhiteSpace(imageBase64) || string.IsNullOrWhiteSpace(refProduit))
                return false;

            var verification = new VerificationCarte
            {
                ImageBase64 = imageBase64,
                UserMatricule = userMatricule,
                RefProduit = refProduit,
                DateImage = DateTime.UtcNow
            };

            await _repository.AddAsync(verification);
            return true;
        }




        public async Task<List<VerificationCarteResponse>> GetDetailsByRefProduitAsync(string refProduit)
        {
            return await _repository.GetDetailsByRefProduitAsync(refProduit);
        }
    }
}
