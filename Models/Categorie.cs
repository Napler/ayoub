using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GestionStockApp.Models;

[Table("Categories")]
public partial class Categorie
{
    [BindNever] public int Id { get; set; }
    [Required, StringLength(50)] public string Nom { get; set; }
}
