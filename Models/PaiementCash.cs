namespace ProjetPOOPadel.Models;

public class PaiementCash : Paiement
{
    public PaiementCash(Membre membre, double montant)
        : base(membre, montant, "Cash")
    {
    }

    public override void EffectuerPaiement()
    {
        Console.WriteLine($"Paiement de {Montant}€ effectué en espèces.");
    }
}