using GestionStockApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace GestionStockApp.Pages.Categories;

public class ModifierModel(GestionStockContext db) : PageModel
{
    [BindProperty] public Categorie Element { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Element = await db.Categories.FindAsync(id);
        if (Element == null) return NotFound();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var existant = await db.Categories.FindAsync(id);
        if (existant == null) return NotFound();
        if (!string.IsNullOrWhiteSpace(Element.Nom))
        {
            Element.Nom = Element.Nom.Trim();
            if (await db.Categories.AnyAsync(x => x.Nom == Element.Nom && x.Id != id))
                ModelState.AddModelError("Element.Nom", "Ce nom de catégorie existe déjà.");
        }



        if (!ModelState.IsValid)
        {

            return Page();
        }

        existant.Nom = Element.Nom;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            ModelState.AddModelError("Element.Nom", "Ce nom de catégorie existe déjà.");
            return Page();
        }

        TempData["Confirmation"] = "Modification enregistrée.";
        return RedirectToPage("Index");
    }
}
