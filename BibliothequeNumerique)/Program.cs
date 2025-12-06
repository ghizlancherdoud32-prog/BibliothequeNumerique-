using System;
using System.Collections.Generic;
using System.Linq;

namespace BibliothequeNumerique
{
    class Program
    {
        private static Bibliotheque bibliotheque = new Bibliotheque();
        private const string FichierSauvegarde = "bibliotheque_sauvegarde.txt"; // Fichier de test (Partie 4.5 & 4.6)

        static void Main(string[] args)
        {
            // Assure l'affichage correct des caractères spéciaux (UTF-8)
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("--- Mini-système de gestion pour une bibliothèque numérique ---");

            // Tentative de chargement initial pour un meilleur UX
            bibliotheque.Charger(FichierSauvegarde);

            bool continuer = true;
            while (continuer)
            {
                AfficherMenu();
                string choix = Console.ReadLine();

                try
                {
                    switch (choix)
                    {
                        case "1":
                            AjouterDocument();
                            break;
                        case "2":
                            bibliotheque.AfficherTous();
                            break;
                        case "3":
                            RechercherDocument();
                            break;
                        case "4":
                            SupprimerDocument();
                            break;
                        case "5":
                            bibliotheque.Sauvegarder(FichierSauvegarde);
                            break;
                        case "6":
                            bibliotheque.Charger(FichierSauvegarde);
                            break;
                        case "7":
                            continuer = false;
                            Console.WriteLine("Sauvegarde en cours avant de quitter...");
                            bibliotheque.Sauvegarder(FichierSauvegarde);
                            Console.WriteLine("Programme terminé. Au revoir !");
                            break;
                        default:
                            Console.WriteLine("Choix invalide. Veuillez réessayer.");
                            break;
                    }
                }
                catch (DocumentNonTrouveException ex)
                {
                    // Gestion des erreurs personnalisées (Partie 2)
                    Console.WriteLine($"ERREUR DE GESTION : {ex.Message}");
                }
                catch (FormatException ex)
                {
                    // Gestion des erreurs de format (Partie 2)
                    Console.WriteLine($"ERREUR DE SAISIE : {ex.Message}");
                }
                catch (Exception ex)
                {
                    // Gestion des erreurs générales (Partie 2)
                    Console.WriteLine($"ERREUR INCONNUE : {ex.Message}");
                }

                // Pause après chaque action sauf l'affichage pour permettre à l'utilisateur de lire
                if (continuer && choix != "2")
                {
                    Console.WriteLine("\nAppuyez sur une touche pour continuer...");
                    Console.ReadKey();
                }
            }
        }

        static void AfficherMenu()
        {
            Console.WriteLine("\n--- MENU PRINCIPAL ---");
            Console.WriteLine("1. Ajouter un document");
            Console.WriteLine("2. Afficher tous les documents");
            Console.WriteLine("3. Rechercher par mot-clé");
            Console.WriteLine("4. Supprimer un document (par ID)");
            Console.WriteLine("5. Sauvegarder dans un fichier");
            Console.WriteLine("6. Charger depuis un fichier");
            Console.WriteLine("7. Quitter");
            Console.Write("Votre choix : ");
        }

        static void AjouterDocument()
        {
            Console.WriteLine("\n--- AJOUTER UN DOCUMENT ---");
            Console.Write("Type de document (1: Livre, 2: Magazine, 3: PDF) : ");
            string typeChoix = Console.ReadLine();

            Console.Write("Titre : ");
            string titre = Console.ReadLine();
            Console.Write("Auteur : ");
            string auteur = Console.ReadLine();
            Console.Write("Année : ");
            if (!int.TryParse(Console.ReadLine(), out int annee))
            {
                throw new FormatException("L'année doit être un nombre entier.");
            }

            Document nouveauDocument = null;

            // Utilisation de InvariantCulture pour la lecture de double afin d'éviter les problèmes de format régional (virgule/point)
            var culture = System.Globalization.CultureInfo.InvariantCulture;

            switch (typeChoix)
            {
                case "1":
                    Console.Write("Nombre de pages : ");
                    if (!int.TryParse(Console.ReadLine(), out int pages))
                    {
                        throw new FormatException("Le nombre de pages doit être un nombre entier.");
                    }
                    nouveauDocument = new Livre(titre, auteur, annee, pages);
                    break;
                case "2":
                    Console.Write("Numéro : ");
                    if (!int.TryParse(Console.ReadLine(), out int numero))
                    {
                        throw new FormatException("Le numéro doit être un nombre entier.");
                    }
                    nouveauDocument = new Magazine(titre, auteur, annee, numero);
                    break;
                case "3":
                    Console.Write("Taille en Mo (utiliser le point pour la décimale, ex: 12.5) : ");
                    if (!double.TryParse(Console.ReadLine(), System.Globalization.NumberStyles.Any, culture, out double taille))
                    {
                        throw new FormatException("La taille doit être un nombre valide (ex: 12.5).");
                    }
                    nouveauDocument = new DocumentPDF(titre, auteur, annee, taille);
                    break;
                default:
                    Console.WriteLine("Type de document invalide.");
                    return;
            }

            bibliotheque.AjouterDocument(nouveauDocument);
            Console.WriteLine($"Document ajouté avec succès. ID: {nouveauDocument.Id}");
        }

        static void RechercherDocument()
        {
            Console.Write("\nEntrez le mot-clé de recherche (Titre ou Auteur) : ");
            string motCle = Console.ReadLine();

            // La méthode Rechercher lève une DocumentNonTrouveException si aucun résultat
            List<Document> resultats = bibliotheque.Rechercher(motCle);

            Console.WriteLine($"--- Résultats de la recherche pour '{motCle}' ({resultats.Count} trouvés) ---");
            foreach (var d in resultats)
            {
                Console.WriteLine(d.AfficherDetails());
                Console.WriteLine("-------------------------------------");
            }
        }

        static void SupprimerDocument()
        {
            Console.Write("\nEntrez l'ID du document à supprimer : ");
            string idString = Console.ReadLine();

            if (!Guid.TryParse(idString, out Guid id))
            {
                Console.WriteLine("Format d'ID invalide.");
                return;
            }

            // La méthode SupprimerDocument lève une DocumentNonTrouveException si l'ID n'est pas trouvé
            bibliotheque.SupprimerDocument(id);
            Console.WriteLine($"Document avec l'ID {id} supprimé avec succès.");
        }
    }
}
