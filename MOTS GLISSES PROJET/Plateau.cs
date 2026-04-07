using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MOTS_GLISSES_PROJET
{
    internal class Plateau
    {
        private string[,] plat;
        private string[,] lettre;

        
        public Plateau(string nomFichier, string fichierlettre)
        {
            this.lettre = ToRead(fichierlettre);
            this.plat = CreationTableau(nomFichier, fichierlettre, 8, 8);
            ToFile(nomFichier);
 
        }

        public Plateau(string nomFichier, string fichierlettre, int L, int l)
        {
            this.lettre = ToRead(fichierlettre);
            this.plat = CreationTableau(nomFichier, fichierlettre, 8, 8);
            ToFile(nomFichier);

        }



        public string[,] Plat
        {
            get {  return this.plat; }
            set { this.plat = value; }
        }

        public string[,] Lettre
        {
            get { return this.lettre; }

        }

        public string[,] NomFile
        {
            get { return NomFile; }
        }

        /// <summary>
        /// sauvegarde l'instance du plateau dans un fichier en respectant la structure précisée ci-dessus
        /// </summary>
        /// <param name="nomfile"></param> nom du fichier dans lequel sauvegarder le plateau
        public void ToFile(string nomfile)
        { 
            string chaineTab= "";
            for (int i = 0; i < this.plat.GetLength(0); i++)
            {
                for (int j = 0; j < this.plat.GetLength(1); j++)
                {
                    chaineTab = chaineTab + this.plat[i, j].ToString() + ";";   // sépare les lettres par un ; dans le fichier
                }
                chaineTab = chaineTab + this.plat[i, this.plat.GetLength(1) - 1].ToString(); // dernier élément de la ligne sans ;
                chaineTab = (chaineTab + "\n"); 
            }
            File.WriteAllText(nomfile, chaineTab); 
        }


        /// <summary>
        /// retourne une chaîne de caractères qui décrit le plateau (grille)
        /// </summary>
        /// <returns>la chaine de caractères représentant le plateau</returns>  
        public string toString() 
        {
            if (this.plat == null) return "Il n'y a pas de tableau.";
            else
            {
                string chaineTab = "";
                for (int i = 0; i < plat.GetLength(0); i++)
                {
                    for (int j = 0; j < plat.GetLength(1); j++)
                    {
                        chaineTab += "-----";
                    }
                     chaineTab += "\n";
                    chaineTab += "|";
                    for (int j = 0; j < plat.GetLength(1); j++)
                    {
                        chaineTab += " " + this.plat[i, j] + " | ";
                    }
                    chaineTab += "\n";
                }
                for (int j = 0; j < plat.GetLength(1); j++)
                {
                    chaineTab += "-----";
                }
                return chaineTab;

            }
        }


        /// <summary>
        /// instancie un plateau à partir d'un fichier
        /// </summary>
        /// <param name="nomFile"></param> nom du fichier à lire
        /// <returns>retourne le tableau de chaînes de caractères lu dans le fichier</returns> 
        public string[,] ToRead(string nomFile)  //qui instancie un plateau à partir d’un fichier
        {
            string[] lignesFichier = File.ReadAllLines(nomFile);
            //les dimensions du tableau à créer en comptant le nombre de ligne + element par lignes du .txt 
            int l = lignesFichier.Length;
            int L = (lignesFichier[0].Split(';')).Length;
            // l = nb lignes et L = nb colonnes

            string[,] plateau = new string[l, L];       //initialisation du tableau de la bonne dimension

            int i = 0;
            foreach (string ligne in lignesFichier)
            {
                string[] partie = ligne.Split(';');

                for (int j = 0; j < L; j++)
                {
                    plateau[i, j] = partie[j];      // chaque element de la matrice est rempli avec les éléments ordonnés lus dans le fichier
                }   
                i++;
            }
            return plateau;
        }

        /// <summary>
        /// détermine si le plateau est vide (toutes les cases sont des espaces)
        /// </summary>
        /// <returns>retourne true si le plateau est vide, false sinon</returns> 
        public bool PlateauVide()
        {
            for (int i = 0; i < this.plat.GetLength(0); i++)
            {
                for (int j = 0; j < this.plat.GetLength(1); j++)
                {
                    if (this.plat[i, j] != " ") return false;
                    
                }
            }
            return true;
        }

        /// <summary>
        /// crée un tableau de chaînes de caractères représentant le plateau en respectant les contraintes de répartition des lettres aléatoirement placées. 
        /// Les lettres sont choisies en fonction de leur fréquence d'apparition.
        /// </summary>
        /// <param name="nomFile"></param> nom du fichier dans lequel sauvegarder le plateau
        /// <param name="lettres"></param> nom du fichier contenant les lettres et leur fréquence
        /// <param name="l"></param> nombre de lignes
        /// <param name="L"></param> nombre de colonnes
        /// <returns>retourne le tableau de chaînes de caractères représentant le plateau, coplété avec les lettres aléatoires</returns> 
        public string[,] CreationTableau(string nomFile, string lettres,int l,int L) 
        {
            
            Random r = new Random();
            string[,] plat = new string[l, L];
            
                for (int i = 0; i < plat.GetLength(0); i++)
                {
                    for (int j = 0; j < plat.GetLength(1); j++)
                    {
                        bool flag = true;
                        while (flag)
                        {
                            int nb_aleatoire = r.Next(0, 26); 
                            if (Convert.ToInt32(this.lettre[nb_aleatoire, 1]) != 0)  // vérifie que la lettre peut encore être utilisée (fréquence > 0)
                            {
                                plat[i, j] = this.lettre[nb_aleatoire, 0];
                                lettre[nb_aleatoire, 1] = Convert.ToString(Convert.ToInt32(this.lettre[nb_aleatoire, 1]) - 1);  //mise à jour de la fréquence de la lettre utilisée
                                flag = false;
                            }
                        }
                    }
                }
            return plat;
        }


        /// <summary>
        /// cherche un mot sur le plateau en partant de la ligne du bas et en suivant les règles de déplacement. Retourne la liste des positions des lettres du mot si trouvé. Si le mot n'est pas toruvé, la fonction retourne null.
        /// Appelle la fonction récursive RechercheLettre. 
        /// </summary> 
        /// <param name="mot"></param> mot à chercher
        /// <returns>retourne la liste des positions des lettres du mot si trouvé, sinon retourne null</returns> 
        public List<int[]> Recherche_Mot(string mot)
        {
            List<int[]> positions = new List<int[]>();
            bool motTrouve = false;

 
                mot = mot.ToUpper();

                int ligne = plat.GetLength(0) - 1;     
                int colonne = plat.GetLength(1) ;


                for (int y = 0; y < colonne && motTrouve == false && mot != null && mot.Length > 1; y++)
                {
                    if (Convert.ToChar(plat[ligne, y]) == mot[0])       // cherche la première lettre du mot sur la ligne du bas
                    {
                        positions.Clear();  // réinitialise la liste des positions, parce que parcours toute la ligne du bas (plusieurs possibilités pour la première lettre)
                        int[] positionInitiale = {ligne, y};
                        positions.Add(positionInitiale);        // ajoute la position de la première lettre à la liste

                        if (RechercheLettre(mot, positionInitiale, positions))
                        {
                            motTrouve = true;
                        }
                    }
                }
            

            if (motTrouve == false)
            {
                positions = null;
                Console.WriteLine("Le mot n'est pas sur le plateau ou la première lettre du mot ne se situe pas sur la ligne du bas.");
            }
            

            return positions;
        }

        /// <summary>
        /// recherche récursive les lettres autour de la première lettre. Met a jour la liste des positions lorsqu'un mot complet est trouvé. Vérifie que le mot n'a pas déjà été trouvé
        /// </summary>
        /// <param name="mot"></param> mot cherché
        /// <param name="positionAvant"></param> position de la lettre précédente (d'abord la première lettre, puis la suivante... jusqu'à la dernière.
        /// <param name="positions"></param> liste de tableaux, qui contient toutes les positions des lettres déjà trouvées
        /// <param name="index"></param> index de la lettre cherchée (deuxième, troisième... jusqu'à la dernière lettre). Initialisé à 1 (deuxième lettre) parce que la 1ere lettre déjà trouvée
        /// <returns>retourne si le mot est trouvé ou non</returns> 
        public bool RechercheLettre(string mot, int[] positionAvant, List<int[]> positions, int index = 1)
        {
            if (index >= mot.Length)
            {
                return true; // Toutes les lettres du mot ont été trouvées : fin de la recherche
            }

            for (int dirX = -1; dirX <= 0; dirX++)      // directions possibles pour vertical (x =  0 ou 1)
            {
                for (int dirY = -1; dirY <= 1; dirY++)  // directions possibles pour horizontal (y = -1, 0 ou 1)
                {
                    if (dirX == 0 && dirY == 0)         // ignorer le cas où il n'y a pas de déplacement (coordonnnées = lettre précédente)
                        continue;

                    int x = positionAvant[0] + dirX;    // coordonnée x de la nouvelle position à vérifier (parcourt les possibilités de déplacement)
                    int y = positionAvant[1] + dirY;    // coordonnée y de la nouvelle position à vérifier

                    if (x >= 0 && x < plat.GetLength(0) && y >= 0 && y < plat.GetLength(1))     //regarde si la nouvelle position est dans les limites du plateau
                    {
                        if (Convert.ToChar(plat[x, y]) == mot[index])
                        {
                            bool dejaTrouve = false;        // indique si la position a déjà été utilisée

                            foreach (int[] pos in positions)        // parcourt les positions déjà utilisées (liste des positions)
                            {
                                if (pos[0] == x && pos[1] == y)     // vérifie si la position n'a pas déjà été utilisée
                                {
                                    dejaTrouve = true; 
                                    break;      // sort de la boucle si déjà trouvé et continue avec la prochaine position
                                }
                            }

                            if (!dejaTrouve)
                            {
                                int[] nPosition = { x, y };
                                positions.Add(nPosition);   // si pas encore trouvé, on ajoute la position à la liste

                                if (RechercheLettre(mot, nPosition, positions, index + 1))      // appel récursif : cherche la lettre suivante 
                                {
                                    return true;  // le reste du mot a été trouvé : on remonte le succès
                                }

                                positions.Remove(nPosition);
                            }
                        }
                    }
                }
            }

            return false;
        }


        /// <summary>
        /// met à jour le plateau en supprimant les lettres du mot trouvé et en faisant descendre les lettres au-dessus des cases vides
        /// </summary>
        /// <param name="liste"></param> liste des positions des lettres du mot trouvé grace à la fonction Recherche_Mot
        public void Maj_Plateau(List<int[]> liste) //qui permet de mettre à jour la matrice en fonction du mot au préalable trouvé type d'entrée : liste de tab avec les coordonnées des lettres du mot
        {
            // remplacer les cases du mots par des vides
            if (liste != null && liste.Count > 0)
            {
                for (int i = 0; i < liste.Count; i++)
                {
                    int l = liste[i][0];        // x de la i-ème lettre du mot
                    int c = liste[i][1];        // y de la i-ème lettre du mot
                    this.plat[l, c] = " ";      // remplace la lettre par un espace

                }

                // faire descendre les lettre qui sont au dessus de la case vide

                for (int j = 0; j < plat.GetLength(1); j++) // on parcours les colonnes
                {

                    for (int k = plat.GetLength(0) - 1; k > 0; k--) // on parcours les lignes de la colonne pour voir si il y a un vide (on commence par le bas)
                    {
                        bool CasesDessusVides = false;

                        for (int h = k - 1; h > 0; h--)
                        {
                            if (this.plat[h, j] != " ") CasesDessusVides = true;
                        }

                        while (this.plat[k, j] == " " && CasesDessusVides)
                        {
                            for (int m = k; m > 0; m--)  // on reparcours la colonne de k ( case vide ) à la longueur de la colonne pour décalrer les elements de 1 vers le bas
                            {
                                this.plat[m, j] = this.plat[m - 1, j];

                            }
                            this.plat[0, j] = " "; // mettre un vide sur la case du haut
                        }
                    }
                }
            }
        }
    }
}