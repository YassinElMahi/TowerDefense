# Rapport du projet Tower Defense

## Introduction

Tower Defense est un jeu de stratégie en temps réel réalisé en C# avec Avalonia. Le joueur défend une base en plaçant des tours le long du chemin. Il gagne de l’or en éliminant les ennemis et peut le dépenser pour construire ou améliorer ses tours.

`TowerDefense.Core` contient les règles du jeu. L’application Avalonia affiche la carte, les PV et les scores. Elle transmet à la partie les clics du joueur et fait avancer le jeu à chaque événement du minuteur.

## Tours et ciblage

Une tour coûte 20 pièces d’or. Son amélioration coûte 15 pièces et sa revente rapporte 10 pièces. Chaque ennemi éliminé rapporte également 10 pièces. La tour simple touche une cible, la tour de zone frappe tous les ennemis à portée et la tour ralentissante touche et ralentit un ennemi voisin.

Le menu de ciblage permet de choisir le premier ennemi à portée, le plus proche de la tour, celui qui a le moins de PV ou celui qui est le plus avancé sur le chemin. Les tours simples et ralentissantes appliquent ce choix à leur prochaine attaque.

## Ennemis et vagues

Les deux vagues sont réglées dans `TowerDefense.App/waves.json`. La première envoie trois ennemis à 1,4 seconde d’intervalle. La deuxième en envoie quatre, à une seconde d’intervalle. Pour changer l’ordre d’apparition, il suffit de déplacer les entrées dans le fichier.

L’ennemi standard a 2 PV et retire 1 PV à la base s’il l’atteint. Le rapide est plus fragile, avec 1 PV, mais il avance deux fois plus vite et inflige 2 dégâts. Le résistant a 4 PV et avance deux fois moins vite que le standard, mais il inflige 3 dégâts. Les trois profils utilisent le même code de déplacement. Le jeu lit leurs caractéristiques dans le fichier JSON.

La deuxième vague commence dès que tous les ennemis de la première ont été éliminés ou ont atteint la base. Le joueur garde ses tours, son or et les PV restants. Lors du test sans poser de tour, la base est passée de 10 à 4 PV après la première vague, puis à 0 pendant la deuxième. Le jeu a alors affiché « Défaite ».

## Ajout d’un profil d’ennemi

Pour vérifier que le jeu peut charger un nouveau profil, cette entrée a été ajoutée à la première vague dans `waves.json` :

```json
{ "health": 6, "moveIntervalMs": 1050, "baseDamage": 2 }
```

Cet ennemi a 6 PV, avance d’une case toutes les 1,05 seconde et retire 2 PV à la base s’il l’atteint. Sans poser de tour, la base avait 2 PV au début de la deuxième vague, contre 4 avec la configuration initiale. Seul le fichier JSON a été modifié pour ce test.

## Déroulement des vagues

Les ennemis arrivent les uns après les autres et avancent vers la base. Les tours essaient de les arrêter en chemin. Chaque ennemi qui atteint la base lui fait perdre des PV.

La vague suivante commence quand tous les ennemis de la vague en cours sont apparus et que chacun a été éliminé ou a atteint la base. Si la base tombe à 0 PV, la partie se termine par une défaite. Si elle a encore des PV à la fin de la dernière vague, le joueur gagne.

## Sort de réparation

Pendant la partie, le joueur peut réparer sa base une seule fois. Le sort
rend jusqu’à 3 PV, sans dépasser les 10 PV de départ. Le bouton devient
disponible dès que la base perd des PV. Après utilisation, il affiche
« Réparation utilisée ».

Le joueur peut s’en servir dès les premiers dégâts ou le garder pour une
vague plus difficile. Par exemple, à 9 PV, le sort ne rend qu’un seul PV,
alors qu’à 7 PV, il en rend trois.

## Choix de conception

### Design patterns

**Strategy.** La recherche des ennemis à portée est commune aux tours simples et ralentissantes. Le délégué `TargetingStrategy` permet de choisir la règle qui départage ces ennemis. Quand le joueur sélectionne « Moins de PV », par exemple, les tours utilisent cette règle dès leur prochain tir.

**Observer.** La fenêtre s’abonne aux événements des contrôles Avalonia et du minuteur. Quand le menu déclenche `SelectionChanged`, la fenêtre transmet le nouveau ciblage à la partie. Quand le minuteur déclenche `Tick`, elle fait avancer le modèle et rafraîchit l’affichage.

### Principes SOLID

**Responsabilité unique.** `GameSession` gère les règles de la partie, comme les vagues et les dégâts à la base. `ScoreStore` s’occupe de la lecture, du classement et de la sauvegarde des scores. Le modèle du jeu peut être utilisé sans ouvrir une fenêtre Avalonia.

**Principe ouvert/fermé.** Pour ajouter une règle de ciblage, on écrit une méthode compatible avec `TargetingStrategy`, puis on la propose dans le menu. Le code de l’attaque et du filtrage des ennemis à portée peut utiliser cette nouvelle règle sans modification.

## Diagrammes

### Diagramme de classes

![Relations entre les principales classes](docs/diagramme-classes.png)

### Diagramme de séquence

![Interactions lors de l’utilisation du sort de réparation](docs/diagramme-sequence.png)

### Diagramme d’activité

![Déroulement des vagues, victoire et défaite](docs/diagramme-activite-vagues.png)

## Vérifications

Avec des tours simples placées le long du chemin, la base a conservé ses 10 PV jusqu’à la fin de la deuxième vague. Le jeu a alors affiché « Victoire ».

Après avoir fermé et relancé le jeu, le même classement était affiché dès la première vague. Le jeu conserve jusqu’à dix scores. Le score d’une partie vaut dix fois les PV restants de la base.

## Conclusion

Le jeu propose trois types de tours, plusieurs règles de ciblage et un sort de réparation à usage unique. Les essais ont permis d’observer la victoire, la défaite et le rechargement du classement au démarrage. La configuration des vagues dans `waves.json` permet d’essayer un autre ordre d’apparition ou un nouveau profil d’ennemi à partir du même code C#.

