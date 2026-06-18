# Contrôle N°2 — Application de Gestion des Livres d'une Bibliothèque
**Module :** Déploiement d'Applications | **MIAGE Casa** | 2025/2026

## Description
Application console C# pour gérer les livres d'une bibliothèque.  
Données stockées en mémoire (List<Livre>). 3 livres de démonstration inclus au démarrage.

## Fonctionnalités
| Option | Action | Points |
|--------|--------|--------|
| 1 | Créer un livre (tous les champs) | 4 pts |
| 2 | Modifier un livre | 4 pts |
| 3 | Supprimer un livre | 4 pts |
| 4 | Lister avec tri & filtre | 4 pts |
| — | Générer l'exécutable (`dotnet publish`) | 4 pts |

## Champs Livre
- ID, Titre, Auteur, Année de publication, Éditeur, ISBN, Catégorie, Disponibilité

## Options de filtre & tri
- Filtre : par auteur / mot-clé titre / disponibilité
- Tri : par titre (A→Z), auteur (A→Z), année (récent→ancien)

## Lancer le projet
```bash
dotnet run
```

## Générer l'exécutable (tâche 5)
```bash
# Windows
dotnet publish -c Release -r win-x64 --self-contained true

# Linux
dotnet publish -c Release -r linux-x64 --self-contained true

# macOS
dotnet publish -c Release -r osx-x64 --self-contained true
```
L'exécutable se trouvera dans `bin/Release/net8.0/<runtime>/publish/`
