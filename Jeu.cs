using System;

namespace A2_AlgorithmiquePOO_Projet
{
    /// <summary>
    /// Classe Jeu :
    /// - représente le moteur logique de la partie
    /// - coordonne les interactions entre :
    /// * le plateau (Plateau)
    /// * le dictionnaire (Dictionnaire)
    /// * les joueurs (Joueur)
    /// Cette classe ne gère ni l'affichage ni les saisies clavier :
    /// ces responsabilités sont déléguées à la classe Interface
    /// </summary>
    public class Jeu
    {
        // Plateau courant de la partie (grille de lettres)
        private Plateau plateau;

        // Dictionnaire utilisé pour vérifier si un mot existe
        private Dictionnaire dico;

        // Tableau contenant les deux joueurs de la partie
        private Joueur[] joueurs;

        // Indice du joueur courant :
        // 0 : joueur 1
        // 1 : joueur 2
        private int indexJoueurActuel;

        /// <summary>
        /// Constructeur de la classe Jeu.
        /// Il reçoit tous les éléments nécessaires au déroulement d'une partie :
        /// - un plateau
        /// - un dictionnaire
        /// - deux joueurs
        /// </summary>
        public Jeu(Plateau p, Dictionnaire d, Joueur j1, Joueur j2)
        {
            // Initialisation du plateau
            this.plateau = p;

            // Initialisation du dictionnaire
            this.dico = d;

            // Création du tableau de joueurs
            this.joueurs = new Joueur[2];
            this.joueurs[0] = j1;
            this.joueurs[1] = j2;

            // Le joueur 1 commence toujours la partie
            this.indexJoueurActuel = 0;
        }

        /// <summary>
        /// Accès en lecture au plateau courant
        /// Utilisé principalement par la classe Interface pour l'affichage
        /// </summary>
        public Plateau Plateau
        {
            get { return this.plateau; }
        }

        /// <summary>
        /// Accès en lecture au tableau des joueurs
        /// Permet à Interface d'afficher les scores et les noms
        /// </summary>
        public Joueur[] Joueurs
        {
            get { return this.joueurs; }
        }

        /// <summary>
        /// Accès à l'indice du joueur courant
        /// Sert notamment à déterminer l'adversaire dans Interface
        /// </summary>
        public int IndexJoueurActuel
        {
            get { return this.indexJoueurActuel; }
        }

        /// <summary>
        /// Accès direct au joueur courant
        /// Evite d'écrire joueurs[indexJoueurActuel] partout
        /// </summary>
        public Joueur JoueurActuel
        {
            get { return this.joueurs[this.indexJoueurActuel]; }
        }

        /// <summary>
        /// Change le joueur courant.
        /// Si le joueur actuel est le joueur 1, on passe au joueur 2, sinon on revient au joueur 1
        /// </summary>
        public void ChangerJoueur()
        {
            if (this.indexJoueurActuel == 0)
            {
                this.indexJoueurActuel = 1;
            }
            else
            {
                this.indexJoueurActuel = 0;
            }
        }

        /// <summary>
        /// Tente de jouer un mot pour le joueur courant.
        /// Cette méthode centralise toute la logique de validation :
        /// - validité de la saisie
        /// - présence dans le dictionnaire
        /// - unicité du mot pour le joueur
        /// - possibilité de former le mot sur le plateau
        /// Si le mot est valide :
        /// - le plateau est mis à jour
        /// - le score est augmenté
        /// - le joueur courant change
        /// </summary>
        /// <param name="mot">Mot saisi par le joueur</param>
        /// <returns>true si le mot est accepté, false sinon</returns>
        public bool JouerLeMot(string mot)
        {
            // Sécurisation de la saisie :
            // on refuse les chaînes nulles ou vides
            if (mot == null || mot.Trim().Length == 0)
            {
                return false;
            }

            // Normalisation du mot : on supprime les espaces inutiles et on travaille en MAJUSCULE pour rester cohérent avec le dictionnaire et le plateau
            mot = mot.Trim().ToUpper();

            // Étape 1 : longueur minimale du mot
            if (mot.Length < 2)
            {
                Interface.ErreurMotTropCourt(mot);
                return false;
            }

            // Étape 2 : le mot doit exister dans le dictionnaire
            if (!this.dico.RechDichoRecursif(mot))
            {
                Interface.ErreurMotInconnu(mot);
                return false;
            }

            // Étape 3 : le mot ne doit pas avoir déjà été trouvé par ce joueur
            if (this.joueurs[this.indexJoueurActuel].Contient(mot))
            {
                Interface.ErreurMotDejaTrouve(mot);
                return false;
            }

            // Étape 4 : le mot doit pouvoir être formé sur le plateau
            // Recherche_Mot renvoie :
            // - les coordonnées du mot s'il est traçable
            // - null sinon
            int[,] coords = this.plateau.Recherche_Mot(mot);
            if (coords == null)
            {
                Interface.ErreurRechercheMot(mot);
                return false;
            }

            // À ce stade, le mot est valide :
            // on met à jour le plateau (suppression du mot + chute des lettres)
            this.plateau.Maj_Plateau(coords);

            // On ajoute le mot à la liste des mots trouvés par le joueur courant
            this.joueurs[this.indexJoueurActuel].Add_Mot(mot);

            // Calcul et ajout du score associé à ce mot
            this.joueurs[this.indexJoueurActuel]
                .Add_Score(this.plateau.CalculScore(mot));

            // Une fois le mot validé, on passe au joueur suivant
            ChangerJoueur();

            // Le mot a bien été joué
            return true;
        }
    }
}