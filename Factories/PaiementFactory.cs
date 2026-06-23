using ProjetPOOPadel.Models;

namespace ProjetPOOPadel.Factories;

public static class PaiementFactory
{
    public static Paiement CreerPaiement(
        string type,
        Membre membre,
        double montant)
    {
        if (type == "Carte")
        {
            return new PaiementCarte(membre, montant);
        }
        else if (type == "Cash")
        {
            return new PaiementCash(membre, montant);
        }
        else if (type == "Virement")
        {
            return new PaiementVirement(membre, montant);
        }
        else
        {
            throw new Exception("Type de paiement inconnu.");
        }
    }
}