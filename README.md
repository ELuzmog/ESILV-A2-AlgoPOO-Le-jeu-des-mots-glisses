# Le jeu des mots glissés

![C#](https://img.shields.io/badge/C%23-.NET%2010-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Console](https://img.shields.io/badge/interface-console-333333?style=flat-square)
![Licence MIT](https://img.shields.io/badge/licence-MIT-lightgrey?style=flat-square)

Jeu de lettres à deux joueurs, dans la console. Chacun cherche à son tour un mot sur la grille. Les lettres trouvées disparaissent et celles du dessus tombent, donc la grille change à chaque coup.

Projet du module Algorithmique et programmation orientée objet, 2e année à l'ESILV (décembre 2025).

## Règles

- La première lettre du mot se trouve sur la ligne du bas. Les suivantes se touchent, diagonales comprises, et une case ne sert qu'une fois par mot.
- Le mot doit figurer dans le dictionnaire (environ 130 000 mots) et ne pas avoir déjà été trouvé.
- Le score est la somme des poids des lettres, multipliée par la longueur du mot.
- La partie s'arrête quand le temps est écoulé, quand la grille est vide ou après quatre tours sans mot trouvé.

## Côté code

| Classe | Rôle |
|---|---|
| `Plateau` | Génère la grille ou la lit dans un CSV, cherche les mots par retour sur trace, fait tomber les lettres, calcule les scores |
| `Dictionnaire` | Trie les mots et les retrouve par recherche dichotomique récursive |
| `Jeu` | Alterne les joueurs et valide les mots |
| `Joueur` | Garde le nom, le score et les mots trouvés |
| `Interface` | Gère les menus, les saisies et l'affichage |

## Lancer le projet

Il faut le SDK .NET 10. Le programme lit ses fichiers dans le dossier courant, donc lance-le depuis `Fichiers Annexes` :

```bash
git clone https://github.com/ELuzmog/ESILV-A2-AlgoPOO-Le-jeu-des-mots-glisses.git
cd "ESILV-A2-AlgoPOO-Le-jeu-des-mots-glisses/Fichiers Annexes"
dotnet run --project ../A2_AlgorithmiquePOO_Projet.csproj
```

Au menu, choisis une grille aléatoire ou l'un des dix plateaux fournis, de `Plateau1.csv` à `Plateau10.csv`. Pour ouvrir la solution `.slnx`, il faut une version récente de Visual Studio (le projet a été fait avec la version 2026).

## Auteurs

Joseph Pham et Eliot Ohayon. Le diagramme UML et le document explicatif sont à la racine du dépôt. Code sous licence [MIT](LICENSE).
