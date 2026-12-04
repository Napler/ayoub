# GestionStockApp

Projet du chapitre 5. Application ASP.NET Core Razor Pages (.NET 8), EF Core 8 et SQL Server LocalDB.

## Démarrage sous Windows

1. Installer le SDK .NET 8 et SQL Server Express LocalDB. Dans Visual Studio, la charge de travail « Développement ASP.NET et web » permet d’ouvrir le projet.
2. Depuis le dossier `GestionStockApp`, ouvrir Windows PowerShell et exécuter `powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Data\Initialiser.ps1`. Le script crée la base `GestionStock` et ses fichiers dans `Data`. Il préserve une base déjà présente.
3. Ouvrir `GestionStockApp.csproj` dans Visual Studio et lancer le profil `GestionStockApp`. En ligne de commande, exécuter `dotnet run`. L’application est accessible à l’adresse `http://localhost:5080`.
4. Si `GestionStock` existe déjà, vérifier que son schéma est celui de ce projet et que la chaîne de connexion dans `appsettings.json` pointe vers la bonne base. Pour initialiser un jeu de démonstration distinct, utiliser une autre instance LocalDB ou adapter le nom de la base dans le script et dans la configuration.

Le script SQL est dans `Data/GestionStock.sql`. L’initialiseur remplace automatiquement le chemin et interrompt l’exécution à la première erreur.

## Modèle Database First

Les classes de `Models` reproduisent le schéma du script SQL. L’application se connecte à la base existante. Pour examiner la sortie brute du générateur EF Core après initialisation, exécuter cette commande dans la console du Gestionnaire de package Visual Studio depuis le projet, avec une copie de travail séparée pour préserver la validation ajoutée au modèle.

```powershell
Scaffold-DbContext "Server=(localdb)\MSSQLLocalDB;Database=GestionStock;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -DataAnnotations -NoOnConfiguring -Force
```

Le code utilise le nom `MouvementStock` au singulier et ajoute les annotations de validation des formulaires ainsi que `ConcurrencyCheck` sur le stock. Vérifier ces adaptations après une régénération.

## Vérification du jeu initial

| Indicateur | Attendu |
| --- | ---: |
| Catégories | 5 |
| Fournisseurs | 4 |
| Produits | 12 |
| Mouvements historiques | 10 |
| Valeur au prix d’achat | 37 017 DT |
| Produits sous leur seuil | 3 |

```sql
SELECT SUM(PrixAchat * Stock) AS ValeurStock FROM dbo.Produits;
SELECT Code, Designation, Stock, SeuilAlerte
FROM dbo.Produits WHERE Stock < SeuilAlerte ORDER BY Code;
SELECT TOP (5) * FROM dbo.MouvementsStock ORDER BY DateMouvement DESC, Id DESC;
```

Le stock initial est celui des lignes Produits. Les mouvements fournis constituent un historique déjà inclus dans ce stock.
