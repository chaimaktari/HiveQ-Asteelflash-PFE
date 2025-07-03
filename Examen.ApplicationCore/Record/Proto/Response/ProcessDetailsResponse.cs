
namespace Asteel.ApplicationCore.Record.Proto.Response
{
    public class ProcessDetailsResponse
    {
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

    }

}
