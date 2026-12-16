using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IAuthentication;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Repository;

public class PdcaService : IPdcaService
{
    private readonly IPdcaRepository _pdcaRepo;
    private readonly IUserRepository _userRepo;
    private readonly IEmailSender _emailSender;



    public PdcaService(IPdcaRepository pdcaRepo, IUserRepository userRepo, IEmailSender emailSender) 
    {
        _pdcaRepo = pdcaRepo;
        _userRepo = userRepo;
        _emailSender = emailSender;
    }
    //pr changer etat pdca
    public async Task<bool> ModifierEtatResolutionAsync(int id, bool estResolue)
    {
        var pdca = await _pdcaRepo.GetByIdAsync(id);
        if (pdca == null) return false;

        pdca.EstResolue = estResolue;
        await _pdcaRepo.UpdatePdcaAsync(pdca);
        return true;
    }
    public async Task<Pdca?> GetByIdAsync(int id)
    {
        return await _pdcaRepo.GetByIdAsync(id);
    }

    //

    public async Task AjouterPdcaAsync(AddPdcaDto dto, int userMatricule)
    {
        var pdca = new Pdca
        {
            RefProduit = dto.RefProduit,
            Probleme = dto.Probleme,
            Action = dto.Action,
            DateDeclaration = DateTime.UtcNow,
            Delais = dto.Delais,
            Cause= dto.Cause,
            EstResolue = false,
            ResponsablesNoms = string.Join(",", dto.ResponsablesNoms),
            Etape = dto.Etape,
            UserMatricule = userMatricule
        };

        await _pdcaRepo.AjouterPdcaAsync(pdca);
    }
    
    public async Task<List<PdcaGroupByEtapeDto>> GetPdcasGroupesParEtapeAsync(string refProduit)
    {
        var pdcas = await _pdcaRepo.GetPdcasByRefProduitAsync(refProduit);
        var userMatricules = pdcas.Select(p => p.UserMatricule).Distinct().ToList();
        var users = await _userRepo.GetUsersByMatriculesAsync(userMatricules);

        var grouped = pdcas
            .GroupBy(p => p.Etape)
            .Select(g => new PdcaGroupByEtapeDto(
                Etape: g.Key,
                Pdcas: g.Select(p => new PdcaDto(
                    Id: p.Id,
                    Probleme: p.Probleme,
                    Action: p.Action,
                    Delais: p.Delais,
                   Cause:p.Cause,
                    EstResolue: p.EstResolue,
                      ResponsablesNom: p.ResponsablesNoms,
                    NomPilote: users.FirstOrDefault(u => u.Matricule == p.UserMatricule) is var user && user != null
                        ? $"{user.Nom} {user.Prenom}"
                        : "Inconnu"
                )).ToList()
            ))
            .ToList();

        return grouped;
    }

    public async Task<List<Pdca>> GetPdcasEnRetardAsync()
    {
        return await _pdcaRepo.GetPdcasEnRetardAsync();
    }

    public async Task<bool> UpdatePdcaAsync(int id, UpdatePdcaDto dto)
    {
        var pdca = await _pdcaRepo.GetByIdAsync(id);
        if (pdca == null)
            return false;

        pdca.Probleme = dto.Probleme;
        pdca.Action = dto.Action;
        pdca.Delais = dto.Delais;
        pdca.EstResolue = dto.EstResolue;
        pdca.ResponsablesNoms = string.Join(",", dto.ResponsablesNoms);

        await _pdcaRepo.UpdatePdcaAsync(pdca);
        return true;
    }

    public async Task<bool> DeletePdcaAsync(int id)
    {
        var pdca = await _pdcaRepo.GetByIdAsync(id);
        if (pdca == null)
            return false;

        await _pdcaRepo.DeletePdcaAsync(pdca);
        return true;
    }
    public async Task EnvoyerAlertesPdcasAsync()
    {
        var aujourdHui = DateTime.Today;
        var pdcas = await _pdcaRepo.GetAllAsync();

        foreach (var pdca in pdcas)
        {
            if (!pdca.EstResolue && pdca.Delais.Date == aujourdHui)
            {
                var responsables = pdca.ResponsablesNoms.Split(',')
                                    .Select(r => r.Trim())
                                    .Where(r => !string.IsNullOrEmpty(r))
                                    .ToList();

                foreach (var responsableNom in responsables)
                {
                    var user = await _userRepo.FindByNomPrenomAsync(responsableNom);

                    if (user != null)
                    {
                        await _emailSender.SendRemindPdca(new RemindPdcaMessage
                        {
                            To = new List<string> { user.Email },
                            RefProduit = pdca.RefProduit,
                            Probleme = pdca.Probleme,
                            Delais = pdca.Delais,
                            NomResponsable = user.Nom + " " + user.Prenom
                        });
                    }
                }
            }

        } }  
        

        public async Task<int> CountByRefProduitAsync(string refProduit)
        {
            return await _pdcaRepo.CountByRefProduitAsync(refProduit);
        }
    public async Task<int> CountByRefProduitAndEtapeAsync(string refProduit, string etape)
    {
        return await _pdcaRepo.CountByRefProduitAndEtapeAsync(refProduit, etape);
    }


}
