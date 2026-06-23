namespace ProjetPOOPadel.Models;

public abstract class Paiement
{
    public Membre Membre { get; set; }
    public double Montant { get; set; }
    public string MoyenPaiement { get; set; }
    public DateTime DatePaiement { get; set; }

    public Paiement(
        Membre membre,
        double montant,
        string moyenPaiement)
    {
        Membre = membre;
        Montant = montant;
        MoyenPaiement = moyenPaiement;
        DatePaiement = DateTime.Now;
    }

    public abstract void EffectuerPaiement();

    public void AfficherInfos()
    {
        Console.WriteLine(
            $"{Membre.Prenom} {Membre.Nom} - {Montant}€ - {MoyenPaiement} - {DatePaiement:dd/MM/yyyy}"
        );
    }
}