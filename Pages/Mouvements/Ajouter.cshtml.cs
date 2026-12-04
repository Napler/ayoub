using GestionStockApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace GestionStockApp.Pages.Mouvements;

public class AjouterModel(GestionStockContext db) : PageModel
{
    [BindProperty] public MouvementStock Mouvement { get; set; } = new() { Quantite = 1 };
    public SelectList Produits { get; private set; }

    private async Task ChargerAsync()
    {
        var produits = await db.Produits.OrderBy(p => p.Designation)
            .Select(p => new { p.Id, Libelle = p.Code + " · " + p.Designation }).ToListAsync();
        Produits = new SelectList(produits, "Id", "Libelle");
    }

    public async Task OnGetAsync(int? produitId)
    {
        Mouvement.ProduitId = produitId.GetValueOrDefault();
        await ChargerAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await ChargerAsync();
            return Page();
        }

        var produit = await db.Produits.FindAsync(Mouvement.ProduitId);
        if (produit == null)
            ModelState.AddModelError("Mouvement.ProduitId", "Choisissez un produit existant.");
        else if (Mouvement.Type == "Sortie" && Mouvement.Quantite > produit.Stock)
            ModelState.AddModelError("Mouvement.Quantite", $"Stock insuffisant. Quantité disponible : {produit.Stock}.");
        else if (Mouvement.Type == "Entree" && Mouvement.Quantite > int.MaxValue - produit.Stock)
            ModelState.AddModelError("Mouvement.Quantite", "Le stock dépasserait la quantité maximale.");

        if (!ModelState.IsValid)
        {
            await ChargerAsync();
            return Page();
        }

        produit.Stock += Mouvement.Type == "Entree" ? Mouvement.Quantite : -Mouvement.Quantite;
        var mouvement = new MouvementStock
        {
            ProduitId = produit.Id,
            Type = Mouvement.Type,
            Quantite = Mouvement.Quantite,
            Commentaire = Mouvement.Commentaire,
            DateMouvement = DateTime.Now
        };

        db.MouvementsStock.Add(mouvement);
        try
        {
            // EF Core enregistre le stock et le mouvement dans la même transaction.
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError("", "Le stock a changé pendant l’opération. Vérifiez la quantité puis réessayez.");
            await ChargerAsync();
            return Page();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            ModelState.AddModelError("Mouvement.ProduitId", "Ce produit n’est plus disponible.");
            await ChargerAsync();
            return Page();
        }

        TempData["Confirmation"] = "Mouvement enregistré et stock mis à jour.";
        return RedirectToPage("Index", new { produitId = produit.Id });
    }
}
