using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace BibliothequeNumerique
{
    // Classe de gestion de la collection de documents (Partie 1.3)
    public class Bibliotheque
    {
        private List<Document> documents;
        private const char Separateur = ';';

        public Bibliotheque()
        {
            documents = new List<Document>();
        }

        // Méthode pour ajouter un document
        public void AjouterDocument(Document d)
        {
            documents.Add(d);
        }

        // Méthode pour supprimer un document (Partie 1.3 & 2.1)
        public void SupprimerDocument(Guid id)
        {
            var documentASupprimer = documents.FirstOrDefault(d => d.Id == id);
            if (documentASupprimer == null)
            {
                // Lever une exception personnalisée
                throw new DocumentNonTrouveException($"Impossible de supprimer : aucun document trouvé avec l'ID {id}.");
            }
            documents.Remove(documentASupprimer);
        }

        // Méthode pour rechercher des documents (Partie 1.3 & 2.1)
        // CORRECTION APPLIQUÉE ICI : Utilisation de ToLower() pour une recherche insensible à la casse compatible avec toutes les versions de .NET
        public List<Document> Rechercher(string motCle)
        {
            // Convertir le mot-clé en minuscules pour une recherche insensible à la casse
            string motCleMinuscule = motCle.ToLower();

            var resultats = documents
                .Where(d => d.Titre.ToLower().Contains(motCleMinuscule) ||
                            d.Auteur.ToLower().Contains(motCleMinuscule))
                .ToList();

            if (!resultats.Any())
            {
                // Lever une exception personnalisée
                throw new DocumentNonTrouveException($"Aucun document trouvé pour le mot-clé '{motCle}'.");
            }

            return resultats;
        }

        // Méthode pour afficher tous les documents (Partie 1.3)
        public void AfficherTous()
        {
            if (!documents.Any())
            {
                Console.WriteLine("La bibliothèque est vide.");
                return;
            }

            Console.WriteLine($"--- Bibliothèque ({documents.Count} documents) ---");
            foreach (var d in documents)
            {
                Console.WriteLine(d.AfficherDetails());
                Console.WriteLine("-------------------------------------");
            }
        }

        // Méthode de Sauvegarde (Partie 3.1)
        public void Sauvegarder(string cheminFichier)
        {
            try
            {
                // Utiliser using pour garantir la libération des ressources (Partie 3.1 & 3.3)
                using (FileStream fs = new FileStream(cheminFichier, FileMode.Create, FileAccess.Write))
                using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
                {
                    foreach (var document in documents)
                    {
                        // Sérialisation simple (format texte csv)
                        sw.WriteLine(document.ToCsv());
                    }
                    Console.WriteLine($"Sauvegarde réussie dans {cheminFichier}");
                }
            }
            catch (IOException ex)
            {
                // Gérer les erreurs d'accès au fichier (Partie 2.2)
                Console.WriteLine($"Erreur d'accès au fichier lors de la sauvegarde : {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Une erreur inattendue est survenue lors de la sauvegarde : {ex.Message}");
            }
        }

        // Méthode de Chargement (Partie 3.2)
        public void Charger(string cheminFichier)
        {
            if (!File.Exists(cheminFichier))
            {
                // Gérer l'erreur : fichier introuvable
                Console.WriteLine($"Erreur : Le fichier de sauvegarde '{cheminFichier}' est introuvable.");
                return;
            }

            List<Document> documentsCharges = new List<Document>();
            int ligneNumero = 0;

            try
            {
                // Utiliser using pour garantir la libération des ressources (Partie 3.3)
                using (FileStream fs = new FileStream(cheminFichier, FileMode.Open, FileAccess.Read))
                using (StreamReader sr = new StreamReader(fs, Encoding.UTF8))
                {
                    string ligne;
                    // Lire ligne par ligne
                    while ((ligne = sr.ReadLine()) != null)
                    {
                        ligneNumero++;
                        if (string.IsNullOrWhiteSpace(ligne)) continue;

                        // Reconstruire les objets
                        Document doc = CreerDocumentDepuisCsv(ligne);
                        documentsCharges.Add(doc);
                    }
                }

                // Remplacer l'ancienne liste uniquement si le chargement est complet et réussi
                documents = documentsCharges;
                Console.WriteLine($"Chargement réussi. {documents.Count} documents chargés depuis {cheminFichier}");
            }
            catch (IOException ex)
            {
                // Gérer les erreurs d'accès au fichier (Partie 2.2)
                Console.WriteLine($"Erreur d'accès au fichier lors du chargement : {ex.Message}");
            }
            catch (FormatException ex)
            {
                // Gérer les erreurs de format (Partie 2.2 & 3.2)
                Console.WriteLine($"Erreur de format de fichier à la ligne {ligneNumero} : {ex.Message}");
                Console.WriteLine("Le chargement a été annulé pour éviter la corruption des données.");
            }
            catch (Exception ex) when (ex.Message.Contains("Type de document inconnu"))
            {
                // Gérer l'erreur : type de document inconnu (Partie 3.2)
                Console.WriteLine($"Erreur de format de fichier à la ligne {ligneNumero} : {ex.Message}");
                Console.WriteLine("Le chargement a été annulé pour éviter la corruption des données.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Une erreur inattendue est survenue lors du chargement : {ex.Message}");
            }
        }

        // Méthode utilitaire pour la désérialisation
        private Document CreerDocumentDepuisCsv(string ligne)
        {
            // Gérer les erreurs de format (Partie 2.2)
            string[] parties = ligne.Split(Separateur);
            if (parties.Length < 6)
            {
                throw new FormatException("Ligne CSV incomplète ou mal formatée.");
            }

            string type = parties[0];
            // L'ID est ignoré car l'examen demande de générer un nouvel ID (Guid.NewGuid()) lors de la création
            // string id = parties[1]; 
            string titre = parties[2];
            string auteur = parties[3];

            if (!int.TryParse(parties[4], out int annee))
            {
                throw new FormatException("L'année n'est pas un nombre entier valide.");
            }

            // Utilisation de InvariantCulture pour lire les doubles, car c'est ce qui a été utilisé pour l'écriture
            var culture = System.Globalization.CultureInfo.InvariantCulture;

            switch (type)
            {
                case "Livre":
                    if (!int.TryParse(parties[5], out int nombrePages))
                    {
                        throw new FormatException("Le nombre de pages n'est pas un nombre entier valide pour un Livre.");
                    }
                    return new Livre(titre, auteur, annee, nombrePages);

                case "Magazine":
                    if (!int.TryParse(parties[5], out int numero))
                    {
                        throw new FormatException("Le numéro n'est pas un nombre entier valide pour un Magazine.");
                    }
                    return new Magazine(titre, auteur, annee, numero);

                case "DocumentPDF":
                    if (!double.TryParse(parties[5], System.Globalization.NumberStyles.Any, culture, out double tailleEnMo))
                    {
                        throw new FormatException("La taille en Mo n'est pas un nombre valide pour un DocumentPDF.");
                    }
                    return new DocumentPDF(titre, auteur, annee, tailleEnMo);

                default:
                    // Gérer l'erreur : type de document inconnu (Partie 3.2)
                    throw new Exception($"Type de document inconnu : {type}");
            }
        }
    }
}
