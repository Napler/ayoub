using GestionStockApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace GestionStockApp.Pages.Produits;

public class IndexModel(GestionStockContext db) : PageModel
{
    public List<Produit> Elements { get; private set; } = [];
    [BindProperty(SupportsGet = true)] public string Recherche { get; set; }
    [BindProperty(SupportsGet = true)] public int? CategorieId { get; set; }
    public SelectList Categories { get; private set; }

    public async Task OnGetAsync()
    {
        var query = db.Produits.AsNoTracking().Include(p => p.Categorie).Include(p => p.Fournisseur).AsQueryable();
        if (!string.IsNullOrWhiteSpace(Recherche))
        {
            var terme = Recherche.Trim();
            query = query.Where(p => p.Designation.Contains(terme));
        }
        if (CategorieId.HasValue) query = query.Where(p => p.CategorieId == CategorieId);
        Elements = await query.OrderBy(p => p.Designation).ThenBy(p => p.Id).ToListAsync();
        Categories = new SelectList(await db.Categories.OrderBy(c => c.Nom).ToListAsync(), "Id", "Nom");
    }

    public async Task<IActionResult> OnPostSupprimerAsync(int id)
    {
        var element = await db.Produits.FindAsync(id);
        if (element == null) return NotFound();

        if (await db.MouvementsStock.AnyAsync(x => x.ProduitId == id))
        {
            ModelState.AddModelError("", "Ce produit possède un historique de mouvements.");
            await OnGetAsync();
            return Page();
        }

        db.Produits.Remove(element);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError("", "Le produit a changé. Vérifiez la liste avant de réessayer.");
            await OnGetAsync();
            return Page();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            db.Entry(element).State = EntityState.Unchanged;
            ModelState.AddModelError("", "Ce produit possède un historique de mouvements.");
            await OnGetAsync();
            return Page();
        }

        TempData["Confirmation"] = "Suppression enregistrée.";
        return RedirectToPage();
    }
}
