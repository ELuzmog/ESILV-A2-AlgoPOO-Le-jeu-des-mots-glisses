using System;
using System.IO;
using System.Collections.Generic;

namespace A2_AlgorithmiquePOO_Projet
{
    public class Plateau
    {
        // Matrice de caractères représentant la grille du jeu
        // Chaque case contient une lettre (ex: 'A') ou un espace ' ' si vide
        private char[,] plateau;

        // Contenu brut du fichier Lettres.txt : chaque ligne contient infos sur une lettre
        // Exemple typique : "A,9,1" => lettre A, 9 occurrences, poids 1 (selon ton format)
        private string[] dataLettres;

        // Réservoir de lettres : on duplique les lettres selon leur nombre d'occurrences, puis on tire au hasard dedans pour générer la grille
        // Exemple : si A apparaît 9 fois, on met 9 fois 'A' dans cette liste
        private List<char> reservoirLettres;

        // Générateur aléatoire unique du projet (un seul Random, pas recréé partout)
        // Ici il est static : partagé par toutes les instances de Plateau
        private static Random r = new Random();

        // Dimensions du plateau
        private int hauteur;
        private int largeur;

        // Propriété lecture seule : hauteur de la grille
        public int Hauteur
        {
            get { return this.hauteur; }
        }

        // Propriété lecture seule : largeur de la grille
        public int Largeur
        {
            get { return this.largeur; }
        }

        // Constructeur : génération aléatoire
        public Plateau(string fichierLettres, int h, int l)
        {
            // On mémorise les dimensions demandées par l'utilisateur
            this.hauteur = h;
            this.largeur = l;

            // On charge Lettres.txt pour avoir :
            // - dataLettres (pour CalculScore)
            // - reservoirLettres (pour tirer des lettres au hasard)
            ChargerConfigLettres(fichierLettres);

            // Une fois le réservoir prêt, on remplit la matrice aléatoirement
            GenererPlateauAleatoire();
        }

        // La fonctionnalité ToRead demandée est réalisée par notre constructeur Plateau(string fichierCsv) qui construit directement l’objet plateau depuis le fichier CSV
        // Constructeur : lecture d'un CSV
        public Plateau(string fichierCsv)
        {
            // Important : même si on lit un CSV, on charge quand même Lettres.txt pour éviter dataLettres null (sinon CalculScore planterait)
            ChargerConfigLettres("Lettres.txt");

            // Ensuite on lit le fichier CSV pour construire la matrice
            LireCsvDansPlateau(fichierCsv);
        }

        // Lecture CSV -> stockage en MAJUSCULE
        private void LireCsvDansPlateau(string fichierCsv)
        {
            try
            {
                // On lit toutes les lignes d'un coup : chaque ligne représente une ligne du plateau
                string[] lignes = File.ReadAllLines(fichierCsv);

                // La hauteur est le nombre de lignes du fichier
                this.hauteur = lignes.Length;

                // La largeur est le nombre de colonnes de la première ligne
                // On suppose un séparateur ';' (format CSV attendu dans le projet)
                this.largeur = lignes[0].Split(';').Length;

                // Allocation de la matrice (hauteur x largeur)
                this.plateau = new char[hauteur, largeur];

                int i = 0;
                while (i < hauteur)
                {
                    // On coupe la ligne en colonnes
                    string[] cols = lignes[i].Split(';');

                    int j = 0;
                    while (j < largeur)
                    {
                        // Si la cellule n'est pas vide, on prend le 1er caractère
                        // On force en MAJUSCULE pour cohérence globale (plateau + dico + joueur)
                        if (cols[j] != null && cols[j].Length > 0)
                        {
                            plateau[i, j] = char.ToUpper(cols[j][0]);
                        }
                        else
                        {
                            // Si cellule vide, on stocke un espace pour représenter "case vide"
                            plateau[i, j] = ' ';
                        }
                        j++;
                    }
                    i++;
                }
            }
            catch (Exception e)
            {
                // Gestion d'erreur : affichage d'un message clair
                // Ici on ne stoppe pas le programme brutalement, on prévient juste
                Console.WriteLine("Erreur lecture CSV : " + e.Message);
            }
        }

