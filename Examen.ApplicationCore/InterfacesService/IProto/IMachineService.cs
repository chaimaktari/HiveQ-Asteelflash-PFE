using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Record.Proto.Response;


namespace Asteel.ApplicationCore.Interfaces.IProto
{
    public interface IMachineService
    {
        public Task<(bool Success, string Message)> AjouterMachine(string refProduit, AddMachineDto dto, int userMatricule);

        Task<MachineDePoseResponse?> GetMachineDePoseAvecNomByRefAsync(string refProduit);
        Task<(bool success, bool complet)> EstCompletMachine(string refProduit);
    
}
}
