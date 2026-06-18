using System;
using System.Collections.Generic;
using System.Linq;

namespace GestionBibliotheque
{
    class Livre
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public int AnneePublication { get; set; }
        public string Editeur { get; set; }
        public string ISBN { get; set; }
        public string Categorie { get; set; }
        public bool Disponible { get; set; }

        public override string ToString()
        {
            string dispo = Disponible ? "✔ Disponible" : "✖ Indisponible";
            return $"[{Id}] \"{Titre}\" - {Auteur} ({AnneePublication}) | {Categorie} | {dispo}";
        }

        public string ToDetails()
        {
            return $@"
  ID          : {Id}
  Titre       : {Titre}
  Auteur      : {Auteur}
  Année       : {AnneePublication}
  Éditeur     : {Editeur}
  ISBN        : {ISBN}
  Catégorie   : {Categorie}
  Disponible  : {(Disponible ? "Oui" : "Non")}";
        }
    }

    class Program
    {
        static List<Livre> livres = new List<Livre>();
        static int nextId = 1;

        static void Main(string[] args)
        {
            Console.Title = "Gestion de Bibliothèque";
            // Données de démonstration
            SeedData();

            bool running = true;
            while (running)
            {
                AfficherMenu();
                string choix = Console.ReadLine()?.Trim();

                switch (choix)
                {
                    case "1": CreerLivre(); break;
                    case "2": ModifierLivre(); break;
                    case "3": SupprimerLivre(); break;
                    case "4": ListerLivres(); break;
                    case "5":
                        Console.WriteLine("\nAu revoir !");
                        running = false;
                        break;
                    default:
                        Erreur("Option invalide. Choisissez entre 1 et 5.");
                        break;
                }
            }
        }

        static void AfficherMenu()
        {
            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine("║     GESTION DE BIBLIOTHÈQUE            ║");
            Console.WriteLine("╠════════════════════════════════════════╣");
            Console.WriteLine("║  1. Créer un livre                     ║");
            Console.WriteLine("║  2. Modifier un livre                  ║");
            Console.WriteLine("║  3. Supprimer un livre                 ║");
            Console.WriteLine("║  4. Lister les livres (tri & filtre)   ║");
            Console.WriteLine("║  5. Quitter                            ║");
            Console.WriteLine("╚════════════════════════════════════════╝");
            Console.Write("Votre choix : ");
        }

        // ── 1. Créer ─────────────────────────────────────────────────────────

        static void CreerLivre()
        {
            Console.WriteLine("\n--- Création d'un Livre ---");

            string titre = LireChamp("Titre");
            if (titre == null) return;

            string auteur = LireChamp("Auteur");
            if (auteur == null) return;

            int annee = LireEntier("Année de publication");
            if (annee == -1) return;

            string editeur = LireChamp("Éditeur");
            if (editeur == null) return;

            string isbn = LireChamp("ISBN");
            if (isbn == null) return;

            string categorie = LireChamp("Catégorie");
            if (categorie == null) return;

            bool disponible = LireOuiNon("Disponible ? (o/n)");

            Livre l = new Livre
            {
                Id = nextId++,
                Titre = titre,
                Auteur = auteur,
                AnneePublication = annee,
                Editeur = editeur,
                ISBN = isbn,
                Categorie = categorie,
                Disponible = disponible
            };

            livres.Add(l);
            Succes($"Livre ajouté avec succès ! (ID: {l.Id})");
        }

        // ── 2. Modifier ──────────────────────────────────────────────────────

        static void ModifierLivre()
        {
            Console.WriteLine("\n--- Modification d'un Livre ---");
            Livre l = TrouverLivreParId();
            if (l == null) return;

            Console.WriteLine(l.ToDetails());
            Console.WriteLine("\n(Appuyez sur Entrée pour garder la valeur actuelle)\n");

            l.Titre = LireChampOptional("Titre", l.Titre);
            l.Auteur = LireChampOptional("Auteur", l.Auteur);
            l.AnneePublication = LireEntierOptional("Année", l.AnneePublication);
            l.Editeur = LireChampOptional("Éditeur", l.Editeur);
            l.ISBN = LireChampOptional("ISBN", l.ISBN);
            l.Categorie = LireChampOptional("Catégorie", l.Categorie);

            Console.Write($"Disponible [{(l.Disponible ? "o" : "n")}] (o/n) : ");
            string dispo = Console.ReadLine()?.Trim().ToLower();
            if (dispo == "o") l.Disponible = true;
            else if (dispo == "n") l.Disponible = false;

            Succes("Livre modifié avec succès !");
        }

        // ── 3. Supprimer ─────────────────────────────────────────────────────

        static void SupprimerLivre()
        {
            Console.WriteLine("\n--- Suppression d'un Livre ---");
            Livre l = TrouverLivreParId();
            if (l == null) return;

            Console.WriteLine($"Livre à supprimer : {l}");
            Console.Write("Confirmer la suppression ? (o/n) : ");
            string conf = Console.ReadLine()?.Trim().ToLower();

            if (conf == "o" || conf == "oui")
            {
                livres.Remove(l);
                Succes("Livre supprimé avec succès !");
            }
            else
            {
                Console.WriteLine("Suppression annulée.");
            }
        }

        // ── 4. Lister (tri & filtre) ─────────────────────────────────────────

        static void ListerLivres()
        {
            if (livres.Count == 0)
            {
                Console.WriteLine("\nAucun livre enregistré.");
                return;
            }

            Console.WriteLine("\n--- Options de filtre ---");
            Console.WriteLine("  1. Tous les livres");
            Console.WriteLine("  2. Filtrer par auteur");
            Console.WriteLine("  3. Filtrer par titre (mot-clé)");
            Console.WriteLine("  4. Filtrer par disponibilité");
            Console.Write("Filtre : ");

            IEnumerable<Livre> selection = livres;
            string filtre = Console.ReadLine()?.Trim();

            switch (filtre)
            {
                case "2":
                    Console.Write("Auteur : ");
                    string auteur = Console.ReadLine()?.Trim().ToLower();
                    selection = livres.Where(l => l.Auteur.ToLower().Contains(auteur ?? ""));
                    break;
                case "3":
                    Console.Write("Mot-clé titre : ");
                    string mot = Console.ReadLine()?.Trim().ToLower();
                    selection = livres.Where(l => l.Titre.ToLower().Contains(mot ?? ""));
                    break;
                case "4":
                    Console.Write("Disponibles uniquement ? (o/n) : ");
                    bool disp = LireOuiNon("");
                    selection = livres.Where(l => l.Disponible == disp);
                    break;
            }

            Console.WriteLine("\n--- Options de tri ---");
            Console.WriteLine("  1. Par titre (A→Z)");
            Console.WriteLine("  2. Par auteur (A→Z)");
            Console.WriteLine("  3. Par année (récent→ancien)");
            Console.Write("Tri : ");
            string tri = Console.ReadLine()?.Trim();

            List<Livre> resultat = tri switch
            {
                "1" => selection.OrderBy(l => l.Titre).ToList(),
                "2" => selection.OrderBy(l => l.Auteur).ToList(),
                "3" => selection.OrderByDescending(l => l.AnneePublication).ToList(),
                _   => selection.ToList()
            };

            Console.WriteLine($"\n{resultat.Count} livre(s) :\n");
            foreach (var l in resultat)
                Console.WriteLine(l);
        }

        // ── Helpers ──────────────────────────────────────────────────────────

        static Livre TrouverLivreParId()
        {
            Console.Write("Entrez l'ID du livre : ");
            string input = Console.ReadLine()?.Trim();

            if (!int.TryParse(input, out int id))
            {
                Erreur("ID invalide. Veuillez entrer un nombre.");
                return null;
            }

            Livre l = livres.FirstOrDefault(x => x.Id == id);
            if (l == null)
                Erreur($"Aucun livre trouvé avec l'ID {id}.");

            return l;
        }

        static string LireChamp(string label)
        {
            Console.Write($"{label} : ");
            string v = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(v))
            {
                Erreur($"Le champ '{label}' ne peut pas être vide.");
                return null;
            }
            return v;
        }

        static string LireChampOptional(string label, string actuel)
        {
            Console.Write($"{label} [{actuel}] : ");
            string v = Console.ReadLine()?.Trim();
            return string.IsNullOrEmpty(v) ? actuel : v;
        }

        static int LireEntier(string label)
        {
            Console.Write($"{label} : ");
            string v = Console.ReadLine()?.Trim();
            if (!int.TryParse(v, out int n))
            {
                Erreur($"'{label}' doit être un nombre entier.");
                return -1;
            }
            return n;
        }

        static int LireEntierOptional(string label, int actuel)
        {
            Console.Write($"{label} [{actuel}] : ");
            string v = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(v)) return actuel;
            return int.TryParse(v, out int n) ? n : actuel;
        }

        static bool LireOuiNon(string label)
        {
            if (!string.IsNullOrEmpty(label)) Console.Write($"{label} : ");
            string v = Console.ReadLine()?.Trim().ToLower();
            return v == "o" || v == "oui";
        }

        static void Succes(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✔ {msg}");
            Console.ResetColor();
        }

        static void Erreur(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n✖ Erreur : {msg}");
            Console.ResetColor();
        }

        static void SeedData()
        {
            livres.AddRange(new[]
            {
                new Livre { Id = nextId++, Titre = "Le Petit Prince", Auteur = "Antoine de Saint-Exupéry",
                    AnneePublication = 1943, Editeur = "Gallimard", ISBN = "978-2-07-040850-4",
                    Categorie = "Roman", Disponible = true },
                new Livre { Id = nextId++, Titre = "1984", Auteur = "George Orwell",
                    AnneePublication = 1949, Editeur = "Secker & Warburg", ISBN = "978-0-14-028360-8",
                    Categorie = "Science-Fiction", Disponible = false },
                new Livre { Id = nextId++, Titre = "Clean Code", Auteur = "Robert C. Martin",
                    AnneePublication = 2008, Editeur = "Prentice Hall", ISBN = "978-0-13-235088-4",
                    Categorie = "Informatique", Disponible = true },
            });
        }
    }
}