        // Chargement de Lettres.txt
        private void ChargerConfigLettres(string fichier)
        {
            try
            {
                // Lecture complète du fichier de configuration des lettres
                // Chaque ligne contient "lettre,occurrences,poids"
                dataLettres = File.ReadAllLines(fichier);

                // On (re)crée le réservoir vide
                reservoirLettres = new List<char>();

                int i = 0;
                while (i < dataLettres.Length)
                {
                    // Chaque ligne est découpée par ','
                    // tok[0] : lettre
                    // tok[1] : nombre d'occurrences
                    // tok[2] : poids (utilisé dans CalculScore)
                    string[] tok = dataLettres[i].Split(',');

                    // On récupère la lettre et on la met en majuscule
                    char lettre = char.ToUpper(tok[0][0]);

                    // On récupère le nombre d'occurrences (combien de fois la lettre peut apparaître)
                    int nb = int.Parse(tok[1]);

                    // On duplique nb fois la lettre dans le réservoir
                    // Plus une lettre est fréquente, plus elle a de chances d'être tirée
                    int k = 0;
                    while (k < nb)
                    {
                        reservoirLettres.Add(lettre);
                        k++;
                    }
                    i++;
                }
            }
            catch (Exception e)
            {
                // Si Lettres.txt est introuvable ou mal formé, on affiche l'erreur
                // On gère aussi ce cas au niveau Interface
                Console.WriteLine("Erreur Lettres.txt : " + e.Message);
            }
        }

        // Génération aléatoire
        private void GenererPlateauAleatoire()
        {
            // Allocation de la matrice selon hauteur/largeur déjà définies
            plateau = new char[hauteur, largeur];

            int i = 0;
            while (i < hauteur)
            {
                int j = 0;
                while (j < largeur)
                {
                    // Tirage d'un indice dans le réservoir (0 à Count-1)
                    int ind = NombreAleatoire(0, reservoirLettres.Count);

                    // On place la lettre tirée dans la case (i,j)
                    // reservoirLettres est déjà en MAJUSCULE donc pas besoin de conversion ici
                    plateau[i, j] = reservoirLettres[ind];

                    j++;
                }
                i++;
            }
        }

        // Générateur aléatoire unique : encapsulation de r.Next(min,max)
        // => évite de manipuler Random partout ailleurs
        public static int NombreAleatoire(int min, int max)
        {
            return r.Next(min, max);
        }

        // Affichage
        public void Afficher()
        {
            // Affichage ligne par ligne (console)
            int i = 0;
            while (i < hauteur)
            {
                int j = 0;
                while (j < largeur)
                {
                    // On ajoute un espace après chaque lettre pour rendre la grille lisible
                    Console.Write(plateau[i, j] + " ");
                    j++;
                }
                Console.WriteLine(); // retour à la ligne après chaque ligne du plateau
                i++;
            }
        }

        // Conversion plateau -> chaîne CSV (utile pour sauvegarde)
        public string toString()
        {
            // Construction manuelle de la chaîne
            string s = "";
            int i = 0;

            while (i < hauteur)
            {
                int j = 0;
                while (j < largeur)
                {
                    // On ajoute le caractère de la case
                    s += plateau[i, j];

                    // On ajoute le séparateur ';' sauf à la fin de la ligne
                    if (j < largeur - 1)
                    {
                        s += ";";
                    }
                    j++;
                }

                // Saut de ligne sauf après la dernière ligne
                if (i < hauteur - 1)
                {
                    s += "\n";
                }
                i++;
            }
            return s;
        }

        // Écriture dans un fichier CSV
        public void ToFile(string fichier)
        {
            // On écrit tout le contenu d'un coup
            File.WriteAllText(fichier, toString());
        }

        // Plateau vide ?
        public bool EstVide()
        {
            // L'idée : si toutes les cases sont des espaces, le plateau est vide
            int i = 0;
            while (i < hauteur)
            {
                int j = 0;
                while (j < largeur)
                {
                    // Dès qu'on trouve une case non vide, on peut conclure
                    if (plateau[i, j] != ' ')
                    {
                        return false;
                    }
                    j++;
                }
                i++;
            }
            return true;
        }

