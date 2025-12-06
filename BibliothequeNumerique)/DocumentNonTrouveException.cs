using System;

namespace BibliothequeNumerique
{
    // Exception personnalisée pour la gestion des documents non trouvés (Partie 2.1)
    public class DocumentNonTrouveException : Exception
    {
        public DocumentNonTrouveException() : base("Le document spécifié n'a pas été trouvé.") { }
        public DocumentNonTrouveException(string message) : base(message) { }
        public DocumentNonTrouveException(string message, Exception inner) : base(message, inner) { }
    }
}
