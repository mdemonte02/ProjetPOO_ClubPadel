namespace ProjetPOOPadel.Models;

public class Abonnement
{
    public Membre Membre { get; set; }
    public string Type { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public double Prix { get; set; }

    public Abonnement(
        Membre membre,
        string type,
        DateTime dateDebut,
        DateTime dateFin,
        double prix)
    {
        Membre = membre;
        Type = type;
        DateDebut = dateDebut;
        DateFin = dateFin;
        Prix = prix;
    }

    public void AfficherInfos()
    {
        Console.WriteLine(
            $"{Membre.Prenom} {Membre.Nom} - Abonnement {Type} - Du {DateDebut:dd/MM/yyyy} au {DateFin:dd/MM/yyyy} - {Prix}€"
        );
    }
}