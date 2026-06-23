namespace ProjetPOOPadel.Models;

public class Terrain
{
    public int Numero { get; set; }

    public string Type { get; set; }

    public bool EstDisponible { get; set; }

    public Terrain(int numero, string type)
    {
        Numero = numero;
        Type = type;
        EstDisponible = true;
    }

    public void AfficherInfos()
    {
        string disponibilite =
            EstDisponible ? "Disponible" : "Occupé";

        Console.WriteLine(
            $"Terrain {Numero} - {Type} - {disponibilite}"
        );
    }
}