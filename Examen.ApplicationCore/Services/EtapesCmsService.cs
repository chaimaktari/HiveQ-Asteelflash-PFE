using Asteel.ApplicationCore.Interfaces;
using Asteel.ApplicationCore.Interfaces.IProto;
using System;

namespace Asteel.ApplicationCore.Services
{
    public class EtapesCmsService : IEtapesCmsService
    {
        private readonly IVppService _vppService;
        private readonly ILaserService _laserService;
        private readonly IDekService _dekService;
        private readonly ISpiService _spiService;
        private readonly IMachineService _machineService;
        private readonly IAoiService _aoiService;
        private readonly IFaiService _faiService;

        // Propriété accessible après appel
        public List<string> EtapesManquantes { get; private set; } = new();

        public EtapesCmsService(
            IVppService vppService,
            ILaserService laserService,
            IDekService dekService,
            ISpiService spiService,
            IMachineService machineService,
            IAoiService aoiService,
            IFaiService faiService)
        {
            _vppService = vppService;
            _laserService = laserService;
            _dekService = dekService;
            _spiService = spiService;
            _machineService = machineService;
            _aoiService = aoiService;
            _faiService = faiService;
        }

        public async Task<(bool success, bool complet)> EstCompletPourPreserieAsync(string refProduit)
        {
            EtapesManquantes = new List<string>();

            var vpp = await _vppService.EstComplet(refProduit);
            var laser = await _laserService.EstCompletLaser(refProduit);
            var dek = await _dekService.EstCompletDek(refProduit);
            var spi = await _spiService.EstCompletSpi(refProduit);
            var machine = await _machineService.EstCompletMachine(refProduit);
            var aoi = await _aoiService.EstCompletAoi(refProduit);
            var fai = await _faiService.EstCompletFais(refProduit);

            // Vérification des erreurs techniques
            if (!vpp.success || !laser.success || !dek.success || !spi.success ||
                !machine.success || !aoi.success || !fai.success)
            {
                return (false, false);
            }

            // Construire la liste des étapes manquantes
            if (!vpp.complet) EtapesManquantes.Add("VPP");
            if (!laser.complet) EtapesManquantes.Add("Laser");
            if (!dek.complet) EtapesManquantes.Add("DEK");
            if (!spi.complet) EtapesManquantes.Add("SPI");
            if (!machine.complet) EtapesManquantes.Add("Machine");
            if (!aoi.complet) EtapesManquantes.Add("AOI");
            if (!fai.complet) EtapesManquantes.Add("FAI");

            bool isComplet = EtapesManquantes.Count == 0;

            return (true, isComplet);
        }


    }
}
