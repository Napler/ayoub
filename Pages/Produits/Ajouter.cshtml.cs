using GestionStockApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace GestionStockApp.Pages.Produits;

public class AjouterModel(GestionStockContext db) : PageModel
{
    [BindProperty] public Produit Element { get; set; } = new() { SeuilAlerte = 10 };
    public SelectList Categories { get; private set; }
    public SelectList Fournisseurs { get; private set; }

    private async Task ChargerAsync()
    {
        Categories = new SelectList(await db.Categories.OrderBy(c => c.Nom).ToListAsync(), "Id", "Nom");
        Fournisseurs = new SelectList(await db.Fournisseurs.OrderBy(f => f.Nom).ToListAsync(), "Id", "Nom");
    }

    public async Task<IActionResult> OnGetAsync()
    {

        await ChargerAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {

        if (!string.IsNullOrWhiteSpace(Element.Code))
        {
            Element.Code = Element.Code.Trim();
            if (await db.Produits.AnyAsync(x => x.Code == Element.Code))
                ModelState.AddModelError("Element.Code", "Ce code produit est déjà utilisé.");
        }
        if (!await db.Categories.AnyAsync(c => c.Id == Element.CategorieId))
            ModelState.AddModelError("Element.CategorieId", "Choisissez une catégorie existante.");
        if (!await db.Fournisseurs.AnyAsync(f => f.Id == Element.FournisseurId))
            ModelState.AddModelError("Element.FournisseurId", "Choisissez un fournisseur existant.");


        if (!ModelState.IsValid)
        {
            await ChargerAsync();
            return Page();
        }

        db.Produits.Add(Element);

        try
        {
            await db.SaveChangesAsync();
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
        TempData["Confirmation"] = "Création enregistrée.";
        return RedirectToPage("Index");
    }
}
