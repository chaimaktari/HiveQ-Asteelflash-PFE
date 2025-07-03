using Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Asteel.ApplicationCore.Record.Serie.historique;
using Microsoft.EntityFrameworkCore;


namespace Examen.Infrastructure.Repository.RepoSerie.Cahier_de_Passasion
{
    public class SuiviParReferenceRepository : ISuiviParReferenceRepository
    {
        private readonly AsteelFlash _context;

        public SuiviParReferenceRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task AddAsync(SuiviParReference suivi)
        {
            _context.SuivisParReference.Add(suivi);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.SuivisParReference.FindAsync(id);
            if (entity != null)
            {
                _context.SuivisParReference.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<SuiviParReference>> GetAllAsync()
        {
            return await _context.SuivisParReference.ToListAsync();
        }

        public async Task<SuiviParReference?> GetByIdAsync(int id)
        {
            return await _context.SuivisParReference.FindAsync(id);
        }

        public async Task<SuiviParReference?> GetByReferanceCartesAsync(string referanceCartes)
        {
            return await _context.SuivisParReference
                .FirstOrDefaultAsync(s => s.ReferanceCartes == referanceCartes);
        }

        public async Task UpdateAsync(SuiviParReference suivi)
        {
            _context.SuivisParReference.Update(suivi);
            await _context.SaveChangesAsync();
        }

        //pr  tqp
        public async Task<List<SuiviParReference>> ObtenirTousPourUtilisateurAsync(int Matricule)
        {
            return await _context.SuivisParReference
                .Where(x => x.Matricule == Matricule)
                .ToListAsync();
        }
        //pr historique
        public async Task<List<SuiviReferenceWithUserDto>> GetAllByReferenceWithUserNamesAsync(string reference)
        {
            return await _context.SuivisParReference
                .Where(s => s.ReferanceCartes == reference)
                .Include(s => s.User)
                .Include(s => s.DefautsDetectes)
                .OrderByDescending(s => s.DateImport)
                .Select(s => new SuiviReferenceWithUserDto
                {
                    Id = s.Id,
                    ReferanceCartes = s.ReferanceCartes,
                    DateImport = s.DateImport,
                    Matricule = s.Matricule, // Correction du nom
                    NomComplet = s.User != null ? s.User.Nom + " " + s.User.Prenom : string.Empty,
                    HeureDebut = s.HeureDebut,
                    HeureFin = s.HeureFin,
                    ligne = s.ligne, // Correction du nom
                    Defauts = s.DefautsDetectes.Select(d => new DefautDetecteDto
                    {
                        Id = d.Id,
                        ReferanceCartes = d.ReferanceCartes,
                        RefComposant = d.RefComposant,
                        Typologie = d.Typologie,
                        Quantite = d.Quantite,
                        HeureDetection = d.HeureDetection,
                        PartNumber = d.PartNumber,
                        NumIntervention = d.NumIntervention,
                        ActionPilote = d.ActionPilote,
                        Commentaire = d.Commentaire
                    }).ToList()
                })
                .ToListAsync();
        }


        public async Task<List<SuiviReferenceWithUserDto>> GetAllRefAsync()
        {
            return await _context.SuivisParReference
                .Include(s => s.User)
                .Include(s => s.DefautsDetectes)
                .OrderByDescending(s => s.DateImport)
                .Select(s => new SuiviReferenceWithUserDto
                {
                    Id = s.Id,
                    ReferanceCartes = s.ReferanceCartes,
                    DateImport = s.DateImport,
                    Matricule = s.Matricule,
                    NomComplet = s.User.Nom + " " + s.User.Prenom,
                    HeureDebut = s.HeureDebut,
                    HeureFin = s.HeureFin,
                    ligne = s.ligne,
                    PPM=s.PPM,
                    PPM_Composant=s.PPM_Composant,
                    FPY = s.FPY,
                     
                    Defauts = s.DefautsDetectes.Select(d => new DefautDetecteDto
                    {
                        Id = d.Id,
                        ReferanceCartes = d.ReferanceCartes,
                        RefComposant = d.RefComposant,
                        Typologie = d.Typologie,
                        Quantite = d.Quantite,
                        HeureDetection = d.HeureDetection,
                        PartNumber = d.PartNumber,
                        NumIntervention = d.NumIntervention,
                        ActionPilote = d.ActionPilote,
                        Commentaire = d.Commentaire
                    }).ToList()
                })
                .ToListAsync();
        }


    }

}
