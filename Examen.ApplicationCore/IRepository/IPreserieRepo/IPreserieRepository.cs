using Asteel.ApplicationCore.Domain.Entite;


namespace Asteel.ApplicationCore.IRepository.IPreserieRepo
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
