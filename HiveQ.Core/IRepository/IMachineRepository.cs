using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto.Response;

namespace HiveQ.Core.IRepository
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
