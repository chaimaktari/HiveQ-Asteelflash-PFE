using Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Record.Serie.historique;
using Microsoft.EntityFrameworkCore;
using System.Globalization;


namespace Examen.Infrastructure.Repository.RepoSerie.Cahier_de_Passasion
{
    public class SuiviParReferenceRepository : ISuiviParReferenceRepository
    {
        private readonly AsteelFlash _context;

        public SuiviParReferenceRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task SupprimerParIdsAsync(List<int> ids)
        {
            var lignes = await _context.SuivisParReference
                .Where(s => ids.Contains(s.Id))
                .ToListAsync();

            if (lignes.Any())
            {
                _context.SuivisParReference.RemoveRange(lignes);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<List<SuiviParReference>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.SuivisParReference
                .Where(s => s.DateImport >= dateDebut &&
                            s.DateImport < dateFin &&
                            s.HeureDebut != null &&
                            s.HeureFin != null)
                .OrderBy(s => s.ligne)
                .ThenBy(s => s.HeureDebut)
                .ToListAsync();
        }
         public async Task<bool> ExisteDoublonDansLigneAsync(string refCarte, string ligne, TimeSpan heureDebut, TimeSpan heureFin, int idIgnore)
          {
              var tous = await GetAllAsync();
              return tous.Any(x =>
                  x.ReferanceCartes == refCarte &&
                  x.ligne == ligne &&
                  x.Id != idIgnore &&
                  x.HeureDebut == heureDebut &&
                  x.HeureFin == heureFin
              );
          }
    
        //suprr
        /* public async Task<bool> ExisteDoublonDansLigneAsync(string refCarte, string ligne, TimeSpan heureDebut, TimeSpan heureFin, int idIgnore)
         {
             var tous = await GetAllAsync();

             // On cherche les enregistrements de la même ligne, même ref, autre que l'élément actuel
             var doublons = tous.Where(x =>
                 x.ReferanceCartes == refCarte &&
                 x.ligne == ligne &&
                 x.Id != idIgnore
             );

             foreach (var d in doublons)
             {
                 // Si l'heure actuelle et l'heure existante sont dans la même heure (ex: entre 06h00 et 06h59)
                 var heureDebutNouvelle = heureDebut.Hours;
                 var heureDebutExistante = d.HeureDebut.Hours;

                 if (heureDebutNouvelle == heureDebutExistante)
                 {
                     return true; // ❌ même heure → interdit
                 }
             }

             return false;
         }
        */
        public async Task<SuiviParReference?> GetByRefAndLigneAsync(string refCarte, string ligne)
        {
            return await _context.SuivisParReference
                .FirstOrDefaultAsync(s => s.ReferanceCartes == refCarte && s.ligne == ligne);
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
        public async Task<List<SuiviParReference>> GetByLigneAndDateAsync(string ligne, DateTime dateDebut, DateTime dateFin)
        {
            return await _context.SuivisParReference
                .Where(s => s.ligne == ligne &&
                           s.DateImport >= dateDebut &&
                           s.DateImport < dateFin &&
                           s.HeureDebut != null &&
                           s.HeureFin != null)
                .OrderBy(s => s.HeureDebut)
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
                    Matricule = s.Matricule, 
                    NomComplet = s.User != null ? s.User.Nom + " " + s.User.Prenom : string.Empty,
                    HeureDebut = s.HeureDebut,
                    HeureFin = s.HeureFin,
                    ligne = s.ligne, 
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
                        Commentaire = d.Commentaire,
                        ImageBase64 = d.ImageBase64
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
                        Commentaire = d.Commentaire,
                        ImageBase64 = d.ImageBase64
                    }).ToList()
                })
                .ToListAsync();
        }




    }

}
