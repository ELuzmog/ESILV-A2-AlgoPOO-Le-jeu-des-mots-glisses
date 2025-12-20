using System;
using System.Collections.Generic;
using System.IO;

namespace A2_AlgorithmiquePOO_Projet
{
    /// <summary>
    /// Classe Dictionnaire :
    /// Elle gère l'ensemble des mots autorisés dans le jeu
    /// Ses fonctionnalités sont :
    /// - charger les mots depuis un fichier texte
    /// - trier les mots selon un algorithme imposé (Tri_XXX)
    /// - permettre la recherche rapide d'un mot (recherche dichotomique)
    /// - fournir des mots au hasard si nécessaire
    /// </summary>
    public class Dictionnaire
    {
        // Liste interne contenant tous les mots du dictionnaire
        // Les mots sont stockés en MAJUSCULES pour garantir une cohérence avec le plateau et les comparaisons
        private List<string> dico = new List<string>();

        /// <summary>
        /// Constructeur du dictionnaire
        /// Il charge les mots depuis un fichier texte puis applique immédiatement un tri
        /// </summary>
        /// <param name="nomFichier">Fichier texte contenant les mots français</param>
        public Dictionnaire(string nomFichier)
        {
            // Chargement du contenu du dictionnaire depuis le fichier
            ChargerDepuisFichier(nomFichier);

            // Tri obligatoire du dictionnaire dès la construction : cela permet ensuite une recherche dichotomique efficace
            Tri_XXX();
        }

        /// <summary>
        /// Propriété en lecture seule donnant le nombre total de mots
        /// Utile notamment pour tirer un mot aléatoire
        /// </summary>
        public int NbMots
        {
            get { return this.dico.Count; }
        }

        /// <summary>
        /// Retourne le mot stocké à l'indice i
        /// Cette méthode est utilisée pour sélectionner un mot au hasard
        /// </summary>
        /// <param name="i">Indice du mot</param>
        /// <returns>Mot correspondant ou chaîne vide si indice invalide</returns>
        public string MotIndice(int i)
        {
            if (i >= 0 && i < this.dico.Count)
            {
                return this.dico[i];
            }

            // Sécurité : on ne renvoie jamais null
            return "";
        }

