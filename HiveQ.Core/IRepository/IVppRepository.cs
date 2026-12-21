using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto;

namespace HiveQ.Core.IRepository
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