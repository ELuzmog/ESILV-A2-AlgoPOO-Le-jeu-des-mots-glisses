# 🎮 A2 – Algorithmique & Programmation Orientée Objet  
## Le jeu des mots glissés

Projet réalisé dans le cadre du module **Algorithmique & POO (A2 – ESILV)**  
**Auteurs :** Joseph PHAM & Eliot OHAYON

---

## 📌 Présentation du projet

Ce projet consiste à concevoir et développer un **jeu de lettres en console**, inspiré des jeux de recherche de mots sur une grille.  
Deux joueurs s’affrontent à tour de rôle en proposant des mots qu’ils doivent pouvoir **former sur un plateau de lettres**, selon des règles précises de déplacement.

Le projet met en œuvre les notions fondamentales vues en cours :
- Programmation orientée objet
- Manipulation de tableaux et de collections
- Recherche récursive (backtracking)
- Lecture / écriture de fichiers
- Structuration propre d’un projet C#

---

## 🧠 Principe du jeu

- Le jeu se joue à **deux joueurs**.
- Un plateau de lettres est soit :
  - chargé depuis un fichier **CSV**,  
  - soit **généré aléatoirement** à partir d’un fichier de configuration des lettres.
- À chaque tour :
  - un joueur propose un mot,
  - le mot est vérifié (longueur, dictionnaire, unicité, présence sur le plateau),
  - si valide, il est retiré du plateau et rapporte des points.
- La partie se termine :
  - lorsque le temps total est écoulé,
  - lorsque le plateau est vide,
  - ou après plusieurs tours consécutifs sans mot valide.

---

## 🧩 Architecture du projet

Le projet est structuré autour des classes suivantes :

- **`Interface`**  
  Gère l’intégralité des interactions utilisateur : menus, saisies, affichages, messages d’erreur.

- **`Jeu`**  
  Contient la logique de la partie : alternance des joueurs, validation des mots, mise à jour du score et du plateau.

- **`Plateau`**  
  Représente la grille de jeu et implémente :
  - la génération aléatoire,
  - la lecture CSV,
  - la recherche récursive des mots,
  - la mise à jour du plateau (gravité),
  - le calcul des scores.

- **`Dictionnaire`**  
  Charge les mots depuis un fichier texte, les trie et permet une recherche dichotomique récursive.

- **`Joueur`**  
  Représente un joueur (nom, score, mots trouvés).

Un **diagramme UML** est fourni pour illustrer les relations entre les classes.

---

## 📁 Organisation des fichiers

- `*.cs` : code source du projet  
- `Fichiers Annexes/`
  - `Lettres.txt` : configuration des lettres (occurrences, poids)
  - `MotsFrancais.txt` : dictionnaire utilisé par le jeu
  - `PlateauX.csv` : plateaux de test
- `Diagramme UML.pdf` : diagramme de classes
- `Document explicatif.pdf` : description détaillée du fonctionnement
- `README.md` : ce fichier

---

## 🛠️ Prérequis techniques

- **Langage :** C#
- **Framework :** .NET 10.0 (Core)
- **IDE :** Visual Studio 2026

---

## ⚠️ Compatibilité Visual Studio

> **ATTENTION**  
> Ce projet a été réalisé avec **Visual Studio 2026**.  
> Il utilise le format de solution **`.slnx`**.  
>  
> Si vous rencontrez des difficultés à l’ouverture du projet, veuillez **mettre à jour Visual Studio vers la version 2026**.

---

## 🚀 Lancer le projet

1. Cloner le dépôt GitHub :
   ```bash
   git clone https://github.com/ELuzmog/ESILV-A2-AlgoPOO-Le-jeu-des-mots-glisses.git