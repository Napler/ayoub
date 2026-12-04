using GestionStockApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace GestionStockApp.Pages.Categories;

public class AjouterModel(GestionStockContext db) : PageModel
{
    [BindProperty] public Categorie Element { get; set; } = new();

    public void OnGet()
    {



    }

    public async Task<IActionResult> OnPostAsync()
    {

        if (!string.IsNullOrWhiteSpace(Element.Nom))
        {
            Element.Nom = Element.Nom.Trim();
            if (await db.Categories.AnyAsync(x => x.Nom == Element.Nom))
                ModelState.AddModelError("Element.Nom", "Ce nom de catégorie existe déjà.");
        }



        if (!ModelState.IsValid)
        {

            return Page();
        }

        db.Categories.Add(Element);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            ModelState.AddModelError("Element.Nom", "Ce nom de catégorie existe déjà.");
            return Page();
        }

        TempData["Confirmation"] = "Création enregistrée.";
        return RedirectToPage("Index");
    }
}
