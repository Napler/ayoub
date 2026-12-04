using GestionStockApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionStockApp.Pages.Mouvements;

public class IndexModel(GestionStockContext db) : PageModel
{
    [BindProperty(SupportsGet = true)] public int? ProduitId { get; set; }
    public SelectList Produits { get; private set; }
    public List<MouvementStock> Mouvements { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Produits = new SelectList(await db.Produits.AsNoTracking().OrderBy(p => p.Designation).ToListAsync(), "Id", "Designation");
        var query = db.MouvementsStock.AsNoTracking().Include(m => m.Produit).AsQueryable();
        if (ProduitId.HasValue) query = query.Where(m => m.ProduitId == ProduitId);
        Mouvements = await query.OrderByDescending(m => m.DateMouvement).ThenByDescending(m => m.Id).ToListAsync();
    }
}
