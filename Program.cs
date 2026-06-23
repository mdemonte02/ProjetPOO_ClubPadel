using ProjetPOOPadel.Models;
using ProjetPOOPadel.Factories;

List<Membre> membres = new List<Membre>();
List<Reservation> reservations = new List<Reservation>();
List<Paiement> paiements = new List<Paiement>();

Terrain terrain1 = new Terrain(1, "Intérieur");
Terrain terrain2 = new Terrain(2, "Extérieur");

bool continuer = true;

while (continuer)
{
    Console.WriteLine("===== CLUB DE PADEL =====");
    Console.WriteLine("1. Ajouter un membre");
    Console.WriteLine("2. Afficher les membres");
    Console.WriteLine("3. Réserver un terrain");
    Console.WriteLine("4. Afficher les réservations");
    Console.WriteLine("5. Effectuer un paiement");
    Console.WriteLine("6. Afficher les paiements");
    Console.WriteLine("7. Quitter");
    Console.Write("Votre choix : ");

    string choix = Console.ReadLine()!;

    if (choix == "1")
    {
        Console.Write("Nom : ");
        string nom = Console.ReadLine()!;

        Console.Write("Prénom : ");
        string prenom = Console.ReadLine()!;

        Console.Write("Âge : ");
        int age = int.Parse(Console.ReadLine()!);

        Console.Write("Niveau : ");
        string niveau = Console.ReadLine()!;

        Membre membre = new Membre(nom, prenom, age, niveau);

        membres.Add(membre);

        Console.WriteLine("Membre ajouté avec succès !");
    }
    else if (choix == "2")
    {
        if (membres.Count == 0)
        {
            Console.WriteLine("Aucun membre enregistré.");
        }
        else
        {
            foreach (Membre membre in membres)
            {
                membre.AfficherInfos();
            }
        }
    }
    else if (choix == "3")
    {
        if (membres.Count == 0)
        {
            Console.WriteLine("Aucun membre disponible. Ajoutez d'abord un membre.");
        }
        else
        {
            Console.WriteLine("Choisissez un membre :");

            for (int i = 0; i < membres.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {membres[i].Prenom} {membres[i].Nom}");
            }

            Console.Write("Votre choix : ");
            int choixMembre = int.Parse(Console.ReadLine()!);

            Membre membreChoisi = membres[choixMembre - 1];

            List<Terrain> terrains = new List<Terrain>();
            terrains.Add(terrain1);
            terrains.Add(terrain2);

            Console.WriteLine("Choisissez un terrain :");

            for (int i = 0; i < terrains.Count; i++)
            {
                terrains[i].AfficherInfos();
            }

            Console.Write("Numéro du terrain : ");
            int choixTerrain = int.Parse(Console.ReadLine()!);

            Terrain terrainChoisi = terrains[choixTerrain - 1];

            if (terrainChoisi.EstDisponible == false)
            {
                Console.WriteLine("Ce terrain est déjà occupé.");
            }
            else
            {
                Reservation reservation = new Reservation(
                    membreChoisi,
                    terrainChoisi,
                    DateTime.Now,
                    1
                );

                reservations.Add(reservation);

                Console.WriteLine("Réservation créée !");
            }
        }
    }
    else if (choix == "4")
    {
        if (reservations.Count == 0)
        {
            Console.WriteLine("Aucune réservation enregistrée.");
        }
        else
        {
            foreach (Reservation reservation in reservations)
            {
                reservation.AfficherInfos();
            }
        }
    }
    else if (choix == "5")
    {
        if (membres.Count == 0)
        {
            Console.WriteLine("Aucun membre disponible. Ajoutez d'abord un membre.");
        }
        else
        {
            Console.WriteLine("Choisissez un membre :");

            for (int i = 0; i < membres.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {membres[i].Prenom} {membres[i].Nom}");
            }

            Console.Write("Votre choix : ");
            int choixMembre = int.Parse(Console.ReadLine()!);

            Membre membreChoisi = membres[choixMembre - 1];

            Console.Write("Montant : ");
            double montant = double.Parse(Console.ReadLine()!);

            Console.Write("Type de paiement (Carte/Cash/Virement) : ");
            string type = Console.ReadLine()!;

            Paiement paiement = PaiementFactory.CreerPaiement(
                type,
                membreChoisi,
                montant
            );

            paiements.Add(paiement);

            paiement.EffectuerPaiement();

            Console.WriteLine("Paiement enregistré !");
        }
    }
    else if (choix == "6")
    {
        if (paiements.Count == 0)
        {
            Console.WriteLine("Aucun paiement enregistré.");
        }
        else
        {
            foreach (Paiement paiement in paiements)
            {
                paiement.AfficherInfos();
            }
        }
    }
    else if (choix == "7")
    {
        continuer = false;
    }
    else
    {
        Console.WriteLine("Choix invalide.");
    }

    Console.WriteLine();
}