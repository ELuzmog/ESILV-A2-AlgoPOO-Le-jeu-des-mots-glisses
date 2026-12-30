using System;
using System.Threading;
using System.IO;

namespace A2_AlgorithmiquePOO_Projet
{
    /// <summary>
    /// Classe Interface :
    /// - gère tout ce qui est "interaction utilisateur" (Console)
    /// - affiche les menus, récupère les saisies clavier, affiche les erreurs
    /// - lance la partie et gère le déroulé global (boucle principale)
    /// Important : cette classe ne contient pas la logique métier du jeu
    /// La logique (validation mot, score, mise à jour du plateau...) est dans Jeu / Plateau / Dictionnaire
    /// </summary>
    public class Interface
    {
        // Référence vers l'objet "Jeu" (la partie courante)
        // On la met en static car Interface est utilisée comme une "boîte à outils" d'affichage
        private static Jeu partie;

        // Temps autorisé par tour (en secondes)
        // C'est une valeur choisie dans la configuration et utilisée dans JouerUnTour()
        private static int tempsParTour;

        // Compteur de tours consécutifs où aucun mot n'a été validé
        // Sert à arrêter la partie si les joueurs n'arrivent plus à jouer (ici >= 4 tours)
        private static int toursSansMot = 0;

        // Devient vrai si un joueur tape 0 pendant son tour pour revenir au menu
        private static bool retourMenu = false;

        // Date et heure de fin de la partie (fin globale)
        // On compare DateTime.Now à finPartie pour décider si on stop
        private static DateTime finPartie;

        // Commande spéciale : "0"
        // Si l'utilisateur tape "0" pendant la configuration (ou pendant un tour), on retourne au menu
        private const string RETOUR_MENU = "0";

        /// <summary>
        /// Menu principal du jeu
        /// On boucle tant que l'utilisateur ne demande pas explicitement de quitter
        /// </summary>
        public static void Accueil()
        {
            // Booléen qui permet de sortir proprement de la boucle du menu
            bool quitter = false;

            // Boucle de menu : à chaque tour, on réaffiche les options et on attend un choix
            while (!quitter)
            {
                Console.Clear(); // Nettoie l'écran pour que l'interface soit lisible
                Console.WriteLine("=== JEU DES MOTS GLISSES ===\n");

                // Message d'information important : "0" est une commande de retour
                Console.WriteLine("Tapez 0 à tout moment pendant la configuration pour revenir au menu.\n");

                // Affichage des trois options possibles
                Console.WriteLine("1 - Jouer à partir d'un fichier CSV");
                Console.WriteLine("2 - Jouer à partir d'un plateau généré aléatoirement");
                Console.WriteLine("3 - Quitter");
                Console.Write("\nVotre choix : ");

                // Lecture d'un caractère (pratique pour les menus)
                // ReadKey(true) = n'affiche pas la touche tapée dans la console
                char choix = Console.ReadKey(true).KeyChar;

                // On redirige vers la configuration selon le choix
                if (choix == '1')
                {
                    // Mode "plateau depuis fichier"
                    Configuration(true);
                }
                else if (choix == '2')
                {
                    // Mode "plateau aléatoire"
                    Configuration(false);
                }
                else if (choix == '3')
                {
                    // On demande de quitter : on sort de la boucle
                    quitter = true;
                }
                else
                {
                    // Saisie invalide : on avertit et on attend une touche
                    Console.WriteLine("Choix invalide. Appuyez sur une touche...");
                    Console.ReadKey();
                }
            }
        }

