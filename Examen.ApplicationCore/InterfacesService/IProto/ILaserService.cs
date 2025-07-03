using Asteel.ApplicationCore.Record.Proto;

namespace Asteel.ApplicationCore.Interfaces.IProto
{
    public interface ILaserService
    {
        Task<(bool Success, string Message)> AjouterLaser(string refProduit, string contenue, int userMatricule, string? imageBase64);
        Task<(bool success, bool complet)> EstCompletLaser(string refProduit);
        Task<(bool Success, string Message)> SupprimerContenueLaser(string refProduit, string contenue);
        Task<(bool Success, string Message)> VerifierContenuLaserAsync(string refProduit, string contenue);
        Task<List<LaserWithUserDto>> GetAllLaserByRefProduit(string refProduit);
    }



}
