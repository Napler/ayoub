# Note de projet

**Membre(s)** · à compléter avant le rendu.

**Fonctionnalités réalisées** · gestion des produits, des catégories et des fournisseurs, entrées et sorties de stock avec historique par produit, tableau de bord et recherche par désignation et catégorie. Les confirmations après enregistrement constituent le bonus.

**Points techniques** · le script crée les quatre tables et recharge le jeu fourni sur une nouvelle base. Une catégorie ou un fournisseur utilisé ne peut pas être supprimé. La suppression d’un produit est également refusée quand son historique doit être conservé. Les écritures du mouvement et du stock passent par le même appel à `SaveChangesAsync`, et la vérification de concurrence protège les mises à jour du stock.

**Difficulté rencontrée** · SQL Server LocalDB était indisponible dans l’environnement de préparation. Le modèle a été transcrit à partir du schéma fourni. La commande de génération et le parcours de vérification figurent dans le README.

## Démonstration en 8 minutes

| Temps | Parcours |
| --- | --- |
| 0:00–1:00 | Présenter les 12 références, la valeur totale, les 3 alertes et les 5 derniers mouvements. |
| 1:00–2:00 | Filtrer les produits avec « Roulement » et la catégorie Mécanique, puis réinitialiser les filtres. |
| 2:00–3:00 | Créer un produit avec le code de test 2099, le modifier et essayer de réutiliser le même code. Supprimer le produit de test. |
| 3:00–4:30 | Créer et modifier une catégorie et un fournisseur de test, puis les supprimer. Montrer le refus de supprimer Capteurs et ElectroSud. |
| 4:30–6:30 | Sur le produit 2004, enregistrer une entrée de 3 et constater le passage de 8 à 11. Essayer une sortie de 12 et constater le refus. Enregistrer une sortie de 3, vérifier le retour à 8 puis afficher l’historique du produit. |
| 6:30–8:00 | Expliquer la transaction du mouvement, la contrainte d’unicité du code et le calcul de la valeur du stock. |

### Code à pouvoir expliquer

- **Mouvement** · chercher le produit, valider le signe et la disponibilité, modifier le stock et enregistrer la ligne d’historique dans la même transaction.
- **Suppression** · vérifier les dépendances avant la suppression. La clé étrangère protège encore les données si une dépendance est créée entre les deux opérations.
- **Tableau de bord** · cumuler `PrixAchat × Stock`, comparer chaque stock au seuil et récupérer les cinq mouvements les plus récents.