        /// <summary>
        /// Configuration complète de la partie :
        /// - saisie des noms des joueurs
        /// - création du plateau (CSV ou aléatoire + dimensions)
        /// - chargement du dictionnaire
        /// - choix des paramètres temps
        /// - création de l'objet Jeu + lancement de la boucle
        /// </summary>
        public static void Configuration(bool depuisFichier)
        {
            Console.Clear();

            // Sans ces deux fichiers, la partie ne peut pas être créée
            if (!File.Exists("Lettres.txt") || !File.Exists("MotsFrancais.txt"))
            {
                Console.WriteLine("Lettres.txt ou MotsFrancais.txt est introuvable.");
                Console.WriteLine("Lancez le jeu depuis le dossier \"Fichiers Annexes\".");
                Console.WriteLine("\nAppuyez sur une touche pour revenir au menu...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("--- CONFIGURATION DE LA PARTIE ---\n");
            Console.WriteLine("(Tapez 0 à tout moment pour revenir au menu)\n");

            // SAISIE JOUEUR 1

            // Variable de travail pour stocker le nom tapé au clavier.
            string nom = "";

            // Permet de boucler tant que le nom n'est pas valide.
            bool saisieValide = false;

            while (!saisieValide)
            {
                Console.Write("Nom du Joueur 1 : ");
                nom = Console.ReadLine();

                // ReadLine peut renvoyer null (cas rare mais possible), donc on sécurise en remplaçant par chaîne vide
                if (nom == null)
                {
                    nom = "";
                }

                // Trim : supprime les espaces avant/après (on évite "   " comme nom)
                nom = nom.Trim();

                // Si l'utilisateur tape "0", on retourne au menu principal
                if (nom == RETOUR_MENU)
                {
                    return;
                }

                // Condition de validité : nom non vide.
                if (nom.Length > 0)
                {
                    saisieValide = true;
                }
                else
                {
                    Console.WriteLine("Le nom du joueur ne peut pas être vide\n");
                }
            }

            // Construction du joueur 1 (le constructeur gère aussi la mise en forme/limite longueur)
            Joueur j1 = new Joueur(nom);

            // SAISIE JOUEUR 2

            // On réutilise le même schéma que pour le joueur 1
            saisieValide = false;

            while (!saisieValide)
            {
                Console.Write("Nom du Joueur 2 : ");
                nom = Console.ReadLine();

                if (nom == null)
                {
                    nom = "";
                }

                nom = nom.Trim();

                if (nom == RETOUR_MENU)
                {
                    return;
                }

                if (nom.Length > 0)
                {
                    saisieValide = true;
                }
                else
                {
                    Console.WriteLine("Le nom du joueur ne peut pas être vide\n");
                }
            }

            // Construction du joueur 2
            Joueur j2 = new Joueur(nom);

            // CREATION DU PLATEAU

            // On déclare ici la variable "plateau"
            // Elle sera initialisée selon le mode choisi : fichier ou aléatoire
            Plateau plateau;

            if (depuisFichier)
            {
                // MODE CSV : on demande un fichier existant

                bool fichierOK = false; // devient true quand on a un fichier valide
                string nomFichier = ""; // contiendra le nom final validé

                while (!fichierOK)
                {
                    Console.Write("\nNom du fichier CSV (ex : Plateau1.csv) : ");
                    string saisie = Console.ReadLine();

                    // Sécurité null
                    if (saisie == null)
                    {
                        saisie = "";
                    }

                    // On nettoie la saisie
                    saisie = saisie.Trim();

                    // Retour menu si "0"
                    if (saisie == RETOUR_MENU)
                    {
                        return;
                    }

                    // Si l'utilisateur appuie juste sur Entrée, on propose un fichier par défaut
                    if (saisie.Length == 0)
                    {
                        saisie = "Plateau1.csv";
                    }

                    // File.Exists vérifie l'existence réelle du fichier sur disque
                    if (File.Exists(saisie))
                    {
                        fichierOK = true;
                        nomFichier = saisie;
                    }
                    else
                    {
                        // Si le fichier n'existe pas : message d'erreur et nouvelle tentative
                        Console.WriteLine("Fichier introuvable : " + saisie);
                        Console.WriteLine("Réessayez ou tapez 0 pour revenir au menu.\n");
                    }
                }

                // Création du plateau à partir du CSV
                // Le constructeur Plateau(string fichierCsv) se charge de lire et remplir la matrice
                plateau = new Plateau(nomFichier);
            }
            else
            {
                // MODE ALEATOIRE : on demande les dimensions
                // Ici on ajoute la fonctionnalité : l'utilisateur choisit hauteur/largeur
                // Si saisie invalide : on prend 8 par défaut
                // Contrainte minimale : on force au moins 2 pour éviter une grille trop petite

                Console.Write("\nHauteur du plateau (défaut = 8) : ");
                string saisieHauteur = Console.ReadLine();

                if (saisieHauteur == null)
                {
                    saisieHauteur = "";
                }

                saisieHauteur = saisieHauteur.Trim();

                if (saisieHauteur == RETOUR_MENU)
                {
                    return;
                }

                int h;
                if (saisieHauteur.Length == 0)
                {
                    // L'utilisateur ne tape rien : valeur par défaut
                    h = 8;
                }
                else
                {
                    // On tente de convertir la saisie en entier
                    // On utilise try/catch
                    try
                    {
                        h = int.Parse(saisieHauteur);

                        // Si l'entier est trop petit, on revient au défaut
                        if (h < 2)
                        {
                            h = 8;
                        }
                    }
                    catch
                    {
                        // Si conversion impossible (ex : "abc"), on revient au défaut
                        h = 8;
                    }
                }

                Console.Write("Largeur du plateau (défaut = 8) : ");
                string saisieLargeur = Console.ReadLine();

                if (saisieLargeur == null)
                {
                    saisieLargeur = "";
                }

                saisieLargeur = saisieLargeur.Trim();

                if (saisieLargeur == RETOUR_MENU)
                {
                    return;
                }

                int l;
                if (saisieLargeur.Length == 0)
                {
                    l = 8;
                }
                else
                {
                    try
                    {
                        l = int.Parse(saisieLargeur);

                        if (l < 2)
                        {
                            l = 8;
                        }
                    }
                    catch
                    {
                        l = 8;
                    }
                }

                // Création du plateau aléatoire :
                // - Lettres.txt sert à construire le réservoir et les poids
                // - h et l viennent de l'utilisateur (ou défaut)
                plateau = new Plateau("Lettres.txt", h, l);
            }

            // DICTIONNAIRE
            // On charge le dictionnaire une fois après la création du plateau
            // Le fichier MotsFrancais.txt est lu dans le constructeur Dictionnaire
            Console.WriteLine("\nChargement du dictionnaire...");
            Dictionnaire dico = new Dictionnaire("MotsFrancais.txt");

            // Si plateau aléatoire, on essaye de garantir qu'il existe au moins un mot jouable
            // (Sinon la partie pourrait être "impossible" dès le départ)
            if (!depuisFichier)
            {
                AssurerMotJouable(plateau, dico);
            }

            // TEMPS PAR TOUR
            // Temps maximum laissé au joueur pour saisir un mot pendant son tour
            Console.Write("\nTemps par tour (secondes, défaut = 60) : ");
            string saisieTemps = Console.ReadLine();

            if (saisieTemps == null)
            {
                saisieTemps = "";
            }

            saisieTemps = saisieTemps.Trim();

            if (saisieTemps == RETOUR_MENU)
            {
                return;
            }

            // Conversion sécurisée en int, sinon valeur par défaut
            try
            {
                tempsParTour = int.Parse(saisieTemps);

                // Un temps <= 0 n'a pas de sens : on remet le défaut
                if (tempsParTour <= 0)
                {
                    tempsParTour = 60;
                }
            }
            catch
            {
                tempsParTour = 60;
            }

            // DUREE TOTALE
            // Durée globale de la partie (en minutes)
            Console.Write("Durée totale (minutes, défaut = 2) : ");
            string saisieMinutes = Console.ReadLine();

            if (saisieMinutes == null)
            {
                saisieMinutes = "";
            }

            saisieMinutes = saisieMinutes.Trim();

            if (saisieMinutes == RETOUR_MENU)
            {
                return;
            }

            // Conversion sécurisée.
            int minutes;
            try
            {
                minutes = int.Parse(saisieMinutes);

                if (minutes <= 0)
                {
                    minutes = 2;
                }
            }
            catch
            {
                minutes = 2;
            }

            // On calcule la date/heure de fin :
            // DateTime.Now = "maintenant"
            // AddMinutes(minutes) = "maintenant + minutes"
            finPartie = DateTime.Now.AddMinutes(minutes);

            // Création de l'objet Jeu (moteur de partie) :
            // - plateau
            // - dictionnaire
            // - joueur 1 et joueur 2
            partie = new Jeu(plateau, dico, j1, j2);

            // On réinitialise le compteur de tours sans mot
            toursSansMot = 0;

            // Lancement de la boucle principale
            LancerBoucleJeu();
        }

        // BOUCLE PRINCIPALE
        private static void LancerBoucleJeu()
        {
            bool enCours = true;
            retourMenu = false;

            // Boucle globale : elle s'arrête quand une condition de fin est atteinte
            while (enCours)
            {
                // 1) Fin de partie par temps global
                if (DateTime.Now >= finPartie)
                {
                    Console.Clear();
                    Console.WriteLine("FIN DE PARTIE : temps écoulé\n");
                    AfficherResultats();
                    enCours = false;
                }
                // 2) Fin de partie si le plateau est vide (plus de lettres)
                else if (partie.Plateau.EstVide())
                {
                    Console.Clear();
                    Console.WriteLine("FIN DE PARTIE : plateau vide\n");
                    AfficherResultats();
                    enCours = false;
                }
                else
                {
                    // Sinon, on joue un tour complet
                    JouerUnTour();

                    // Un joueur a tapé 0 : on quitte la partie
                    if (retourMenu)
                    {
                        return;
                    }

                    // 3) Fin de partie si personne ne trouve de mot pendant 4 tours consécutifs
                    if (toursSansMot >= 4)
                    {
                        Console.Clear();
                        Console.WriteLine("FIN DE PARTIE : aucun mot trouvé depuis 4 tours\n");
                        AfficherResultats();
                        enCours = false;
                    }
                }
            }

            // À la fin, on laisse l'utilisateur lire avant de revenir au menu
            Console.WriteLine("\nAppuyez sur une touche pour revenir au menu...");
            Console.ReadKey();
        }

        // TOUR DE JEU
        private static void JouerUnTour()
        {
            Console.Clear();

            // Joueur actuel = joueur qui doit jouer maintenant
            Joueur j = partie.JoueurActuel;

            // Adversaire = l'autre joueur (sans opérateur ternaire)
            Joueur adv;

            if (partie.IndexJoueurActuel == 0)
            {
                adv = partie.Joueurs[1];
            }
            else
            {
                adv = partie.Joueurs[0];
            }

            // Affichage du contexte (qui joue et scores)
            Console.WriteLine("Tour de : " + j.Nom + " (score : " + j.Score + " pts)");
            Console.WriteLine("Adversaire : " + adv.Nom + " (score : " + adv.Score + " pts)\n");

            // Affichage du plateau actuel (grille de lettres)
            partie.Plateau.Afficher();

            // Affichage des mots déjà trouvés par le joueur actuel
            // Cela permet d'éviter de retaper un mot déjà validé
            Console.WriteLine("\nMots déjà trouvés :");
            Console.WriteLine(j.toString());

            // On fixe l'heure de fin du tour : c'est "maintenant + tempsParTour secondes"
            DateTime fin = DateTime.Now.AddSeconds(tempsParTour);

            // Booléen qui devient vrai dès qu'un mot est validé pendant ce tour
            bool motValide = false;

            // Tant que le temps n'est pas écoulé ET qu'aucun mot valide n'a été trouvé, le joueur peut retenter plusieurs mots
            while (DateTime.Now < fin && !motValide)
            {
                // Calcul du temps restant en secondes (arrondi à l'entier)
                int restant = (int)(fin - DateTime.Now).TotalSeconds;
                Console.WriteLine("\nIl vous reste " + restant + " secondes :");

                // Lecture du mot saisi
                string mot = Console.ReadLine();

                if (mot == null)
                {
                    mot = "";
                }

                // Normalisation : on travaille en MAJUSCULE pour cohérence globale
                mot = mot.Trim().ToUpper();

                // Commande retour menu
                if (mot == RETOUR_MENU)
                {
                    // On quitte le tour, puis la boucle principale s'arrête
                    retourMenu = true;
                    return;
                }

                // ReadLine bloque : le temps a pu s'écouler pendant la saisie
                // Dans ce cas, le mot n'est pas pris en compte
                if (DateTime.Now >= fin)
                {
                    break;
                }

                if (mot.Length == 0)
                {
                    // Mot vide : on ne tente même pas la validation
                    Console.WriteLine("Mot vide. Réessayez.");
                }
                else
                {
                    // On demande au moteur de jeu de valider et appliquer le mot
                    // Si ok :
                    // - plateau mis à jour
                    // - mot enregistré dans la liste du joueur
                    // - score mis à jour
                    // - changement de joueur automatique (dans Jeu)
                    bool ok = partie.JouerLeMot(mot);

                    if (ok)
                    {
                        // Mot validé : on finit le tour
                        Console.WriteLine("Mot validé !");
                        motValide = true;

                        // On remet à zéro le compteur de tours sans mot
                        toursSansMot = 0;

                        // Petite pause pour laisser le joueur voir le message
                        Thread.Sleep(1500);
                    }
                    else
                    {
                        // Mot invalide : on laisse le joueur retenter tant que le temps n'est pas écoulé
                        Console.WriteLine("Mot invalide. Réessayez.");
                        Thread.Sleep(1500);
                    }
                }
            }

            // Si le joueur n'a validé aucun mot avant la fin du chrono
            if (!motValide)
            {
                Console.WriteLine("Temps écoulé, tour perdu.");

                // On incrémente le compteur de tours sans mot
                toursSansMot++;

                Thread.Sleep(1500);

                // Important : Dans ce cas (mot non validé), Jeu n'a pas changé de joueur automatiquement, donc on le fait ici
                partie.ChangerJoueur();
            }
        }

        // RESULTATS
        private static void AfficherResultats()
        {
            // Récupération des deux joueurs
            Joueur j1 = partie.Joueurs[0];
            Joueur j2 = partie.Joueurs[1];

            Console.WriteLine("--- RESULTATS FINAUX ---");
            Console.WriteLine(j1.Nom + " : " + j1.Score + " pts");
            Console.WriteLine(j2.Nom + " : " + j2.Score + " pts");

            // Comparaison des scores pour désigner le gagnant
            if (j1.Score > j2.Score)
            {
                Console.WriteLine("Victoire de " + j1.Nom + " !");
            }
            else if (j2.Score > j1.Score)
            {
                Console.WriteLine("Victoire de " + j2.Nom + " !");
            }
            else
            {
                Console.WriteLine("Match nul...");
            }
        }

        // GESTION DES ERREURS
        // Ces méthodes sont appelées depuis Jeu.cs
        // L'idée : Jeu gère la logique, Interface gère le message utilisateur

        public static void ErreurMotTropCourt(string mot)
        {
            Console.WriteLine("\nErreur : un mot doit contenir au moins 2 lettres.");
        }

        public static void ErreurMotInconnu(string mot)
        {
            Console.WriteLine("\nErreur : \"" + mot + "\" n'est pas dans le dictionnaire.");
        }

        public static void ErreurMotDejaTrouve(string mot)
        {
            Console.WriteLine("\nErreur : \"" + mot + "\" a déjà été trouvé.");
        }

        public static void ErreurRechercheMot(string mot)
        {
            Console.WriteLine("\nErreur : impossible de former \"" + mot + "\" sur le plateau.");
        }

        // GARANTIE MOT JOUABLE
        private static void AssurerMotJouable(Plateau plateau, Dictionnaire dico)
        {
            // Nombre maximal de tentatives pour trouver un mot jouable
            const int MAX = 200;

            // ok devient true dès qu'on trouve un mot jouable sur le plateau
            bool ok = false;

            // Compteur de tentatives
            int essais = 0;

            // Tant qu'on n'a pas trouvé ET qu'on n'a pas dépassé MAX essais
            while (essais < MAX && !ok)
            {
                // On pioche un indice aléatoire dans le dictionnaire
                int i = Plateau.NombreAleatoire(0, dico.NbMots);

                // On récupère le mot correspondant
                string mot = dico.MotIndice(i);

                // On filtre : un mot jouable doit rentrer dans la hauteur (car insertion verticale possible)
                if (mot.Length >= 2 && mot.Length <= plateau.Hauteur)
                {
                    // Si Recherche_Mot renvoie non null, c'est qu'on arrive à tracer le mot sur la grille
                    if (plateau.Recherche_Mot(mot) != null)
                    {
                        ok = true;
                    }
                }

                // On incrémente le compteur d'essais pour éviter boucle infinie
                essais++;
            }

            // Si on n'a pas trouvé après MAX essais, on force un mot dans la grille pour éviter une partie injouable
            if (!ok)
            {
                string motForce = "";

                // On choisit un mot d'une longueur correcte
                while (motForce.Length < 2 || motForce.Length > plateau.Hauteur)
                {
                    int ind = Plateau.NombreAleatoire(0, dico.NbMots);
                    motForce = dico.MotIndice(ind);
                }

                // On insère ce mot verticalement en bas du plateau
                plateau.InsererMotVerticalBas(motForce);
            }
        }
    }
}