using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Record.Proto.Response;


namespace Asteel.ApplicationCore.Services.ProtoService
{
    public class MachineService : IMachineService

    {
        private readonly IMachineRepository _machineRepo;

        public MachineService(IMachineRepository machineRepo)
        {
            _machineRepo = machineRepo;
        }
        public async Task<(bool Success, string Message)> AjouterMachine(string refProduit, AddMachineDto dto, int userMatricule)
        {
            var machine = new MachineDePose
            {
                RefProduit = refProduit,
                Tracabilite = dto.Tracabilite,
                UserMatricule = userMatricule
            };
            await _machineRepo.AjouterMachine(machine);
            await _machineRepo.SaveMachine();

            return (true, "✅ Machine ajouté avec succès.");
    }

        public async Task<MachineDePoseResponse?> GetMachineDePoseAvecNomByRefAsync(string refProduit)
        {
            return await _machineRepo.GetMachineDePoseAvecNomByRefAsync(refProduit);
        }


        public async Task<(bool success, bool complet)> EstCompletMachine(string refProduit)
        {
            try
            {
                var complet = await _machineRepo.EstCompletMachineDePoses(refProduit);
                return (true, complet);
            }
            catch
            {
                return (false, false);
            }
        }
    }
}