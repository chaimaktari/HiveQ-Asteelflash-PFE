using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Interfaces.IProto;
using HiveQ.Core.IRepository;
using HiveQ.Core.Record.Proto;
using HiveQ.Core.Record.Proto.Response;



    namespace HiveQ.Core.Services.ProtoService
    {
    public class DekService : IDekService
    {
        private readonly IDekRepository _dekRepository;

        public DekService(IDekRepository dekRepository)
        {
            _dekRepository = dekRepository;
        }

        public async Task<(bool Success, string Message)> AjouterDekAsync(string refProduit, AddDekDto dto, int userMatricule)
        {
            var dek = new Dek
            {
                RefProduit = refProduit,
                UserMatricule = userMatricule,
                Caisson = dto.Caisson,
                RefCreme = dto.RefCreme,
                Pouchoir = dto.Pouchoir,
                Force_racle_avant = dto.Force_racle_avant,
                Force_racle_arriere = dto.Force_racle_arriere,
                Vitesse_racle_avant = dto.Vitesse_racle_avant,
                Vitesse_racle_arrier = dto.Vitesse_racle_arrier,
                Vitesse_demoulage = dto.Vitesse_demoulage
            };

            await _dekRepository.AjouterDekAsync(dek);
            return (true, "✅ Enregistrement DEK ajouté avec succès.");
        }


        public async Task<(bool Success, string Message)> SupprimerDekAsync(string refProduit)
        {
            var dek = await _dekRepository.GetByRefProduitAsync(refProduit);
            if (dek == null)
                return (false, "❌ Aucun enregistrement DEK trouvé pour cette référence.");

            await _dekRepository.SupprimerAsync(dek);
            return (true, "✅ DEK supprimé avec succès.");
        }

        public async Task<Dek?> GetDekByRefProduitAsync(string refProduit)
        {
            return await _dekRepository.GetByRefProduitAsync(refProduit);
        }
        //par ref
        public async Task<DekResponse?> GetDekAvecNomByRefAsync(string refProduit)
        {
            return await _dekRepository.GetDekAvecNomByRefAsync(refProduit);
        }


        public async Task<(bool success, bool complet)> EstCompletDek(string refProduit)
        {
            try
            {
                var complet = await _dekRepository.EstCompletDek(refProduit);
                return (true, complet);
            }
            catch
            {
                return (false, false);
            }
        }


    }

}