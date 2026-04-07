using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOTS_GLISSES_PROJET
{
    internal class Dictionnaire
    {
        private string[] dico;
        private string nomFile;

        public Dictionnaire(string nomFile)
        {
            this.nomFile = nomFile;
            //création de la liste à partir du fichier dictionnaire
            string contenu = File.ReadAllText(nomFile);
            this.dico = contenu.Split(' ');

            Tri_Quicksort();        //tri le dictionnaire dès sa création
        }

        public string[] Dico
        {
            get { return this.dico; }
        }

        public string NomFile
        {
            get { return this.nomFile; }
            set { this.nomFile = value; }
        }

        /// <summary>
        /// chaine de caractère qui renvoie les informations sur le dictionnaire : la langue (français, italien ou anglais) et le nombre de mots commençant par chaque lettre de l'alphabet
        /// </summary>
        /// <returns>retourne une chaîne de caractères décrivant le dictionnaire</returns> 
        public string toString()
        {
            string str = "La langue du dictionnaire est ";

            if (nomFile == "Mots_Anglais.txt")
            {
                str += "en anglais.";
            }
            else if ( nomFile == "Mots_Italien.txt")
            {
                str += "en italien.";
            }
            else if (nomFile == "Mots_Français.txt")
            {
                str += "en français.";
            }
            else
            {
                str += "en français, anglais ou italien.";
            }

            Console.WriteLine();
            string lettre = "abcdefghijklmnopqrstuvwxyz".ToUpper();
            
            int compteur = 0;
            
            for (int i = 0; i < 26; i++)
            {
                compteur = 0;

                foreach (string mot in dico)
                {
                    if (mot.Length > 0) // Vérifie que le mot n'est pas vide
                    {
                        char premiereLettre = mot[0]; // Accède à la première lettre

                        if (premiereLettre == lettre[i]) compteur++;        //si la première lettre correspond, on incrémente le compteur
                    }
                }

                str += "\nNombre de mots commençant par la lettre " + lettre[i] + " : " + compteur + ".";
            }

            return str;
        }


        /// <summary>
        /// tri le dictionnaire avec l'algorithme de tri rapide (quicksort)
        /// </summary>
        /// <param name="i"></param> index de début : 0 par défaut
        /// <param name="j"></param> index de fin : -1 par défaut pour indiquer la fin du tableau
        public void Tri_Quicksort(int i = 0, int j = - 1)
        {
            if (j == -1) j = dico.Length - 1;   // si j = -1, on initialise j à la dernière position du tableau tableau
            // s'arrête quand il reste plus qu'un élément à trier
            if (i < j)
            {
                int pivot = Partition(i, j);    //sépare le tableau autour du pivot et retourne l'index du pivot
                Tri_Quicksort(i, pivot - 1);    //tri la partie à gauche du pivot
                Tri_Quicksort(pivot + 1, j);    //tri la partie à droite du pivot
            }

        }

        /// <summary>
        /// sépare le tableau en deux parties autour d'un pivot, retourne l'index du pivot 
        /// les éléments plus petits que le pivot sont à gauche, les éléments plus grands sont à droite
        /// retourne l'index du pivot
        /// </summary>
        /// <param name="i"></param> index de début
        /// <param name="j"></param> index de fin
        /// <returns></returns> retourne l'index du pivot
        public int Partition(int i, int j) // i gauche et j droite
        {
            // évite le pire cas, lorsque dico trié : on choisit le pivot au milieu
            int milieu = (i + j) / 2;
            string tempPivot = dico[milieu]; 
            dico[milieu] = dico[j];     
            dico[j] = tempPivot;
            

            string pivot = dico[j];     // pivot = dernier élément
            int index = i - 1;          //index du plus petit élément
            string vi; 
            string vi2;

            for (int k = i; k < j; k++)
            {
                if (string.Compare(dico[k], pivot) <= 0) // -1 si tab[k] <= pivot
                {
                    index++;        //incrémente la zone des petits éléments
                    //échanger tab[index] et tab[k]
                    vi = dico[index];
                    dico[index] = dico[k];
                    dico[k] = vi;
                }
            }
            //échanger tab[index + 1] et tab[j]. pivot = dernier élément plus petit
            vi2 = dico[index + 1];
            dico[index + 1] = dico[j];
            dico[j] = vi2;

            return index + 1;   //position finale du pivot
        }

        /// <summary>
        /// On utilise la recherche dichotomique pour savoir si un mot est dans le dictionnaire
        /// </summary>
        /// <param name="mot"></param> mot à rechercher
        /// <param name="debut"></param> index de début
        /// <param name="fin"></param> index de fin
        /// <returns></returns> retourne true si le mot est dans le dictionnaire, false sinon
        public bool RechDichoRecursif(string mot, int debut = 0, int fin = -1)
        {
            mot = mot.ToUpper();
            bool recherche = false;

            if (fin == -1) fin = dico.Length - 1;

            int m = (debut + fin) / 2;
            string milieu = dico[m].ToUpper();
            string motDebut = dico[debut].ToUpper();
            string motFin = dico[fin].ToUpper();

            if (debut > fin) recherche= false;

            else if (milieu == mot || motDebut == mot || motFin == mot)
            {
                recherche = true;
            }

            else if (debut <= fin)
            {
                if (string.Compare(mot, milieu) < 0)
                {
                    recherche = RechDichoRecursif(mot, debut, m - 1);
                }
                else if (string.Compare(mot, milieu) > 0)
                {
                    recherche = RechDichoRecursif(mot, m + 1, fin);
                }
            }

            else recherche = false;

            return recherche;
        }

    }
}


