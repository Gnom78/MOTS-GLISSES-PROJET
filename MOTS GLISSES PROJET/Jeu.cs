using MOTS_GLISSES_PROJET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;





using MOTS_GLISSES_PROJET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOTS_GLISSES_PROJET
{
    internal class Jeu
    {
        private Dictionnaire dico;
        private Plateau plat;
        private Joueur joueur;
        private TimeSpan tempsTour; // en secondes
        private TimeSpan tempsPartie; // en secondes
        private DateTime debutPartie;
        private bool partieFinie;

        public Jeu(Dictionnaire dico, Plateau plat, Joueur joueur, TimeSpan tempsTour, TimeSpan tempsPartie)
        {
            this.dico = dico;
            this.plat = plat;
            this.joueur = joueur;
            this.tempsTour = tempsTour;
            this.tempsPartie = tempsPartie;
            this.debutPartie = DateTime.Now;
            this.partieFinie = true;

        }

        public Jeu(Dictionnaire dico, Plateau plat, Joueur joueur)
        {
            this.dico = dico;
            this.plat = plat;
            this.joueur = joueur;
            this.tempsTour = TimeSpan.FromSeconds(60);
            this.tempsPartie = TimeSpan.FromSeconds(300);
            this.debutPartie = DateTime.Now;
            this.partieFinie = true;

        }

        public Dictionnaire Dico
        {
            get { return this.dico; }
        }

        public bool PartieFinie
        {
            get { return this.partieFinie; }
        }

        public Joueur Joueur
        {
            get { return this.joueur; }
            set { this.joueur = value; }
        }

        public Plateau Plateau
        {
            get { return this.plat; }
        }



        public TimeSpan TempsTour
        {
            get { return this.tempsTour; }
        }

        public TimeSpan TempsPartie
        {
            get { return this.tempsPartie; }
        }

        /// <summary>
        /// lance le jeu jusqu'à la fin du temps imparti
        /// </summary>
        public void LancerJeu()
        {
            debutPartie = DateTime.Now;
            

            Console.Clear();
            Console.WriteLine("Lancement de la partie !");

            while (DateTime.Now - debutPartie < tempsPartie)
            {           
                // Si la partie est finie pendant le tour
                if (DateTime.Now - debutPartie >= tempsPartie)
                {
                    partieFinie = false;
                    return;
                }
            }

            partieFinie = false;
        }


        /// <summary>
        /// exécute le tour d'un joueur en demandant un mot, en vérifiant sa validité et en gérant le temps imparti.
        /// </summary>
        /// <returns>la liste des coordoonnées des lettres du mot trouvé ou null si le temps est écoulé</returns> 
        public List<int[]> Tour()
        {
            //Jeu
            DateTime debutTour = DateTime.Now;
            string mot = "";
            List<int[]> liste; // liste des coordonnées des lettres du mot trouvé

            Console.WriteLine("C'est au tour de " + Joueur.Nom + "." + "\nVous avez " + tempsTour.Seconds + " secondes.");

            bool flag;  // mot invalide
            // continue tant que flag vrai, donc tant que le mot n'est pas valide
            do {

                 
                    flag = false;
                    Console.WriteLine("Veuillez entrer un mot.");
                    mot = Console.ReadLine();

                    TimeSpan tempsRestantTour = tempsTour - (DateTime.Now - debutTour);
                    TimeSpan tempsRestantPartie = tempsPartie - (DateTime.Now - debutPartie);
                    liste = plat.Recherche_Mot(mot);
                    
                    if (DateTime.Now - debutPartie >= tempsPartie)  // vérifie temps partie
                    {
                        partieFinie = false;
                        return null;
                    }

                    if (tempsRestantTour.TotalSeconds <= 0)    //vérifie temps tour
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Temps écoulé !");
                        Console.ResetColor();
                        Thread.Sleep(500);
                        return null; // fin du tour
                    }

                    else if (mot.Length < 2)    // vérifie longueur mot
                    {
                        Console.WriteLine("Mot trop court.");
                        flag = true;
                    }

                    else if (!dico.RechDichoRecursif(mot))  // vérifie si mot dans dictionnaire
                    {
                        Console.WriteLine("Mot pas dans le dictionnaire.");
                        flag = true;
                    }

                    else if ( joueur.MotsDejaTrouve(mot))   // vérifie si mot déjà trouvé par le joueur
                    {
                        flag = true;
                        Console.WriteLine("Mot déjà trouvé.");
                    }
                    else if (liste == null || liste.Count == 0)
                    {
                        Console.WriteLine("Mot pas présent sur le plateau.");
                        flag = true;
                    }

            } while (flag);

            if(flag == false)
            {
                MajScore(mot, this.joueur);         // met à jour le score du joueur
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Mot trouvé !");
                Thread.Sleep(500);
                Console.ResetColor();
            }
                
            
            return liste;
    
        }

        /// <summary>
        /// met à jour le score du joueur en fonction du mot trouvé
        /// </summary>
        /// <param name="mot"></param> mot trouvé
        /// <param name="joueur"></param> joueur dont le score doit être mis à jour
        public void MajScore(string mot, Joueur joueur)
        {
            int score = 0;

            mot = mot.ToUpper(); 

            for (int i = 0; i < mot.Length; i++)
            {
                for (int j = 0; j < 26; j++)
                {
                    char lettrePlateau = Convert.ToChar(plat.Lettre[j, 0]); 
                    int valeur = Convert.ToInt32(plat.Lettre[j, 2]);        // valeur de la lettre dans lettre.txt

                    if (lettrePlateau == mot[i])        // ajoute le score de la lettre si elle correspond à une lettre du mot
                    {
                        score += valeur;
                    }
                }
            }

            joueur.Add_Score(score);
        }


    }
}

