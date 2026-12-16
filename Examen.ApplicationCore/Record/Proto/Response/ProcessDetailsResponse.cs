using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Derogation;
namespace Asteel.ApplicationCore.Record.Proto.Response
{
    public class ProcessDetailsResponse
    {//pr BO tt les details du proto
        public List<VppAvecNomDto> Vpp { get; set; } = new();
        public List<LaserWithUserDto> Laser { get; set; } = new();
        public List<AoiResponse> Aoi { get; set; } = new();
        public List<FaiFullResponse> Fai { get; set; } = new();
        public DekResponse? Dek { get; set; }
        public SpiResponse? Spi { get; set; }
        public MachineDePoseResponse? Machine { get; set; }
        public FourResponse? Four { get; set; }
        public List<RxResponse> Rx { get; set; } = new(); 
        public List<VerificationCarteResponse>? carte { get; set; } = new();
        public List<Asteel.ApplicationCore.Domain.Entite.Derogation> Derogations { get; set; } = new();
        public List<PdcaGroupByEtapeDto> Pdcas { get; set; } = new();
        public List<Pdca> Pdca { get; set; } = new();
    }

}
