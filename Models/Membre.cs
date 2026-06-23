namespace ProjetPOOPadel.Models;

public class Membre : Personne
{
    public string Niveau { get; set; }


    public Membre(
        string nom,
        string prenom,
        int age,
        string niveau)

        : base(
            nom,
            prenom,
            age)
    {
        Niveau = niveau;
    }


    public override void AfficherInfos()
    {
        Console.WriteLine(
            $"{Prenom} {Nom} - Niveau {Niveau}"
        );
    }
}