using GestionStockApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace GestionStockApp.Pages.Categories;

public class IndexModel(GestionStockContext db) : PageModel
{
    public List<Categorie> Elements { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Elements = await db.Categories.AsNoTracking().OrderBy(x => x.Nom).ThenBy(x => x.Id).ToListAsync();
    }

    public async Task<IActionResult> OnPostSupprimerAsync(int id)
    {
        var element = await db.Categories.FindAsync(id);
        if (element == null) return NotFound();

        if (await db.Produits.AnyAsync(x => x.CategorieId == id))
        {
            ModelState.AddModelError("", "Cette catégorie est utilisée par des produits.");
            await OnGetAsync();
            return Page();
        }

        db.Categories.Remove(element);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            db.Entry(element).State = EntityState.Unchanged;
            ModelState.AddModelError("", "Cette catégorie est utilisée par des produits.");
            await OnGetAsync();
            return Page();
        }

        TempData["Confirmation"] = "Suppression enregistrée.";
        return RedirectToPage();
    }
}
