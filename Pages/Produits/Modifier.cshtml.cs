using GestionStockApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace GestionStockApp.Pages.Produits;

public class ModifierModel(GestionStockContext db) : PageModel
{
    [BindProperty] public Produit Element { get; set; } = new() { SeuilAlerte = 10 };
    [BindProperty] public int StockInitial { get; set; }
    public SelectList Categories { get; private set; }
    public SelectList Fournisseurs { get; private set; }

    private async Task ChargerAsync()
    {
        Categories = new SelectList(await db.Categories.OrderBy(c => c.Nom).ToListAsync(), "Id", "Nom");
        Fournisseurs = new SelectList(await db.Fournisseurs.OrderBy(f => f.Nom).ToListAsync(), "Id", "Nom");
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Element = await db.Produits.FindAsync(id);
        if (Element == null) return NotFound();
        StockInitial = Element.Stock;
        await ChargerAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var existant = await db.Produits.FindAsync(id);
        if (existant == null) return NotFound();
        if (!string.IsNullOrWhiteSpace(Element.Code))
        {
            Element.Code = Element.Code.Trim();
            if (await db.Produits.AnyAsync(x => x.Code == Element.Code && x.Id != id))
                ModelState.AddModelError("Element.Code", "Ce code produit est déjà utilisé.");
        }
        if (!await db.Categories.AnyAsync(c => c.Id == Element.CategorieId))
            ModelState.AddModelError("Element.CategorieId", "Choisissez une catégorie existante.");
        if (!await db.Fournisseurs.AnyAsync(f => f.Id == Element.FournisseurId))
            ModelState.AddModelError("Element.FournisseurId", "Choisissez un fournisseur existant.");
        if (existant.Stock != StockInitial)
            ModelState.AddModelError("", "Le stock a changé. Rechargez cette page avant de modifier le produit.");

        if (!ModelState.IsValid)
        {
            await ChargerAsync();
            return Page();
        }

        existant.Code = Element.Code;
        existant.Designation = Element.Designation;
        existant.PrixAchat = Element.PrixAchat;
        existant.PrixVente = Element.PrixVente;
        existant.Stock = Element.Stock;
        existant.SeuilAlerte = Element.SeuilAlerte;
        existant.CategorieId = Element.CategorieId;
        existant.FournisseurId = Element.FournisseurId;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError("", "Le produit a changé. Rechargez la page avant de réessayer.");
            await ChargerAsync();
            return Page();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            ModelState.AddModelError("Element.Code", "Ce code produit est déjà utilisé.");
            await ChargerAsync();
            return Page();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            ModelState.AddModelError("", "Vérifiez la catégorie et le fournisseur du produit.");
            await ChargerAsync();
            return Page();
        }
        TempData["Confirmation"] = "Modification enregistrée.";
        return RedirectToPage("Index");
    }
}
