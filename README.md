# Tower Defense

Défendez votre base contre des vagues d’ennemis en construisant des tours le long du chemin.

## Lancer le jeu

Avec le SDK .NET 10 installé, ouvrez un terminal à la racine du dépôt et lancez la commande suivante.

```sh
dotnet run --project ./TowerDefense.App/TowerDefense.App.csproj
```

## Jouer

- Choisissez une tour dans le menu, puis faites un clic gauche sur une case verte pour la construire.
- Cliquez à gauche sur une tour pour l’améliorer ou à droite pour la revendre.
- Utilisez le menu **Ciblage** pour changer la priorité des tours simples et ralentissantes en cours de partie.
- Cliquez sur **Réparer la base** après avoir perdu des PV. Le sort rend jusqu’à 3 PV, une seule fois par partie.
- Pour gagner, gardez la base en vie jusqu’à la fin de la dernière vague. Le classement s’affiche sous la carte.

Le [rapport du projet](RAPPORT.md) présente le fonctionnement du jeu et les choix de conception.