        /// <summary>
        /// Charge les mots du dictionnaire à partir d'un fichier texte.
        /// Chaque ligne du fichier contient plusieurs mots séparés par des espaces.
        /// </summary>
        /// <param name="nomFichier">Chemin du fichier texte</param>
        private void ChargerDepuisFichier(string nomFichier)
        {
            try
            {
                // StreamReader permet une lecture ligne par ligne
                using (StreamReader sr = new StreamReader(nomFichier))
                {
                    string ligne;

                    // Lecture séquentielle du fichier
                    while ((ligne = sr.ReadLine()) != null)
                    {
                        // Découpage simple de la ligne selon les espaces
                        string[] mots = ligne.Split(' ');

                        // Ajout de chaque mot dans la liste
                        foreach (string m in mots)
                        {
                            // Vérification manuelle de validité du mot
                            if (m != null && m.Trim().Length > 0)
                            {
                                // "Nettoyage" + mise en MAJUSCULE pour garantir l'uniformité des comparaisons.
                                this.dico.Add(m.Trim().ToUpper());
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                // Gestion minimale des erreurs : on affiche le message mais on ne stoppe pas le programme
                Console.WriteLine("Erreur lors du chargement du dictionnaire : " + e.Message);
            }
        }

        /// <summary>
        /// Recherche dichotomique récursive d'un mot dans le dictionnaire
        /// Cette méthode est publique et appelle une version privée récursive
        /// </summary>
        /// <param name="mot">Mot à rechercher</param>
        /// <returns>true si le mot est trouvé, false sinon</returns>
        public bool RechDichoRecursif(string mot)
        {
            // Sécurité sur l'entrée utilisateur
            if (mot == null || mot.Trim().Length == 0)
            {
                return false;
            }

            // Normalisation du mot avant la recherche
            return RechDichoRecursif(mot.Trim().ToUpper(), 0, this.dico.Count - 1);
        }

        /// <summary>
        /// Méthode récursive privée de recherche dichotomique
        /// Elle suppose que la liste est déjà triée
        /// </summary>
        /// <param name="mot">Mot recherché</param>
        /// <param name="gauche">Indice de début</param>
        /// <param name="droite">Indice de fin</param>
        private bool RechDichoRecursif(string mot, int gauche, int droite)
        {
            // Cas d'arrêt : intervalle vide
            if (gauche > droite)
            {
                return false;
            }

            // Calcul de l'indice central
            int milieu = (gauche + droite) / 2;
            string motMilieu = this.dico[milieu];

            // Comparaison lexicographique
            if (mot == motMilieu)
            {
                return true;
            }
            else if (Inferieur(mot, motMilieu))
            {
                // Le mot recherché est avant le milieu
                return RechDichoRecursif(mot, gauche, milieu - 1);
            }
            else
            {
                // Le mot recherché est après le milieu
                return RechDichoRecursif(mot, milieu + 1, droite);
            }
        }

        /// <summary>
        /// Méthode de tri imposée par le sujet (Tri_XXX)
        /// Ici, elle est implémentée par un tri fusion
        /// </summary>
        public void Tri_XXX()
        {
            this.dico = TriFusion(this.dico);
        }

        /// <summary>
        /// Implémentation récursive du tri fusion
        /// </summary>
        private List<string> TriFusion(List<string> liste)
        {
            // Cas de base : une liste de taille 0 ou 1 est déjà triée
            if (liste.Count <= 1)
            {
                return liste;
            }

            // Découpage de la liste en deux sous-listes
            int milieu = liste.Count / 2;
            List<string> gauche = new List<string>();
            List<string> droite = new List<string>();

            for (int i = 0; i < milieu; i++)
            {
                gauche.Add(liste[i]);
            }

            for (int i = milieu; i < liste.Count; i++)
            {
                droite.Add(liste[i]);
            }

            // Appels récursifs
            gauche = TriFusion(gauche);
            droite = TriFusion(droite);

            // Fusion des deux sous-listes triées
            return Fusion(gauche, droite);
        }

        /// <summary>
        /// Fusionne deux listes triées en une seule liste triée
        /// </summary>
        private List<string> Fusion(List<string> l1, List<string> l2)
        {
            List<string> res = new List<string>();
            int i = 0;
            int j = 0;

            // Fusion principale tant que les deux listes contiennent des éléments
            while (i < l1.Count && j < l2.Count)
            {
                if (Inferieur(l1[i], l2[j]))
                {
                    res.Add(l1[i]);
                    i++;
                }
                else
                {
                    res.Add(l2[j]);
                    j++;
                }
            }

            // Ajout des éléments restants (une seule liste peut encore contenir des éléments)
            while (i < l1.Count)
            {
                res.Add(l1[i]);
                i++;
            }

            while (j < l2.Count)
            {
                res.Add(l2[j]);
                j++;
            }

            return res;
        }

        /// <summary>
        /// Compare deux chaînes de caractères selon l'ordre lexicographique
        /// </summary>
        /// <returns>true si a < b</returns>
        private bool Inferieur(string a, string b)
        {
            return string.Compare(a, b, StringComparison.Ordinal) < 0;
        }

        /// <summary>
        /// Représentation textuelle du dictionnaire
        /// Elle affiche :
        /// - le nombre total de mots
        /// - la répartition des mots par première lettre
        /// </summary>
        public string toString()
        {
            // Tableau de comptage pour les lettres A à Z
            int[] compteParLettre = new int[26];

            // Parcours de tous les mots du dictionnaire
            foreach (string mot in this.dico)
            {
                if (mot != null && mot.Length > 0)
                {
                    char c = mot[0];
                    if (c >= 'A' && c <= 'Z')
                    {
                        compteParLettre[c - 'A']++;
                    }
                }
            }

            // Construction de la chaîne descriptive
            string res = "Dictionnaire français : " + this.dico.Count + " mots\n";
            res += "Répartition par première lettre : ";

            for (int i = 0; i < 26; i++)
            {
                if (compteParLettre[i] > 0)
                {
                    char lettre = (char)('A' + i);
                    res += lettre + "=" + compteParLettre[i] + " ";
                }
            }

            return res.Trim();
        }
    }
}