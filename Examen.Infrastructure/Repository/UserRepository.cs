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
            _context.Users.Update(user);  // Mettre à jour l'entité User
            await _context.SaveChangesAsync();  // Sauvegarder les changements dans la base de données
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
                .Where(u => u.Role.Contains("ING")) // ou == "ING_QUALITE", "ING_PROD" 
                .ToListAsync();
        }

        public async Task<List<User>> GetUtilisateursAffectesAsync(string refProduit)
        {
            var proto = await _context.Protos
                .Include(p => p.UtilisateursAffectes)
                .FirstOrDefaultAsync(p => p.RefProduit == refProduit);

            return proto?.UtilisateursAffectes.ToList() ?? new List<User>();
        }

        public async Task AjouterAsync(Absence absence)
        {
            await _context.Absences.AddAsync(absence);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
      
}

    }

