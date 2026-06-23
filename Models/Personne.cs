namespace ProjetPOOPadel.Models;

public class Personne
{
    public string Nom { get; set; }

    public string Prenom { get; set; }

    public int Age { get; set; }


    public Personne(
        string nom,
        string prenom,
        int age)
    {
        Nom = nom;
        Prenom = prenom;
        Age = age;
    }


    public virtual void AfficherInfos()
    {
        Console.WriteLine(
            $"{Prenom} {Nom} - {Age} ans"
        );
    }
}