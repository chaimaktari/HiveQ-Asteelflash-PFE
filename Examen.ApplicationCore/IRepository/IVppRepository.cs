using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto;

namespace Asteel.ApplicationCore.IRepository
{
    public interface IVppRepository
    {
        void Ajouter(Vpp vpp);
        Task SaveAsync();
        Task<Vpp?> GetByCodeArticleAndRefProduit(string codeArticle, string refProduit);
        Task<List<string>> GetAllCodeArticlesByRefAsync(string refProduit);
        Task<bool> ExisteAsync(string refProduit, string codeArticle);
        Task<Vpp?> ObtenirVppAsync(string refProduit, string codeArticle);
        Task<List<string>> GetCodesByRefProduitAsync(string refProduit);
        void Supprimer(Vpp vpp);
        Task<List<VppAvecNomDto>> GetAllWithUserAsync(string refProduit);



    }
}