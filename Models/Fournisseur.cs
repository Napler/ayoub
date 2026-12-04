using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GestionStockApp.Models;

[Table("Fournisseurs")]
public partial class Fournisseur
{
    [BindNever] public int Id { get; set; }
    [Required, StringLength(100)] public string Nom { get; set; }
    [StringLength(50)] public string Ville { get; set; }
    [StringLength(20), Display(Name = "Téléphone")] public string Telephone { get; set; }
    [StringLength(100), EmailAddress] public string Email { get; set; }
}
