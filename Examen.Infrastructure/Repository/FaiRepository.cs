using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto.Response;
using Examen.Infrastructure;
using Microsoft.EntityFrameworkCore;

public class FaiRepository : IFaiRepository
{
    private readonly AsteelFlash _context;

    public FaiRepository(AsteelFlash context)
    {
        _context = context;
    }

    public async Task AjouterFaiAsync(Fai fai)
    {
        _context.Fais.Add(fai);
        await _context.SaveChangesAsync();
    }

    public async Task<Fai?> GetByIdAsync(int id)
    {
        return await _context.Fais.FindAsync(id);
    }

    public async Task<List<Fai>> GetAllAsync()
    {
        return await _context.Fais.ToListAsync();
    }

    public async Task UpdateFaiAsync(Fai fai)
    {
        _context.Fais.Update(fai);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteFaiAsync(Fai fai)
    {
        _context.Fais.Remove(fai);
        await _context.SaveChangesAsync();
    }

    public async Task<List<FaiFullResponse>> GetFaiFullByRefAsync(string refProduit)
    {
        return await _context.Fais
            .Include(f => f.User)
            .Include(f => f.Defauts)
            .Where(f => f.RefProduit == refProduit)
            .Select(f => new FaiFullResponse(
                f.DateFAI,
                f.EtatCarte ? "bonne" : "mauvaise",
                f.RefProduit,
                f.User.Nom + " " + f.User.Prenom,
                f.Defauts.Select(d => new DefautFaiResponse(d.RepereTopo, d.Defaut)).ToList()
            ))
            .ToListAsync(); // ✅ retourne une liste
    }


    public async Task<bool> EstCompletFais(string refProduit)
    {
        return await _context.Fais.AnyAsync(a => a.RefProduit == refProduit);
    }

}