        // Recherche du mot -> retourne coordonnées ou null
        public int[,] Recherche_Mot(string mot)
        {
            // Sécurisation : si mot null ou vide, on ne cherche pas
            if (mot == null || mot.Trim().Length == 0)
            {
                return null;
            }

            // Normalisation : le plateau est en MAJUSCULE, donc on cherche en MAJUSCULE
            mot = mot.Trim().ToUpper();

            // On délègue la vraie recherche à IndicesMot()
            return IndicesMot(mot);
        }


        /*
        ALTERNATIVE POSSIBLE (conforme à la consigne) :

        La consigne proposait : public object Recherche_Mot(string mot)

        Nous aurions pu choisir un type de retour générique (object), et renvoyer :
        - null si le mot n'est pas trouvable
        - un int[,] contenant les coordonnées si le mot est trouvable

        Cette solution est plus générique, mais impose un "cast" côté appelant
        Nous avons préféré une version typée (int[,]) pour plus de clarté et de sécurité à l'utilisation

        Exemple d'implémentation alternative :

        public object Recherche_Mot(string mot)
        {
            if (mot == null || mot.Trim().Length == 0)
            {
                return null;
            }

            mot = mot.Trim().ToUpper();

            int[,] coords = IndicesMot(mot);

            // coords est soit null, soit un tableau de coordonnées
            return coords;
        }

        Exemple d'utilisation côté Jeu.cs :

        object res = plateau.Recherche_Mot(mot);

        if (res == null)
        {
            // mot non trouvable
        }
        else
        {
            int[,] coords = (int[,])res;
            plateau.Maj_Plateau(coords);
        }
        */


        private int[,] IndicesMot(string mot)
        {
            // coords stocke, pour chaque lettre du mot, la coordonnée (ligne,colonne)
            // coords[k,0] = ligne ; coords[k,1] = colonne
            int[,] coords = new int[mot.Length, 2];

            // visites sert à empêcher de repasser sur la même case dans un même chemin
            bool[,] visites = new bool[hauteur, largeur];

            // Ici : tu imposes un départ depuis la dernière ligne (bas du plateau)
            // C'est ton choix de règle : on cherche la 1ère lettre du mot sur la ligne du bas
            int ligneDepart = hauteur - 1;
            int col = 0;

            // On teste toutes les colonnes de la dernière ligne comme points de départ possibles
            while (col < largeur)
            {
                // Si la case contient la 1ère lettre du mot, on tente un backtracking
                if (plateau[ligneDepart, col] == mot[0])
                {
                    // RechercheRecursif construit un chemin lettre par lettre
                    // indiceMot = 0 signifie "on cherche la lettre 0 du mot"
                    // pos = 0 signifie "on remplit coords à l'indice 0"
                    bool ok = RechercheRecursif(mot, ligneDepart, col, 0, visites, coords, 0);

                    // Si un chemin valide a été trouvé, coords est rempli => on le renvoie
                    if (ok)
                    {
                        return coords;
                    }
                }
                col++;
            }

            // Si aucun départ ne donne de solution, le mot n'est pas formable
            return null;
        }

        // Récursion (backtracking)
        private bool RechercheRecursif(string mot, int i, int j, int indiceMot, bool[,] visites, int[,] coords, int pos)
        {
            // 1) Cas limites : coordonnées hors de la grille => impossible
            if (i < 0 || i >= hauteur || j < 0 || j >= largeur)
            {
                return false;
            }

            // 2) Si la case a déjà été visitée dans ce chemin, on refuse (évite boucles)
            // 3) Si la lettre ne correspond pas à la lettre attendue du mot, on refuse
            if (visites[i, j] || plateau[i, j] != mot[indiceMot])
            {
                return false;
            }

            // 4) Sinon, la case est compatible : on la marque comme visitée
            visites[i, j] = true;

            // On enregistre la coordonnée dans coords
            coords[pos, 0] = i;
            coords[pos, 1] = j;

            // 5) Si on vient de placer la dernière lettre du mot, on a réussi
            if (indiceMot == mot.Length - 1)
            {
                // Important : on remet visites à false avant de retourner, pour "nettoyer" l'état et permettre d'autres explorations
                visites[i, j] = false;
                return true;
            }

            // 6) Déplacements possibles (8 directions : diagonales incluses)
            // di/dj définissent les 8 voisins autour d'une case
            int[] di = { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] dj = { -1, 0, 1, -1, 1, -1, 0, 1 };

            int k = 0;
            while (k < 8)
            {
                // On tente récursivement d'étendre le chemin vers le voisin k
                if (RechercheRecursif(mot, i + di[k], j + dj[k], indiceMot + 1, visites, coords, pos + 1))
                {
                    // Si un voisin mène à une solution, on propage le succès
                    // On "nettoie" la visite avant de sortir
                    visites[i, j] = false;
                    return true;
                }
                k++;
            }

            // 7) Si aucun voisin ne marche, on "backtrack" : on annule la visite de cette case et on retourne false
            visites[i, j] = false;
            return false;
        }

