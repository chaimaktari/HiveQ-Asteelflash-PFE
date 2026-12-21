

namespace HiveQ.Core.Record.AuthentificationRecord
{
    //pr la partie frontoffice bch narfo chkoun connecter 
    public record UserInfoResponseDTO(

        int Matricule,
        string Email,
        string Nom,
        string Prenom,
        string Role
    );

}
