using System;
using System.Collections.Generic;

namespace A2_AlgorithmiquePOO_Projet
{
    /// <summary>
    /// Représente un joueur du jeu
    /// Un joueur est caractérisé par :
    /// - un nom (pour l'affichage)
    /// - une liste de mots déjà trouvés
    /// - un score cumulé
    /// Cette classe ne gère aucune logique de jeu, uniquement l'état et les données liées à un joueur
    /// </summary>
    public class Joueur
    {
        // Nom du joueur (utilisé dans l'interface et les résultats)
        // Attribut privé : on force l'accès via une propriété en lecture seule
        private string nom;

        // Liste des mots que ce joueur a déjà trouvés pendant la partie
        // Elle permet d'empêcher qu'un même joueur rejoue deux fois le même mot
        private List<string> mots_trouves;

        // Score total du joueur
        // Il est incrémenté au fur et à mesure des mots validés
        private int score;

        /// <summary>
        /// Constructeur de la classe Joueur
        /// Il initialise le joueur avec 
        /// - un nom valide
        /// - une liste de mots vide
        /// - un score initial à 0
        /// </summary>
        /// <param name="nom">Nom saisi par l'utilisateur dans l'interface</param>
        public Joueur(string nom)
        {
            // Vérification de la validité du nom :
            // - nom == null : sécurité si ReadLine retourne null
            // - Trim().Length == 0 : empêche les noms composés uniquement d'espaces
            if (nom == null || nom.Trim().Length == 0)
            {
                // Si le nom est invalide, on assigne un nom par défaut
                this.nom = "JOUEUR";
            }
            else
            {
                // On nettoie le nom (suppression des espaces en début et fin)
                string nomPropre = nom.Trim();

                // Pour garantir un affichage propre dans la console, on limite volontairement la taille du nom à 8 caractères
                if (nomPropre.Length > 8)
                {
                    // Substring permet de tronquer le nom
                    // ToUpper impose une convention uniforme d'affichage
                    this.nom = nomPropre.Substring(0, 8).ToUpper();
                }
                else
                {
                    // Si la longueur est acceptable, on garde le nom tel quel en imposant néanmoins les majuscules
                    this.nom = nomPropre.ToUpper();
                }
            }

            // Initialisation de la liste des mots trouvés : au début de la partie, aucun mot n'a encore été joué
            this.mots_trouves = new List<string>();

            // Initialisation du score à 0 : le score évoluera uniquement via Add_Score
            this.score = 0;
        }

        /// <summary>
        /// Propriété en lecture seule permettant d'accéder au nom du joueur
        /// Le nom ne peut pas être modifié après la création du joueur
        /// </summary>
        public string Nom
        {
            get { return this.nom; }
        }

        /// <summary>
        /// Propriété en lecture seule pour accéder au score courant du joueur
        /// Le score est modifié uniquement via la méthode Add_Score
        /// </summary>
        public int Score
        {
            get { return this.score; }
        }

        /// <summary>
        /// Propriété en lecture seule donnant accès à la liste des mots trouvés
        /// Elle est utilisée principalement pour l'affichage dans l'interface
        /// </summary>
        public List<string> MotsTrouves
        {
            get { return this.mots_trouves; }
        }

        /// <summary>
        /// Ajoute un mot à la liste des mots trouvés par le joueur
        /// Cette méthode est appelée uniquement après validation complète du mot
        /// </summary>
        /// <param name="mot">Mot validé par le jeu</param>
        public void Add_Mot(string mot)
        {
            // Vérification minimale :
            // - mot non null
            // - mot non vide après "nettoyage"
            if (mot != null && mot.Trim().Length > 0)
            {
                // On stocke systématiquement les mots en MAJUSCULES pour éviter les problèmes de comparaison future
                this.mots_trouves.Add(mot.Trim().ToUpper());
            }
        }

        /// <summary>
        /// Ajoute un nombre de points au score du joueur
        /// </summary>
        /// <param name="val">Nombre de points calculés pour un mot</param>
        public void Add_Score(int val)
        {
            // Sécurité : on n'ajoute jamais de score négatif et un mot invalide ne doit jamais modifier le score
            if (val > 0)
            {
                this.score += val;
            }
        }

        /// <summary>
        /// Indique si un mot a déjà été trouvé par ce joueur
        /// Cette méthode est utilisée pour empêcher les doublons
        /// </summary>
        /// <param name="mot">Mot à tester</param>
        /// <returns>true si le mot est déjà présent, false sinon</returns>
        public bool Contient(string mot)
        {
            // Vérification de base pour éviter les erreurs
            if (mot == null || mot.Trim().Length == 0)
            {
                return false;
            }

            // Normalisation du mot pour comparaison
            string motTest = mot.Trim().ToUpper();

            // Parcours séquentiel de la liste des mots trouvés (choix volontaire : volume faible, pas besoin de structure plus complexe)
            foreach (string m in this.mots_trouves)
            {
                if (m == motTest)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Représentation textuelle du joueur
        /// Utilisée dans l'interface pour afficher :
        /// - le nom
        /// - le score
        /// - la liste des mots trouvés
        /// </summary>
        public string toString()
        {
            // Construction progressive de la chaîne à afficher
            string s = "Nom : " + this.nom + " | Score : " + this.score + "\nMots : ";

            // Cas particulier : aucun mot trouvé
            if (this.mots_trouves.Count == 0)
            {
                s += "(AUCUN)";
            }
            else
            {
                // Parcours de la liste avec gestion propre des séparateurs
                for (int i = 0; i < this.mots_trouves.Count; i++)
                {
                    s += this.mots_trouves[i];

                    if (i < this.mots_trouves.Count - 1)
                    {
                        s += ", ";
                    }
                }
            }

            return s;
        }
    }
}