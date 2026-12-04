using GestionStockApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace GestionStockApp.Pages.Fournisseurs;

public class ModifierModel(GestionStockContext db) : PageModel
{
    [BindProperty] public Fournisseur Element { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Element = await db.Fournisseurs.FindAsync(id);
        if (Element == null) return NotFound();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var existant = await db.Fournisseurs.FindAsync(id);
        if (existant == null) return NotFound();




        if (!ModelState.IsValid)
        {

            return Page();
        }

        existant.Nom = Element.Nom;
        existant.Ville = Element.Ville;
        existant.Telephone = Element.Telephone;
        existant.Email = Element.Email;

        await db.SaveChangesAsync();
        TempData["Confirmation"] = "Modification enregistrée.";
        return RedirectToPage("Index");
    }
}
