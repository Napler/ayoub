using Microsoft.EntityFrameworkCore;

namespace GestionStockApp.Models;

public partial class GestionStockContext(DbContextOptions<GestionStockContext> options) : DbContext(options)
{
    public virtual DbSet<Categorie> Categories { get; set; }
    public virtual DbSet<Fournisseur> Fournisseurs { get; set; }
    public virtual DbSet<Produit> Produits { get; set; }
    public virtual DbSet<MouvementStock> MouvementsStock { get; set; }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Categorie>().HasIndex(x => x.Nom, "UQ_Categories_Nom").IsUnique();
        model.Entity<Produit>().HasIndex(x => x.Code, "UQ_Produits_Code").IsUnique();
        model.Entity<Produit>().HasOne(x => x.Categorie).WithMany()
            .HasForeignKey(x => x.CategorieId).OnDelete(DeleteBehavior.NoAction);
        model.Entity<Produit>().HasOne(x => x.Fournisseur).WithMany()
            .HasForeignKey(x => x.FournisseurId).OnDelete(DeleteBehavior.NoAction);
        model.Entity<MouvementStock>().HasOne(x => x.Produit).WithMany()
            .HasForeignKey(x => x.ProduitId).OnDelete(DeleteBehavior.NoAction);
    }
}
