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
        private readonly IDerogationService _derogationService;
        private readonly IPdcaService _pdcaService;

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
            IVerificationCarteService verificationCarteService,
             IDerogationService derogationService,
              IPdcaService pdcaService
            )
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
            _derogationService = derogationService;
            _pdcaService = pdcaService;
        }
        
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
                Derogations = await _derogationService.ObtenirParRefProduitAsync(refProduit),
                Pdcas = await _pdcaService.GetPdcasGroupesParEtapeAsync(refProduit),

            };

            return Ok(details);
        }


    }
}
