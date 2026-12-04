using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GestionStockApp.Models;

[Table("Produits")]
public partial class Produit
{
    [BindNever] public int Id { get; set; }
    [Required, StringLength(20)] public string Code { get; set; }
    [Required, StringLength(100), Display(Name = "Désignation")] public string Designation { get; set; }
    [Precision(10, 2), Range(typeof(decimal), "0", "99999999.99", ParseLimitsInInvariantCulture = true), Display(Name = "Prix d’achat")]
    public decimal PrixAchat { get; set; }
    [Precision(10, 2), Range(typeof(decimal), "0", "99999999.99", ParseLimitsInInvariantCulture = true), Display(Name = "Prix de vente")]
    public decimal PrixVente { get; set; }
    [ConcurrencyCheck, Range(0, int.MaxValue)] public int Stock { get; set; }
    [Range(0, int.MaxValue), Display(Name = "Seuil d’alerte")] public int SeuilAlerte { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Catégorie")] public int CategorieId { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Fournisseur")] public int FournisseurId { get; set; }
    [BindNever] public Categorie Categorie { get; set; }
    [BindNever] public Fournisseur Fournisseur { get; set; }
}
