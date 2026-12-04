using GestionStockApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace GestionStockApp.Pages.Fournisseurs;

public class IndexModel(GestionStockContext db) : PageModel
{
    public List<Fournisseur> Elements { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Elements = await db.Fournisseurs.AsNoTracking().OrderBy(x => x.Nom).ThenBy(x => x.Id).ToListAsync();
    }

    public async Task<IActionResult> OnPostSupprimerAsync(int id)
    {
        var element = await db.Fournisseurs.FindAsync(id);
        if (element == null) return NotFound();

        if (await db.Produits.AnyAsync(x => x.FournisseurId == id))
        {
            ModelState.AddModelError("", "Ce fournisseur est utilisé par des produits.");
            await OnGetAsync();
            return Page();
        }

        db.Fournisseurs.Remove(element);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            db.Entry(element).State = EntityState.Unchanged;
            ModelState.AddModelError("", "Ce fournisseur est utilisé par des produits.");
            await OnGetAsync();
            return Page();
        }

        TempData["Confirmation"] = "Suppression enregistrée.";
        return RedirectToPage();
    }
}
