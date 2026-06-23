namespace ProjetPOOPadel.Models;

public class PaiementCarte : Paiement
{
    public PaiementCarte(Membre membre, double montant)
        : base(membre, montant, "Carte")
    {
    }

    public override void EffectuerPaiement()
    {
        Console.WriteLine($"Paiement de {Montant}€ effectué par carte.");
    }
}