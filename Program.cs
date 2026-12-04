using GestionStockApp.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<GestionStockContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("GestionStock")));
var app = builder.Build();
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Erreur");
app.UseStaticFiles();
app.MapRazorPages();
app.Run();
