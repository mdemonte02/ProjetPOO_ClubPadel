namespace ProjetPOOPadel.Models;

public class Reservation
{
    public Membre Membre { get; set; }
    public Terrain Terrain { get; set; }
    public DateTime DateReservation { get; set; }
    public int DureeHeures { get; set; }

    public Reservation(
        Membre membre,
        Terrain terrain,
        DateTime dateReservation,
        int dureeHeures)
    {
        Membre = membre;
        Terrain = terrain;
        DateReservation = dateReservation;
        DureeHeures = dureeHeures;

        Terrain.EstDisponible = false;
    }

    public void AfficherInfos()
    {
        Console.WriteLine(
            $"{Membre.Prenom} {Membre.Nom} a réservé le terrain {Terrain.Numero} le {DateReservation:dd/MM/yyyy} pour {DureeHeures}h."
        );
    }
}