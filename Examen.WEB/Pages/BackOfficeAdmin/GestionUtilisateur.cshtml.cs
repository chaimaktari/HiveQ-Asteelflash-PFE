using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Examen.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IAuthentication;

namespace Examen.WEB.Pages.BackOfficeAdmin
{
    [Authorize(Roles = "ING_QUALITE")]
    public class GestionUtilisateurModel : PageModel
    {
        private readonly IUserService _userService;

        public GestionUtilisateurModel(IUserService userService)
        {
            _userService = userService;
        }

        public List<User> Utilisateurs { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(string searchTerm)
        {
            var liste = await _userService.GetAllUsersAsync();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var lower = searchTerm.Trim().ToLower();
                liste = liste.Where(u =>
                    (!string.IsNullOrEmpty(u.Nom) && u.Nom.ToLower().Contains(lower)) ||
                    (!string.IsNullOrEmpty(u.Prenom) && u.Prenom.ToLower().Contains(lower)) ||
                    (!string.IsNullOrEmpty(u.Email) && u.Email.ToLower().Contains(lower)) ||
                    (!string.IsNullOrEmpty(u.Role) && u.Role.ToLower().Contains(lower))
                ).ToList();
            }

            Utilisateurs = liste;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Page();
            }

            return Page();
        }
/*
        public async Task<IActionResult> OnGetRechercheAsync(string searchTerm)
        {
            var users = await _userService.GetAllUsersAsync();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                users = users
                    .Where(u =>
                        u.Nom.ToLower().Contains(searchTerm) ||
                        u.Prenom.ToLower().Contains(searchTerm) ||
                        u.Role.ToLower().Contains(searchTerm))
                    .ToList();
            }

            // 🔁 Retourne uniquement le <tbody> mis à jour
            var html = string.Join("", users.Select(user => $@"
                <tr>
                    <td>{user.Matricule}</td>
                    <td>{user.Nom}</td>
                    <td>{user.Prenom}</td>
                    <td>{user.Email}</td>
                    <td>{user.Role}</td>
                    <td>
                        <button class='btn btn-edit' onclick=""ouvrirPopupModification('{user.Matricule}', '{user.Nom}', '{user.Prenom}', '{user.Role}')"">✏ Modifier</button>
                        <button class='btn btn-delete' onclick=""confirmerSuppression('{user.Matricule}')"">🗑 Supprimer</button>
                    </td>
                </tr>
            "));

            return Content($@"
                <table>
                    <thead>
                        <tr>
                            <th>Matricule</th>
                            <th>Nom</th>
                            <th>Prénom</th>
                            <th>Email</th>
                            <th>Rôle</th>
                            <th>Actions</th>
                        </tr>
                    </thead>
                    <tbody>{html}</tbody>
                </table>", "text/html");
        }
*/
    }
}
