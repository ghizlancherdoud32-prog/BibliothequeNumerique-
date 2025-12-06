using System;

namespace BibliothequeNumerique
{
    // Classe abstraite Document (Partie 1.1)
    public abstract class Document
    {
        public Guid Id { get; set; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public int Annee { get; set; }

        // Constructeur paramétré
        public Document(string titre, string auteur, int annee)
        {
            Id = Guid.NewGuid();
            Titre = titre;
            Auteur = auteur;
            Annee = annee;
        }

        // Méthode abstraite
        public abstract string AfficherDetails();

        // Méthode pour la sérialisation CSV
        public abstract string ToCsv();
    }

    // Classes dérivées (Partie 1.2)
    public class Livre : Document
    {
        public int NombrePages { get; set; } // Propriété spécifique

        public Livre(string titre, string auteur, int annee, int nombrePages)
            : base(titre, auteur, annee)
        {
            NombrePages = nombrePages;
        }

        public override string AfficherDetails()
        {
            return $"[Livre] ID: {Id}\n" +
                   $"  Titre: {Titre}\n" +
                   $"  Auteur: {Auteur}\n" +
                   $"  Année: {Annee}\n" +
                   $"  Pages: {NombrePages}";
        }

        public override string ToCsv()
        {
            // Format: Type;Id;Titre;Auteur;Annee;ProprieteSpecifique
            return $"Livre;{Id};{Titre};{Auteur};{Annee};{NombrePages}";
        }
    }

    public class Magazine : Document
    {
        public int Numero { get; set; } // Propriété spécifique

        public Magazine(string titre, string auteur, int annee, int numero)
            : base(titre, auteur, annee)
        {
            Numero = numero;
        }

        public override string AfficherDetails()
        {
            return $"[Magazine] ID: {Id}\n" +
                   $"  Titre: {Titre}\n" +
                   $"  Auteur: {Auteur}\n" +
                   $"  Année: {Annee}\n" +
                   $"  Numéro: {Numero}";
        }

        public override string ToCsv()
        {
            // Format: Type;Id;Titre;Auteur;Annee;ProprieteSpecifique
            return $"Magazine;{Id};{Titre};{Auteur};{Annee};{Numero}";
        }
    }

    public class DocumentPDF : Document
    {
        public double TailleEnMo { get; set; } // Propriété spécifique

        public DocumentPDF(string titre, string auteur, int annee, double tailleEnMo)
            : base(titre, auteur, annee)
        {
            TailleEnMo = tailleEnMo;
        }

        public override string AfficherDetails()
        {
            return $"[PDF] ID: {Id}\n" +
                   $"  Titre: {Titre}\n" +
                   $"  Auteur: {Auteur}\n" +
                   $"  Année: {Annee}\n" +
                   $"  Taille: {TailleEnMo:F2} Mo";
        }

        public override string ToCsv()
        {
            // Format: Type;Id;Titre;Auteur;Annee;ProprieteSpecifique
            // Utilisation de InvariantCulture pour s'assurer que le point est utilisé comme séparateur décimal dans le fichier CSV
            return $"DocumentPDF;{Id};{Titre};{Auteur};{Annee};{TailleEnMo.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
        }
    }
}
