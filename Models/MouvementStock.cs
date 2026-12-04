using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GestionStockApp.Models;

[Table("MouvementsStock")]
public partial class MouvementStock
{
    [BindNever] public int Id { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Produit")] public int ProduitId { get; set; }
    [BindNever, Column(TypeName = "datetime")] public DateTime DateMouvement { get; set; }
    [Required, RegularExpression("Entree|Sortie", ErrorMessage = "Choisissez une entrée ou une sortie."), StringLength(10)] public string Type { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Quantité")] public int Quantite { get; set; }
    [StringLength(200)] public string Commentaire { get; set; }
    [BindNever] public Produit Produit { get; set; }
}
