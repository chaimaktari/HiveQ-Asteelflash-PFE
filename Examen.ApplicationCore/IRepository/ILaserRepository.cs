using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Asteel.ApplicationCore.Record.Serie.avis_de_modif;


namespace Asteel.ApplicationCore.IRepository
{
    public interface ILaserRepository
    {
        Task AjouterAsync(Laser laser);
        Task<Laser?> ObtenirParContenueAsync(string contenue);
        Task<bool> ExisteCodeArticleDansVppAsync(string contenu);
        Task SaveAsync();
        //hethom jdod
        Task<bool> ExisteContenue(string refProduit, string contenue);
        Task<List<string>> GetAllContenuesByRefProduit(string refProduit);
      
        //delete
        Task<Laser?> GetByContenuAndRefProduit(string contenue, string refProduit);
        void Supprimer(Laser laser);

        Task<List<Laser>> GetAllLaserWithUserByRefProduit(string refProduit);
        Task<bool> EstCompletLaser(string refProduit);

        Task UpdateAsync(Laser laser);
    
}
}
