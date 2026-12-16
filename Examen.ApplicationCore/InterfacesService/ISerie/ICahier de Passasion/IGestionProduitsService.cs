using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using System;


namespace Asteel.ApplicationCore.InterfacesService.ISerie.ICahier_de_Passasion
{
    public interface IGestionProduitsService
    {
        Task AjouterAvecReferencesAsync(AddProduitDto dto);
        Task<IEnumerable<GestionProduits>> GetAllAsync();
        Task<GestionProduits?> GetByIdAsync(int id);
        Task SupprimerAsync(int id);
        Task MettreAJourAsync(int id, AddProduitDto dto);
        Task<IEnumerable<ReferenceDto>> GetReferencesByReferanceCartesAsync(string referanceCartes);
        Task AjouterReferencesAsync(string referanceCartes, List<ReferenceDto> dtos);
        Task AjouterPlusieursProduitsAsync(List<AddMultipleReferencesDto> produits);
        Task<List<GestionProduitsDto>> GetAllAvecReferencesAsync();
        Task SupprimerReferenceAsync(string referanceCartes, string? refName, string? partNumber);
        Task<bool> SupprimerCarteAsync(string referanceCartes);



    }


}
