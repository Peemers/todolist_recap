using ToDoList_recap_struct.enums;
using System;
using System.Collections.Generic;

namespace ToDoList_recap_struct.Method;

public static class Method
{
    public static void AfficherTaches(List<Taches> liste_De_Tache)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Voici toutes vos tâches : \n");

            if (liste_De_Tache.Count == 0)
            {
                Console.WriteLine("Pas de tâche dans votre liste\n");
            }
            else
            {
                foreach (var l in liste_De_Tache)
                {
                    Console.WriteLine($"Tâche : {l.titre}\nDéscription : {l.description}\nStatut : {l.Tache_St}\nCréée le : {l.DateDeCreation}\n");
                }
            }

            Console.WriteLine("(Q/q) - Retour au menu");
            string quitterInput = Console.ReadLine()!;

            if (quitterInput == "q" || quitterInput == "Q")
            {
                Console.Clear();
                break;
            }
        }
    }
    public static void AjouterTache(List<Taches> liste_De_Tache)
    {
        bool check = false;

        string tInput = "";
        string noEspace = "";
        string dInput = "";

        while (check == false)
        {
            Console.Clear();
            Console.WriteLine(" ++Ajout d'une nouvelle tâche++");
            Console.WriteLine("--Inserez obligatoirement le titre de la tâche (3 caracteres minimum--)");
            tInput = Console.ReadLine()!;
            noEspace = tInput.Replace(" ", "");

            if (noEspace.Length < 3)
            {
                Console.WriteLine("3 caracteres minimum svp");
                continue;
            }
            else check = true;

            Console.WriteLine("--Inserez votre déscription (Facultatif)--");
            dInput = Console.ReadLine()!;
            if (dInput == "")
            {
                dInput = "Pas de déscription";
            }
        }
        liste_De_Tache.Add(new Taches { titre = tInput, description = dInput, Tache_St = Taches_Statut.EnAttente, DateDeCreation = DateTime.Now });
    }
    public static void ModifierStatut(List<Taches> liste_De_Tache)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("++ Modification du statut de vos tâches ++ \n");

            for (int i = 0; i < liste_De_Tache.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] - {liste_De_Tache[i].titre}\nDéscription : {liste_De_Tache[i].description}\nStatut : {liste_De_Tache[i].Tache_St} <--\n");
            }

            Console.WriteLine("-- Choisissez une tâche pour modifier son statut --");
            Console.WriteLine("(Q/q) - Retour au menu");

            string quitterInput = Console.ReadLine()!;

            if (quitterInput == "q" || quitterInput == "Q")
            {
                Console.Clear();
                break;
            }

            int choixUtilisateur;
            if (int.TryParse(quitterInput, out choixUtilisateur))
            {
                int index = choixUtilisateur - 1;

                if (index >= 0 && index < liste_De_Tache.Count)
                {
                    Console.Clear();
                    Console.WriteLine($"Tâche : {liste_De_Tache[index].titre}\nStatut : {liste_De_Tache[index].Tache_St}\n");
                    Console.WriteLine("1 - En Attente");
                    Console.WriteLine("2 - En Cours");
                    Console.WriteLine("3 - Terminée");

                    string statutInput = Console.ReadLine()!;

                    var tache = liste_De_Tache[index];

                    if (statutInput == "1")
                    {
                        tache.Tache_St = Taches_Statut.EnAttente;
                    }
                    else if (statutInput == "2")
                    {
                        tache.Tache_St = Taches_Statut.EnCours;
                    }
                    else if (statutInput == "3")
                    {
                        tache.Tache_St = Taches_Statut.Terminee;
                    }

                    liste_De_Tache[index] = tache;

                    Console.Clear();
                    Console.WriteLine("Statut mis à jour\n");
                }
            }
            else
            {
                Console.WriteLine("Entrée non numérique");
            }
        }
    }
    public static void SupprimerTache(List<Taches> liste_De_Tache)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("++ Suppression de tâche dans la liste ++ \n");


            for (int i = 0; i < liste_De_Tache.Count; i++)
            {
                Console.WriteLine($" ({i + 1}) - {liste_De_Tache[i].titre} \n Déscription : {liste_De_Tache[i].description} \n Statut : {liste_De_Tache[i].Tache_St} \n");
            }

            Console.WriteLine("--Choisissez une tâche pour la supprimer-- \n");
            Console.WriteLine("(Q/q) - Retour au menu");

            string quitterInput = Console.ReadLine()!;

            if (quitterInput == "q" || quitterInput == "Q")
            {
                Console.Clear();
                break;
            }

            int choix;

            if (int.TryParse(quitterInput, out choix) && choix >= 1 && choix <= liste_De_Tache.Count)
            {
                int indexReel = choix - 1;

                Console.Clear();
                Console.WriteLine($"Supprimer la tâche : {liste_De_Tache[indexReel].titre}\n Statut : {liste_De_Tache[indexReel].Tache_St}\n");

                Console.WriteLine("Confirmer la suppression ? (O/N)");
                string confirmation = Console.ReadLine()!;

                if (confirmation == "o" || confirmation == "O")
                {
                    liste_De_Tache.RemoveAt(indexReel);
                    Console.WriteLine("Tâche supprimée");
                }
                else
                {
                    Console.WriteLine("Suppression annulée");
                }

                Console.WriteLine("Appuyez sur Entrée pour continuer...");
                Console.ReadLine();
            }
        }
    }

    public static void RechercherTache(List<Taches> liste_De_Tache)
    {
        Console.Clear();
        while (true)
        {
            bool trouve = false;
            Console.WriteLine("++ Recherche d'une tâche++");
            Console.WriteLine("--Veuillez notez un mot clé pour votre recherche ou q/Q pour quitter--");
            string quitterInput = Console.ReadLine()!;

            if (quitterInput == "q" || quitterInput == "Q")
            {
                Console.Clear();
                break;
            }

            for (int i = 0; i < liste_De_Tache.Count; i++)
            {

                if (liste_De_Tache[i].titre.Contains(quitterInput))
                {                    
                    Console.WriteLine($"Voici les occurences : \n\n Nom de la tâche : {liste_De_Tache[i].titre} \n Déscription : {liste_De_Tache[i].description} \n Statut : {liste_De_Tache[i].Tache_St} \n Date de cr éation : {liste_De_Tache[i].DateDeCreation} \n \n ");
                    trouve = true;
                }

            }
            if (!trouve)
            {
                Console.WriteLine("\n\nPas d'occurence trouvée \n\n");
            }
        }
    }
    public static void StatisticTache(List<Taches> liste_De_Tache)
    {
        while (true)
        {
            Console.Clear();
            int finish = 0;
            int enCours = 0;
            int enAttente = 0;
            double pourcentage;
            double pourcentage2;
            double pourcentage3;
            string quitterInput = "";

            foreach (var t in liste_De_Tache)
            {
                if (t.Tache_St == Taches_Statut.Terminee)
                {
                    finish++;
                }
                if (t.Tache_St == Taches_Statut.EnCours)
                {
                    enCours++;
                }
                if (t.Tache_St == Taches_Statut.EnAttente)
                {
                    enAttente++;
                }
            }
            pourcentage = ((double)finish / (double)liste_De_Tache.Count) * 100;
            pourcentage2 = ((double)enCours / (double)liste_De_Tache.Count) * 100;
            pourcentage3 = ((double)enAttente / (double)liste_De_Tache.Count) * 100;

            Console.WriteLine($"{enCours} tâches en cours, soit {pourcentage2:F0} %");
            Console.WriteLine($"{enAttente} tâches en attente, soit {pourcentage3:F0} %");
            Console.WriteLine($"{finish} tâches terminées, soit {pourcentage:F0} %");

            Console.WriteLine("\n--Voici les statistiques de vos tâches--  q/Q pour revenir en arriere");
            quitterInput = Console.ReadLine()!;

            if (quitterInput == "q" || quitterInput == "Q")
            {
                Console.Clear();
                break;
            }
        }
    }
}



