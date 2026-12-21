using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Interfaces.IProto;
using HiveQ.Core.IRepository;
using HiveQ.Core.Record.Proto;
using HiveQ.Core.Record.Proto.Response;


namespace HiveQ.Core.Services.ProtoService
{
    public class SpiService : ISpiService
    {
        private readonly ISpiRepository _spiRepository;

        public SpiService(ISpiRepository spiRepository)
        {
            _spiRepository = spiRepository;
        }

        public async Task<(bool Success, string Message)> AjouterSpi(string refProduit, AddSpiDto dto, int userMatricule)
        {
            var spi = new SPI
            {
                RefProduit = refProduit,
                Etat_Carte = dto.Etat_Carte,
                Tracabilite = dto.Tracabilite,
                UserMatricule = userMatricule
            };

            await _spiRepository.AjouterSpi(spi);
            await _spiRepository.SaveSpi();

            return (true, "✅ SPI ajouté avec succès.");
        }
        //get detais spi par ref produit
        public async Task<SpiResponse?> GetSpiAvecNomByRefAsync(string refProduit)
        {
            return await _spiRepository.GetSpiAvecNomByRefAsync(refProduit);
        }
        public async Task<(bool success, bool complet)> EstCompletSpi(string refProduit)
        {
            try
            {
                var complet = await _spiRepository.EstCompletSpi(refProduit);
                return (true, complet);
            }
            catch
            {
                return (false, false);
            }

        }
    }

}
