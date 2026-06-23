namespace ProjetPOOPadel.Models;

public class Coach : Personne
{
    public string Specialite { get; set; }

    public Coach(
        string nom,
        string prenom,
        int age,
        string specialite)
        : base(nom, prenom, age)
    {
        Specialite = specialite;
    }

    public override void AfficherInfos()
    {
        Console.WriteLine(
            $"{Prenom} {Nom} - {Age} ans - Spécialité : {Specialite}"
        );
    }
}