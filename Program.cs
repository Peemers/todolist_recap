using System;
using System.Collections.Generic;
using ToDoList_recap_struct;
using ToDoList_recap_struct.enums;
using ToDoList_recap_struct.Method;

class Program
{
    static void Main(string[] args)
    {
        List<Taches> liste_De_Tache = new List<Taches>();

        liste_De_Tache.Add(new Taches { titre = "faire les courses", description = "Ne pas oublier le PQ !", Tache_St = Taches_Statut.EnAttente, DateDeCreation = new DateTime(2025, 12, 23) });
        liste_De_Tache.Add(new Taches { titre = "Sortir les poubelles", description = "Attention sortir le jeudi soir après 19h", Tache_St = Taches_Statut.EnAttente, DateDeCreation = new DateTime(2025, 11, 12) });
        liste_De_Tache.Add(new Taches { titre = "Allez chez le coiffeur", description = "Le 21/12/25", Tache_St = Taches_Statut.Terminee, DateDeCreation = new DateTime(2025, 11, 21) });
        liste_De_Tache.Add(new Taches { titre = "test", description = "Le 21/12/25", Tache_St = Taches_Statut.EnCours, DateDeCreation = new DateTime(2025, 11, 21) });
        liste_De_Tache.Add(new Taches { titre = "test1", description = "Le 21/12/25", Tache_St = Taches_Statut.EnAttente, DateDeCreation = new DateTime(2025, 11, 21) });
        liste_De_Tache.Add(new Taches { titre = "test2", description = "Le 21/12/25", Tache_St = Taches_Statut.Terminee, DateDeCreation = new DateTime(2025, 11, 21) });

        Console.WriteLine("Bienvenue sur cette ToDoList :)");

        while (true)
        {
            Console.WriteLine("++ Gestionnaire de tâches ++");
            Console.WriteLine("-- Choisissez votre Menu --");
            Console.WriteLine("(1) - Afficher toutes les tâches");
            Console.WriteLine("(2) - Ajouter une nouvelle tâche");
            Console.WriteLine("(3) - Modifier le statut d'une tâche");
            Console.WriteLine("(4) - Supprimer une tâche");
            Console.WriteLine("(5) - Rechercher une tâche");
            Console.WriteLine("(6) - Afficher les statistiques");
            Console.WriteLine("(0) - Pour quitter");
            Console.WriteLine("Votre choix : ");
            
            
            string input = Console.ReadLine()!;

            if (input == "0")
            {
                Console.Clear();   
                break;   
            }   
   
            if (input != "1" && input != "2" && input != "3" && input != "4" && input != "5" && input != "6" && input != "0")
            {
                Console.WriteLine("ATTENTION choisissez un numero valide \n");
            }

            switch (input)
            {
                case "1":

                    Method.AfficherTaches(liste_De_Tache);
                    break;
                
                case "2":

                    Method.AjouterTache(liste_De_Tache);
                    break;

                case "3":

                    Method.ModifierStatut(liste_De_Tache);
                    break;

                case "4":

                    Method.SupprimerTache(liste_De_Tache);
                    break;

                case "5":

                    Method.RechercherTache(liste_De_Tache);
                    break;

                case "6":

                    Method.StatisticTache(liste_De_Tache); 
                    break;
            }
        }
    }
}