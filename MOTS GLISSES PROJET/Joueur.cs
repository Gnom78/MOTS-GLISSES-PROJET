using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace MOTS_GLISSES_PROJET
{
    internal class Joueur
    {
        private string nom;
        private int score;
        private List<string> mots_trouves;
        

        public Joueur()
        {
            Console.WriteLine("Veuillez entrer votre nom :");
            string nom = Console.ReadLine();
            if (nom == null || nom.Length == 0)
            {
                do
                {
                    Console.WriteLine("Le nom n'est pas valide, veuillez reesayer. Nouveau nom joueur : ");
                    nom = Console.ReadLine();
                } while (nom == null || nom.Length == 0);
            }
            this.nom = nom;
            this.score = 0;
            this.mots_trouves = new List<string>();
        }

        public Joueur(string nom, int score, List<string> mots_trouves)
        {
            this.nom = nom;
            this.score = score;
            this.mots_trouves = mots_trouves;
        }

        public string Nom
        {
            get { return this.nom; }
            set { this.nom = value; }
        }

        public int Score
        {
            get { return this.score; }
            set {  this.score = value; }
        }

        public List<string> Mots_trouves
        {
            get { return this.mots_trouves; }
        }

        /// <summary>
        /// présentation du joueur avec nom, score et liste des mots trouvés
        /// </summary>
        /// <returns>retourne la chaîne de caractères décrivant le joueur (nom, score, liste des mots trouvés)</returns> 
        public string toString()
        {
            string listemots;
            if (mots_trouves.Count > 0)
            {
                listemots = mots_trouves[0];
                for (int i = 1; i < mots_trouves.Count; i++)
                {
                    listemots += ", " + mots_trouves[i];
                }
            }

            else listemots = " pas de mots trouvés.";


            return "Joueur : " + this.nom + "\nListe des mots trouvés pas le joueur : " + listemots + "\nScore : " + this.score;
        }

        /// <summary>
        /// determine si le mot a déjà été trouvé par le joueur, s'il est déjà dans la liste des mots trouvés
        /// </summary>
        /// <param name="mot"></param> mot à tester
        /// <returns>retourne true si le mot est déjà dans la liste des mots trouvés, false sinon</returns> 
        public bool MotsDejaTrouve(string mot)
        {
            bool contient = false;

            for (int i = 0; i < mots_trouves.Count; i++)
            {
                if (mots_trouves[i] == mot) contient = true;
            }

            return contient;
        }

        /// <summary>
        /// ajoute le mot à la liste des mots trouvés si ce mot n'a pas encore été trouvé
        /// </summary> 
        /// <param name="mot"></param> mot à ajouter si pas encore trouvé
        public void Add_Mot(string mot)     // si mot n'est pas encore trouvé, alors l'ajouter à la liste des mots trouvés
        {
            if (MotsDejaTrouve(mot) == false && mot.Length > 1)
            {
                mots_trouves.Add(mot);
            }
            else
            {
                Console.WriteLine("Ce mot a déjà été trouvé, veuillez réessayer.");
            }
        }

        /// <summary>
        /// ajoute une valeur au score du joueur
        /// </summary>
        /// <param name="val"></param> valeur à ajouter au score
        public void Add_Score(int val)      
        {
            this.score = this.score + val;
        }

    }
}
