-- Configuration manuelle : remplacez __DOSSIER_DATA__ par le chemin absolu
-- du dossier Data existant, sans antislash final. Doublez les apostrophes.
-- Le script s'arrête si la base existe déjà.
USE master;
GO
DECLARE @dossier nvarchar(4000) = N'__DOSSIER_DATA__';

IF @dossier = N'__' + N'DOSSIER_DATA__'
    THROW 50000, N'Indiquez le chemin absolu du dossier Data.', 1;

IF DB_ID(N'GestionStock') IS NOT NULL
    THROW 50001, N'La base GestionStock existe déjà.', 1;

DECLARE @base nvarchar(max) =
    N'CREATE DATABASE GestionStock ON PRIMARY (NAME = GestionStock_data, FILENAME = N''' +
    REPLACE(@dossier + N'\GestionStock.mdf', N'''', N'''''') +
    N''') LOG ON (NAME = GestionStock_log, FILENAME = N''' +
    REPLACE(@dossier + N'\GestionStock_log.ldf', N'''', N'''''') + N''')';
EXEC sys.sp_executesql @base;
GO
-- La connexion doit s'arrêter à la première erreur (voir Initialiser.ps1).
USE GestionStock;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

CREATE TABLE dbo.Categories (
    Id INT IDENTITY(1,1) CONSTRAINT PK_Categories PRIMARY KEY,
    Nom NVARCHAR(50) NOT NULL CONSTRAINT UQ_Categories_Nom UNIQUE
);

CREATE TABLE dbo.Fournisseurs (
    Id INT IDENTITY(1,1) CONSTRAINT PK_Fournisseurs PRIMARY KEY,
    Nom NVARCHAR(100) NOT NULL,
    Ville NVARCHAR(50) NULL,
    Telephone NVARCHAR(20) NULL,
    Email NVARCHAR(100) NULL
);

CREATE TABLE dbo.Produits (
    Id INT IDENTITY(1,1) CONSTRAINT PK_Produits PRIMARY KEY,
    Code NVARCHAR(20) NOT NULL CONSTRAINT UQ_Produits_Code UNIQUE,
    Designation NVARCHAR(100) NOT NULL,
    PrixAchat DECIMAL(10,2) NOT NULL CONSTRAINT CK_Produits_PrixAchat CHECK (PrixAchat >= 0),
    PrixVente DECIMAL(10,2) NOT NULL CONSTRAINT CK_Produits_PrixVente CHECK (PrixVente >= 0),
    Stock INT NOT NULL CONSTRAINT DF_Produits_Stock DEFAULT 0 CONSTRAINT CK_Produits_Stock CHECK (Stock >= 0),
    SeuilAlerte INT NOT NULL CONSTRAINT DF_Produits_Seuil DEFAULT 10 CONSTRAINT CK_Produits_Seuil CHECK (SeuilAlerte >= 0),
    CategorieId INT NOT NULL CONSTRAINT FK_Produits_Categories REFERENCES dbo.Categories(Id),
    FournisseurId INT NOT NULL CONSTRAINT FK_Produits_Fournisseurs REFERENCES dbo.Fournisseurs(Id)
);

CREATE TABLE dbo.MouvementsStock (
    Id INT IDENTITY(1,1) CONSTRAINT PK_MouvementsStock PRIMARY KEY,
    ProduitId INT NOT NULL CONSTRAINT FK_Mouvements_Produits REFERENCES dbo.Produits(Id),
    DateMouvement DATETIME NOT NULL CONSTRAINT DF_Mouvements_Date DEFAULT GETDATE(),
    Type NVARCHAR(10) NOT NULL CONSTRAINT CK_Mouvements_Type CHECK (Type IN (N'Entree', N'Sortie')),
    Quantite INT NOT NULL CONSTRAINT CK_Mouvements_Qte CHECK (Quantite > 0),
    Commentaire NVARCHAR(200) NULL
);
INSERT INTO dbo.Categories (Nom) VALUES
    (N'Capteurs'),
    (N'Moteurs'),
    (N'Automates'),
    (N'Câblage'),
    (N'Mécanique');

INSERT INTO dbo.Fournisseurs (Nom, Ville, Telephone, Email) VALUES
    (N'ElectroSud', N'Sfax', N'74 100 200', N'contact@electrosud.example'),
    (N'AutomaTech', N'Tunis', N'71 200 300', N'ventes@automatech.example'),
    (N'CâblePlus', N'Sousse', N'73 300 400', N'info@cableplus.example'),
    (N'Roulements & Co', N'Bizerte',N'72 400 500', N'commande@roulements.example');

INSERT INTO dbo.Produits (Code, Designation, PrixAchat, PrixVente, Stock, SeuilAlerte, CategorieId, FournisseurId) VALUES
    (N'2001', N'Capteur de Température', 45.00, 75.00, 25, 10, 1, 1),
    (N'2002', N'Moteur Électrique 5kW', 350.00, 520.00, 50, 10, 2, 1),
    (N'2003', N'Automate Programmable', 1200.00, 1800.00, 10, 5, 3, 2),
    (N'2004', N'Câble blindé 3x1.5 (100 m)', 80.00, 120.00, 8, 10, 4, 3),
    (N'2005', N'Capteur de Pression', 60.00, 95.00, 12, 10, 1, 1),
    (N'2006', N'Contacteur 25A', 18.00, 30.00, 4, 15, 3, 2),
    (N'2007', N'Variateur de vitesse', 400.00, 650.00, 6, 3, 2, 2),
    (N'2008', N'Roulement 6204', 6.50, 12.00, 80, 30, 5, 4),
    (N'2009', N'Roulement 6310', 14.00, 25.00, 22, 20, 5, 4),
    (N'2010', N'Câble Ethernet industriel', 55.00, 85.00, 15, 10, 4, 3),
    (N'2011', N'Capteur de proximité', 22.00, 38.00, 40, 15, 1, 1),
    (N'2012', N'Courroie trapézoïdale', 9.00, 16.00, 3, 10, 5, 4);

INSERT INTO dbo.MouvementsStock (ProduitId, DateMouvement, Type, Quantite, Commentaire) VALUES
    (1, '2025-09-02T08:30:00', N'Entree', 30, N'Réception commande CMD-101'),
    (1, '2025-09-10T14:05:00', N'Sortie', 5, N'Intervention ligne 2'),
    (4, '2025-09-12T09:15:00', N'Sortie', 4, N'Remplacement câblage armoire A3'),
    (6, '2025-09-15T10:40:00', N'Sortie', 6, N'Maintenance préventive'),
    (8, '2025-09-18T11:00:00', N'Entree', 100,N'Réception commande CMD-102'),
    (8, '2025-09-20T15:20:00', N'Sortie', 20, N'Atelier convoyeur'),
    (12, '2025-09-22T08:10:00', N'Sortie', 5, N'Panne convoyeur 3'),
    (7, '2025-09-25T13:45:00', N'Entree', 2, N'Réception commande CMD-103'),
    (3, '2025-09-28T16:00:00', N'Sortie', 1, N'Remplacement automate ligne 1'),
    (9, '2025-10-01T09:30:00', N'Sortie', 3, N'Maintenance pompe P2');
COMMIT TRANSACTION;
GO

SELECT (SELECT COUNT(*) FROM Categories) AS Categories, (SELECT COUNT(*) FROM Fournisseurs) AS Fournisseurs, (SELECT COUNT(*) FROM Produits) AS Produits, (SELECT COUNT(*) FROM MouvementsStock) AS Mouvements;
GO
