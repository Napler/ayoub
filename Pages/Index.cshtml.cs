using GestionStockApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionStockApp.Pages;

public class IndexModel(GestionStockContext db) : PageModel
{
    public int NombreProduits { get; private set; }
    public decimal ValeurStock { get; private set; }
    public List<Produit> Alertes { get; } = [];
    public List<MouvementStock> DerniersMouvements { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var produits = await db.Produits.AsNoTracking().OrderBy(p => p.Designation).ToListAsync();
        NombreProduits = produits.Count;
        foreach (var produit in produits)
        {
            ValeurStock += produit.PrixAchat * produit.Stock;
            if (produit.Stock < produit.SeuilAlerte)
                Alertes.Add(produit);
        }

        DerniersMouvements = await db.MouvementsStock.AsNoTracking().Include(m => m.Produit)
            .OrderByDescending(m => m.DateMouvement).ThenByDescending(m => m.Id)
            .Take(5).ToListAsync();
    }
}
