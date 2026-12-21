using HiveQ.Core.Interfaces.IProto;
using HiveQ.Core.IRepository;

namespace HiveQ.Core.Services.ProtoService
{
    public class EtapeSuivanteService : IEtapeSuivanteService
    {
        private readonly IVppService _vppService;
        private readonly ILaserService _laserService;

        public EtapeSuivanteService(IVppService vppService, ILaserService laserService)
        {
            _vppService = vppService;
            _laserService = laserService;
        }


        public async Task<string> GetEtapeManquante(string refProduit)
        {
            var (okVpp, vppComplet) = await _vppService.EstComplet(refProduit);
            if (!okVpp || !vppComplet)
                return "Vpp";

            var (okLaser, laserComplet) = await _laserService.EstCompletLaser(refProduit);
            if (!okLaser || !laserComplet)
                return "Laser";

            return "Dek"; // par défaut si tout est ok
        
        }
    }
}

