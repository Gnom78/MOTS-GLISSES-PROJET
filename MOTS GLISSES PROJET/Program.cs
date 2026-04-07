using MOTS_GLISSES_PROJET;
using System;
using System.Diagnostics.Tracing;

namespace MOTS_GLISSES_PROJET
{
    internal class Program
    {
        //Par Victor Hamon et Lola-Rose Herbel-Morin
        static void Main(string[] args)
        {          

            bool continuer = true;
            while (continuer)
            {
                
                // initialisation du plateau et des lettres 
                Plateau plat = new Plateau("Plateau.txt", "Lettre.txt");
                plat.ToRead("Lettre.txt");
                string[,] TabLettre = plat.Lettre;
                Dictionnaire dictionnaire = null;
                string nomFichierLangue = "Mots_Français.txt";

                Console.ForegroundColor = ConsoleColor.Blue;
                AffichageCentre("============================================================================================");
                Console.WriteLine();
                AffichageCentre("Bienvenue dans le jeu des  ");
                Console.WriteLine();
                AffichageCentre(@" __  __  _____  ____  ___     ___  __    ____  ___  ___  ____  ___ ");
                AffichageCentre(@"(  \/  )(  _  )(_  _)/ __)   / __)(  )  (_  _)/ __)/ __)( ___)/ __)");
                AffichageCentre(@" )    (  )(_)(   )(  \__ \  ( (_-. )(__  _)(_ \__ \\__ \ )__) \__ \");
                AffichageCentre(@"(_/\/\_)(_____) (__) (___/   \___/(____)(____)(___/(___/(____)(___/");
                Console.WriteLine();

                AffichageCentre("Par Victor Hamon et Lola-Rose Herbel-Morin");
                Console.WriteLine();
                AffichageCentre("============================================================================================");
                Console.ResetColor();



                char choix = ' ';
                int index_choix = 0;
                do
                {
                    if (index_choix > 0)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Choix invalide, veuillez réessayer.");
                        choix = Console.ReadKey(true).KeyChar;
                        Console.Write(choix);
                        Thread.Sleep(500);
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Si vous souhaitez jouer avec un plateau aléatoire, entrez 1.");
                        Console.WriteLine("Si vous souhaitez jouer avec un plateau choisi, entrez 2.");
                        Console.WriteLine("Si vous souhaitez quitter le jeu, entrez 3.");
                        Console.WriteLine();
                        choix = Console.ReadKey(true).KeyChar;
                        Console.WriteLine(choix);
                        Thread.Sleep(500);
                    }

                    index_choix++;

                } while (choix != '1' && choix != '2' && choix != '3' && choix != '4');

                Console.Clear();




                if (choix == '2')
                {
                    Console.WriteLine("Initialisation du plateau préparé a l'avance : Test.csv");
                    //plat.Plat = plat.ToRead("Lettre.txt");
                    plat.Plat = plat.ToRead("Test.csv");
                    //plat.Plat = plat.ToRead("Test.csv");

                }


                if (choix == '1' || choix == '2')
                {
                    Console.WriteLine("Souhaitez vous choisir le temps de jeu et de tour ? (O/N)");

                    TimeSpan tPartie = TimeSpan.FromSeconds(300); // temps de partie par défaut 5 minutes
                    TimeSpan tTour = TimeSpan.FromSeconds(30); // temps par tour par défaut 30 secondes

                    if (Console.ReadKey(true).KeyChar == 'O')
                    {
                        Console.WriteLine("Entrez le temps de jeu total en minutes : ");
                        int temps_jeu = int.Parse(Console.ReadLine());
                        tPartie = TimeSpan.FromSeconds(temps_jeu * 60);
                        Console.WriteLine("Entrez le temps par tour en secondes : ");
                        int temps_tour = int.Parse(Console.ReadLine());
                        tTour = TimeSpan.FromSeconds(temps_tour);
                        Thread.Sleep(500);
                    }


                    //Console.WriteLine();
                    //Console.Clear();
                    // Pour les langues
                    Console.WriteLine("Souhaitez vous changer la langue du jeu ? (O/N)");
                    if (Console.ReadKey(true).KeyChar == 'O')
                    {
                        Console.WriteLine("Numéro correspondant à la langue du le jeu : \n 1 : Francais \n 2 : Anglais \n 3 : Italien ");
                        string langue = "";
                        int num_langue;
                        bool valide;

                        do
                        {
                            Console.WriteLine("Entrez une numéro valide pour la langue souhaitée");
                            langue = Console.ReadLine();
                            valide = int.TryParse(langue, out num_langue);
                        } while (!(num_langue > 0) || !(num_langue < 4) || !valide);

                        switch (num_langue)
                        {
                            case 1:
                                {
                                    nomFichierLangue = "Mots_Français.txt";
                                    break;
                                }
                            case 2:
                                {
                                    nomFichierLangue = "Mots_Anglais.txt";
                                    break;
                                }
                            case 3:
                                {
                                    nomFichierLangue = "Mots_Italien.txt";
                                    break;
                                }
                        }

                    }

                    Console.Clear();

                    //Création des dictionnaires de la langue selectionnée et des joueurs
                    dictionnaire = new Dictionnaire(nomFichierLangue);

                    //Console.Clear();

                    // Création des jouers
                    Console.Write("Joueur 1, ");
                    Joueur joueur1 = new Joueur();
                    Jeu jeu1 = new Jeu(dictionnaire, plat, joueur1, tTour, tPartie);

                    Console.Write("Joueur 2, ");
                    Joueur joueur2 = new Joueur();
                    Jeu jeu2 = new Jeu(dictionnaire, plat, joueur2, tTour, tPartie);


                    while (jeu1.PartieFinie) // continue tant que la partie n'est pas finie
                    {
                        Console.Clear();

                        Console.WriteLine(plat.toString());
                        Console.WriteLine(joueur1.Nom + " : " + joueur1.Score + " - " + joueur2.Score + " : " + joueur2.Nom);
                        Console.WriteLine();
                        plat.Maj_Plateau(jeu1.Tour());
                   
                        Console.WriteLine();

                        Console.Clear();

                        Console.WriteLine(plat.toString());
                        Console.WriteLine(joueur1.Nom + " : " + joueur1.Score + " - " + joueur2.Score + " : " + joueur2.Nom);
                        Console.WriteLine();
                        plat.Maj_Plateau(jeu2.Tour());
                        


                    }

                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Fin de la partie !");
                    Console.ResetColor();
                    if(joueur1.Score > joueur2.Score) Console.WriteLine("Le gagnant est "+joueur1.Nom + " avec "+joueur1.Score+" points");
                    else if (joueur1.Score < joueur2.Score) Console.WriteLine("Le gagnant est " + joueur2.Nom + " avec " + joueur2.Score + " points");
                    else Console.WriteLine("Egalité, bravo aux 2 joueurs ! ");
                        Console.WriteLine("Appuyez sur une touche pour quitter.");
                    Console.ReadKey(true);
                    

                }


                else if (choix == '3')
                {
                    continuer = false;   
                }

                else
                {
                    Console.WriteLine("Choix invalide, veuillez réessayer.");
                }


                
                static void AffichageCentre(string text) // fonction qui permet de centrer le texte sur la console 
                {
                    int taille = Console.WindowWidth; // permet de connaitre la taille de la console
                    int milieu = (taille - text.Length) / 2;  // trouve le milieu
                    if (milieu > 0)
                        Console.SetCursorPosition(milieu, Console.CursorTop); // place le curseur au milieu

                    Console.WriteLine(text);
                }
                Console.Clear();
            }
            
        }     

    }

}

          

        
