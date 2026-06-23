namespace ProjetPOOPadel.Models;

public class Cours
{
    public string Nom { get; set; }

    public Coach Coach { get; set; }

    public Terrain Terrain { get; set; }

    public DateTime DateCours { get; set; }

    public int DureeHeures { get; set; }

    public Cours(
        string nom,
        Coach coach,
        Terrain terrain,
        DateTime dateCours,
        int dureeHeures)
    {
        Nom = nom;
        Coach = coach;
        Terrain = terrain;
        DateCours = dateCours;
        DureeHeures = dureeHeures;
    }

    public void AfficherInfos()
    {
        Console.WriteLine(
            $"Cours : {Nom} | Coach : {Coach.Prenom} {Coach.Nom} | Terrain : {Terrain.Numero} | Date : {DateCours:dd/MM/yyyy} | Durée : {DureeHeures}h"
        );
    }
}