        // Mise à jour plateau (suppression du mot + gravité)
        public void Maj_Plateau(int[,] coords)
        {
            // coords contient les cases à supprimer
            int i = 0;
            while (i < coords.GetLength(0))
            {
                // On vide la case en mettant un espace
                plateau[coords[i, 0], coords[i, 1]] = ' ';
                i++;
            }

            // Une fois supprimé, on applique la "gravité" pour faire tomber les lettres
            MajPlateau();
        }

        private void MajPlateau()
        {
            // Principe : traiter colonne par colonne
            int col = 0;
            while (col < largeur)
            {
                // bottom indique la position où la prochaine lettre doit tomber
                int bottom = hauteur - 1;

                // On parcourt la colonne du bas vers le haut
                int row = hauteur - 1;

                while (row >= 0)
                {
                    // Si on trouve une lettre (case non vide), on la descend au niveau "bottom"
                    if (plateau[row, col] != ' ')
                    {
                        plateau[bottom, col] = plateau[row, col];

                        // Si bottom != row, ça veut dire qu'on a déplacé la lettre, donc l'ancienne position doit devenir vide
                        if (bottom != row)
                        {
                            plateau[row, col] = ' ';
                        }

                        // La prochaine lettre tombera une case au-dessus
                        bottom--;
                    }

                    row--;
                }

                col++;
            }
        }

        // INSERER UN MOT VERTICAL EN BAS
        public void InsererMotVerticalBas(string mot)
        {
            // Sécurisation
            if (mot == null || mot.Trim().Length == 0)
            {
                return;
            }

            // Normalisation en MAJUSCULE pour cohérence globale du jeu
            mot = mot.Trim().ToUpper();

            // Si le mot dépasse la hauteur, on tronque pour qu'il rentre
            if (mot.Length > hauteur)
            {
                mot = mot.Substring(0, hauteur);
            }

            // Choix aléatoire d'une colonne où insérer le mot
            int col = NombreAleatoire(0, largeur);

            // Insertion depuis le bas : row commence au bas et remonte
            int row = hauteur - 1;
            int k = 0;

            // On place les lettres du mot verticalement
            while (k < mot.Length)
            {
                plateau[row, col] = mot[k];
                row--;
                k++;
            }
        }

        // Calcul du score d'un mot
        public int CalculScore(string mot)
        {
            // Sécurisation : si mot vide => score nul
            if (mot == null || mot.Trim().Length == 0)
            {
                return 0;
            }

            // On travaille en MAJUSCULE
            mot = mot.Trim().ToUpper();

            // score correspond ici à la somme des poids des lettres
            int score = 0;
            int k = 0;

            while (k < mot.Length)
            {
                char c = mot[k];
                int i = 0;

                // On cherche la ligne de Lettres.txt correspondant à la lettre c
                // Ici c'est une recherche linéaire
                while (i < dataLettres.Length)
                {
                    string[] tok = dataLettres[i].Split(',');

                    // tok[0][0] est la lettre sur la ligne i
                    if (char.ToUpper(tok[0][0]) == c)
                    {
                        // tok[2] est le poids de la lettre (selon ton format)
                        score += int.Parse(tok[2]);

                        // On "sort" de la boucle sans break : on force i à la valeur d'arrêt
                        i = dataLettres.Length;
                    }
                    else
                    {
                        i++;
                    }
                }

                k++;
            }

            // Règle de score : somme des poids * longueur du mot => encourage les mots longs
            return score * mot.Length;
        }
    }
}