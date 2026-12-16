using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Repository;
using Examen.ApplicationCore.Domain.Entite;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AsteelFlash _context;

        public UserRepository(AsteelFlash context)
        {
            _context = context;
        }

        public async Task<User?> GetByMatriculeAsync(int matricule)
        {
            return await _context.Set<User>().FirstOrDefaultAsync(u => u.Matricule == matricule);
        }

        public async Task AddAsync(User user)
        {
            await _context.Set<User>().AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByMatriculeAsync(int matricule)
        {
            return await _context.Set<User>().AnyAsync(u => u.Matricule == matricule);
        }

        public async Task UpdateAsync(User user)
        {
            _context.Set<User>().Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByRefreshTokenAsync(string refreshToken)
        {
            return await _context.Set<User>().FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
        }

        public async Task DeleteAsync(User user)
        {
            _context.Set<User>().Remove(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> FindByEmail(string email)
        {
            return await _context.Set<User>().FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task UpdateUser(User user)
        {
            _context.Users.Update(user);  
            await _context.SaveChangesAsync();  
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetUserByEmailAndMatriculeAsync(string email, int matricule)
        {
            return await _context.Set<User>().FirstOrDefaultAsync(u => u.Email == email && u.Matricule == matricule);
        }


        public async Task<User?> FindByToken(string token)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Token == token);
        }


        public async Task<List<User>> GetUsersByMatriculesAsync(List<int> matricules)
        {
            return await _context.Users
                .Where(u => matricules.Contains(u.Matricule))
                .ToListAsync();
        }
        public async Task<User?> FindByNomPrenomAsync(string nomPrenom)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => (u.Nom + " " + u.Prenom) == nomPrenom);
        }

        public async Task<List<User>> GetUsersByRole(string role)
        {
            return await _context.Users
                .Where(u => u.Role == role)
                .ToListAsync();
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<List<User>> GetIngenieursAsync()
        {
            return await _context.Users
                .Where(u => u.Role.Contains("ING"))
                .ToListAsync();
        }

        /*   public async Task<List<User>> GetUtilisateursAffectesAsync(string refProduit)
           {
               // 1) on récupère les users affectés
               var users = await _context.Protos
                   .Where(p => p.RefProduit == refProduit)
                   .SelectMany(p => p.UtilisateursAffectes) // <- c'est TA source de vérité pour "affectés"
                   .ToListAsync();

               if (users.Count == 0) return users;

               var matricules = users.Select(u => u.Matricule).ToList();

               var absences = await _context.Absences
                   .Where(a => a.RefProduit == refProduit && matricules.Contains(a.UserMatricule))
                   .GroupBy(a => a.UserMatricule)
                   .Select(g => g.OrderByDescending(a => a.Date).FirstOrDefault()) // le plus récent si plusieurs
                   .ToListAsync();

               var statutByUser = absences
                   .Where(a => a != null)
                   .ToDictionary(a => a!.UserMatricule, a => (StatutAffectation?)a!.Statut);

               foreach (var u in users)
                   u.StatutAffectationPourProto = statutByUser.TryGetValue(u.Matricule, out var st) ? st : null;

               return users;
           }
           */
        public async Task<List<User>> GetUtilisateursAffectesAsync(string refProduit)
        {
            var users = await _context.Protos
                .Where(p => p.RefProduit == refProduit)
                .SelectMany(p => p.UtilisateursAffectes)
                .ToListAsync();

            if (!users.Any())
                return users;

            var matricules = users.Select(u => u.Matricule).ToList();

            var absences = await _context.Absences
                .Where(a => a.RefProduit == refProduit && matricules.Contains(a.UserMatricule))
                .GroupBy(a => a.UserMatricule)
                .Select(g => g.OrderByDescending(a => a.Date).FirstOrDefault())
                .ToListAsync();

            var statutByUser = absences
                .Where(a => a != null)
                .ToDictionary(a => a!.UserMatricule, a => (StatutAffectation?)a!.Statut);

            var nomExterneByUser = absences
                .Where(a => a != null)
                .ToDictionary(a => a!.UserMatricule, a => a!.NomExterne);

            foreach (var user in users)
            {
                user.StatutAffectationPourProto = statutByUser.TryGetValue(user.Matricule, out var st) ? st : null;
                user.NomExterneAffectation = nomExterneByUser.TryGetValue(user.Matricule, out var nom) ? nom : null;
            }

            return users;
        }
  

        /*
         
         public async Task<List<(User user, StatutAffectation statut)>> GetUtilisateursAffectesAsync(string refProduit)
        {
         return await _context.Absences
        .Where(a => a.RefProduit == refProduit)
        .Include(a => a.User)
        .Select(a => new ValueTuple<User, StatutAffectation>(a.User!, a.Statut))
        .ToListAsync();
        } 

         */

        public async Task AjouterAsync(Absence absence)
        {
            await _context.Absences.AddAsync(absence);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
        //pr accp ou ref du affectation
     
        public async Task<Absence?> GetAbsenceAsync(string refProduit, int matricule)
        {
            return await _context.Absences
                .Include(a => a.User)
                .FirstOrDefaultAsync(a =>
                    a.RefProduit == refProduit && a.UserMatricule == matricule);
        }

        public async Task<List<Absence>> GetAbsencesParUserAsync(int matriculeUser)
        {
            return await _context.Absences
                .Where(a => a.UserMatricule == matriculeUser)
                .ToListAsync();
        }

        public async Task MettreAJourAbsenceAsync(Absence absence)
        {
            _context.Absences.Update(absence);
            await _context.SaveChangesAsync();
        }

         public async Task<string?> GetNomByMatriculeAsync(int matricule)
        {
            var user = await _context.Users
                .Where(u => u.Matricule == matricule)
                .Select(u => new { u.Nom, u.Prenom })
                .FirstOrDefaultAsync();

            return user != null ? $"{user.Nom} {user.Prenom}" : null;
        }

        public async Task<List<Absence>> GetAbsencesByRefProduitAndMatriculesAsync(string refProduit, List<int> matricules)
        {
            if (string.IsNullOrWhiteSpace(refProduit) || matricules == null || matricules.Count == 0)
                return new List<Absence>();

            return await _context.Absences
                .Where(a => a.RefProduit == refProduit && matricules.Contains(a.UserMatricule))
                .ToListAsync();
        }



        public async Task<List<string>> GetNomsExternesParRefProduitAsync(string refProduit)
        {
            if (string.IsNullOrWhiteSpace(refProduit))
                return new List<string>();

            return await _context.Absences
                .Where(a => a.RefProduit == refProduit && !string.IsNullOrEmpty(a.NomExterne))
                .Select(a => a.NomExterne.Trim())
                .Distinct()
                .ToListAsync();
        }



    }

}

