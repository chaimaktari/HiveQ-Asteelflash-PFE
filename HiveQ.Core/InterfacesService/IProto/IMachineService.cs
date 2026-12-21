using HiveQ.Core.Record.Proto;
using HiveQ.Core.Record.Proto.Response;


namespace HiveQ.Core.Interfaces.IProto
{
    public interface IMachineService
    {
        public Task<(bool Success, string Message)> AjouterMachine(string refProduit, AddMachineDto dto, int userMatricule);

        Task<MachineDePoseResponse?> GetMachineDePoseAvecNomByRefAsync(string refProduit);
        Task<(bool success, bool complet)> EstCompletMachine(string refProduit);
    
}
}
