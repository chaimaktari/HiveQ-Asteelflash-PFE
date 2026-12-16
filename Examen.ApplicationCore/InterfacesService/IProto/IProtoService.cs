using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto;
using Examen.ApplicationCore.Domain.Entite;


namespace Asteel.ApplicationCore.Interfaces.IProto
{
    public interface IProtoService
    {
        void AjouterProto(AddProtoDto protoDto);
        Proto ObtenirProtoParRef(string refProduit);
        void MettreAJourProto(Proto proto);
        public List<Proto> ObtenirTousLesProtos();
        Task<bool> SupprimerProtoAsync(string refProduit);
        Task<ProtoDetailDto?> GetDetailProtoAsync(string refProduit);
        Task UpdateProtoAsync(string refProduit, UpdateProtoDto dto, int userMatricule);
        bool ValiderPrototype(string refProduit, bool reunion, string fichierPLM, string fichierPRG, string commentaire,
        int? derogationReference, string? derogationSujet, string? derogationFichierPath, int userMatricule, out string messageErreur);       
      Task<(bool success, string message)> MigrerVersPreserieAsync(string refProduit, int userMatricule);
        // a supr //   Task<bool> AffecterUtilisateursAsync(string refProduit, List<int> matricules);
        //a supr
         Task<bool> AffecterUtilisateursAsync(string refProduit, List<int> matricules, int matriculeAffecteur);
        Task<bool> AffecterUtilisateursAsync(string refProduit, List<int> matricules, int matriculeAffecteur, string? nomExterne);


        Task<User?> FindByNomPrenomAsync(string nomPrenom);
        Task<List<Proto>> ObtenirTousAvecStatutPour(int matriculeUser);
        Task<List<string>> ObtenirNomsExternesGlobauxAsync(string refProduit);



    }
}