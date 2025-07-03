using Asteel.ApplicationCore.Domain.Entite;
using Examen.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public class HistoriqueModel : PageModel
{
    private readonly AsteelFlash _context;

    public HistoriqueModel(AsteelFlash context)
    {
        _context = context;
    }

    public List<Proto> Protos { get; set; } = new();
    public string? SearchTerm { get; set; }
    public string? SelectedStatut { get; set; }

    public async Task<IActionResult> OnGetAsync(string? searchTerm, string? selectedStatut)
    {
        SearchTerm = searchTerm;
        SelectedStatut = selectedStatut;

        var query = _context.Protos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            query = query.Where(p => p.RefProduit.Contains(SearchTerm) || p.Client.Contains(SearchTerm));
        }

        if (!string.IsNullOrWhiteSpace(SelectedStatut))
        {
            query = query.Where(p => p.Statut == SelectedStatut);
        }

        Protos = await query.OrderByDescending(p => p.Date).ToListAsync();
        return Page();
    }
}
