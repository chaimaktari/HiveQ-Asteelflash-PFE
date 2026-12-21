using HiveQ.Core.Domain.Entite;


namespace HiveQ.Core.IRepository.IPreserieRepo
{
    public interface IPreserieRepository

    {
        Task AjouterAsync(Preserie preserie);
        Task<bool> ExisteAsync(string refProduit);
        Task<Preserie?> GetByRefProduitAsync(string refProduit);
        Task<List<Preserie>> GetAllAsync();
        Task MettreAJourAsync(Preserie preserie);
        Task SupprimerAsync(Preserie preserie);
    }
    }
