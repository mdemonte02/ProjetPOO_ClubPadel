namespace ProjetPOOPadel.Models;

public class PaiementVirement : Paiement
{
    public PaiementVirement(Membre membre, double montant)
        : base(membre, montant, "Virement")
    {
    }

    public override void EffectuerPaiement()
    {
        Console.WriteLine($"Paiement de {Montant}€ effectué par virement.");
    }
}