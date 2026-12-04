using GestionStockApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace GestionStockApp.Pages.Fournisseurs;

public class AjouterModel(GestionStockContext db) : PageModel
{
    [BindProperty] public Fournisseur Element { get; set; } = new();

    public void OnGet()
    {



    }

    public async Task<IActionResult> OnPostAsync()
    {





        if (!ModelState.IsValid)
        {

            return Page();
        }

        db.Fournisseurs.Add(Element);

        await db.SaveChangesAsync();
        TempData["Confirmation"] = "Création enregistrée.";
        return RedirectToPage("Index");
    }
}
