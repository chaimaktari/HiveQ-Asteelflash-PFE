using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Record.Proto.Response;
using Microsoft.EntityFrameworkCore;

namespace Asteel.ApplicationCore.Services.ProtoService
{
    public class RxService : IRxService
    {
        private readonly IRxRepository _rxRepository;

        public RxService(IRxRepository rxRepository)
        {
            _rxRepository = rxRepository;

        }

        public async Task<List<RxResponse>> GetAllRxAvecNomByRefAsync(string refProduit)
        {
            return await _rxRepository.GetAllRxAvecNomByRefAsync(refProduit);
        }


        public async Task<(bool success, bool complet)> EstCompletRx(string refProduit)
        {
            try
            {
                var complet = await _rxRepository.EstCompletRx(refProduit);
                return (true, complet);
            }
            catch
            {
                return (false, false);
            }
        }
        public async Task<bool> AddRxAsync(AddRxDto dto, int userMatricule, string refProduit)
        {
            // Si l’état de la carte est ❌ (false), on doit obligatoirement avoir au moins un défaut
            if (!dto.Etat && (dto.Defauts == null || !dto.Defauts.Any()))
                return false;
            var rx = new Rx
            {
                Etat = dto.Etat,
                RefProduit = refProduit,
                UserMatricule = userMatricule,
                DateRx = DateTime.UtcNow,
                Defauts = dto.Etat ? null : dto.Defauts // ajouter uniquement si Etat = false
            };
            await _rxRepository.AddRxAsync(rx);
            return true;
        }
    }
}