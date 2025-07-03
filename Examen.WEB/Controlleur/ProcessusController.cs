using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto.Response;
using Asteel.ApplicationCore.Services.ProtoService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Examen.WEB.Controlleur
{
 
    [Route("api/proto/etapes")]
    [ApiController]
    public class ProcessusController : ControllerBase
    {
        private readonly IVppService _vppService;
        private readonly ILaserService _laserService;
        private readonly IDekService _dekService;
        private readonly ISpiService _spiService;
        private readonly IFaiService _faiService;
        private readonly IAoiService _aoiService;
        private readonly IFourService _fourService;
        private readonly IRxService _rxService;
        private readonly IMachineService _machineService;
        private readonly IVerificationCarteService _verificationCarteService;
        public ProcessusController(
            IVppService vppService,
            ILaserService laserService,
            IDekService dekService,
            ISpiService spiService,
            IFaiService faiService,
            IAoiService aoiService,
            IFourService fourService,
            IRxService rxService,
            IMachineService machineService,
            IVerificationCarteService verificationCarteService)
        {
            _vppService = vppService;
            _laserService = laserService;
            _dekService = dekService;
            _spiService = spiService;
            _faiService = faiService;
            _aoiService = aoiService;
            _fourService = fourService;
            _rxService = rxService;
            _machineService = machineService;
            _verificationCarteService = verificationCarteService;

        }
        /*
        [Authorize]
        [HttpGet("{refProduit}")]
        //pr verifier si les etapes sont terminer
        public async Task<IActionResult> GetEtapesParRefProduit(string refProduit)
        {
            var resultat = new Dictionary<string, object>
            {
               ["VPP"] = await _vppService.GetAllAvecNomAsync(refProduit),
                ["Laser"] = await _laserService.GetAllLaserByRefProduit(refProduit),
                ["DEK"] = await _dekService.GetDekByRefProduitAsync(refProduit),
                ["Four"] = await _fourService.GetFourAvecNomByRefAsync(refProduit),
                 ["SPI"] = await _spiService.EstCompletSpi(refProduit),
                  ["FAI"] = await _faiService.EstCompletFais(refProduit),
                  ["AOI"] = await _aoiService.EstCompletAoi(refProduit),
                  ["RX"] = await _rxService.EstCompletRx(refProduit)
            };

            return Ok(resultat);
        }
        */

        //pr get tt les etapes cms terminer


        /*
        [HttpGet("process/details/{refProduit}")]
        public async Task<IActionResult> GetProcessDetails(string refProduit)
        {
            var vpp = await _vppService.GetAllAvecNomAsync(refProduit);
            var laser = await _laserService.GetAllLaserByRefProduit(refProduit);
            var dek = await _dekService.GetDekAvecNomByRefAsync(refProduit);
            var spi = await _spiService.GetSpiAvecNomByRefAsync(refProduit);
            var machine = await _machineService.GetMachineDePoseAvecNomByRefAsync(refProduit);
            var four = await _fourService.GetFourAvecNomByRefAsync(refProduit);
            var fai = await _faiService.GetFaiFullByRefAsync(refProduit);
            var aoi = await _aoiService.GetAoiAvecNomByRefAsync(refProduit);
            var rx = await _rxService.GetRxAvecNomByRefAsync(refProduit);
            var verification = await _verificationCarteService.GetDetailsByRefProduitAsync(refProduit);
            var details = new
            {
                Vpp = vpp,
                Laser = laser,
                Dek = dek,
                Spi = spi,
                Machine = machine,
                Four = four,   
                Fai = fai,
                Aoi = aoi,
                Rx = rx,
                Verification = verification 
            };

            return Ok(details);
        }


        */
        [HttpGet("process/details/{refProduit}")]
        public async Task<IActionResult> GetProcessDetails(string refProduit)
        {

            var details = new ProcessDetailsResponse
            {
                Vpp = await _vppService.GetAllAvecNomAsync(refProduit),
                Laser = await _laserService.GetAllLaserByRefProduit(refProduit),
                Dek = await _dekService.GetDekAvecNomByRefAsync(refProduit),
                Spi = await _spiService.GetSpiAvecNomByRefAsync(refProduit),
                Machine = await _machineService.GetMachineDePoseAvecNomByRefAsync(refProduit),
                Four = await _fourService.GetFourAvecNomByRefAsync(refProduit),
                Fai = await _faiService.GetFaiFullByRefAsync(refProduit),
                Aoi = await _aoiService.GetAllAoiAvecNomByRefAsync(refProduit),
                Rx = await _rxService.GetAllRxAvecNomByRefAsync(refProduit),
                carte = await _verificationCarteService.GetDetailsByRefProduitAsync(refProduit),

            };

            return Ok(details);
        }








    }
}
