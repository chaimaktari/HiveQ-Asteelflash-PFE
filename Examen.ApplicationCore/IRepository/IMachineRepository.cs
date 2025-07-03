using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto.Response;

namespace Asteel.ApplicationCore.IRepository
{
    public interface IMachineRepository
    {
        Task AjouterMachine(MachineDePose machine);
        Task SaveMachine();
        Task<List<MachineDePose>> GetAllMachineByRefProduit(string refProduit);
        Task<MachineDePoseResponse?> GetMachineDePoseAvecNomByRefAsync(string refProduit);
        Task<bool> EstCompletMachineDePoses(string refProduit);
    }
}
