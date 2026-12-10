# Rapport du projet Tower Defense

## Ennemis et vagues

Les deux vagues sont réglées dans `TowerDefense.App/waves.json`. La première envoie trois ennemis à 1,4 seconde d’intervalle. La deuxième en envoie quatre, à une seconde d’intervalle. Pour changer l’ordre d’apparition, il suffit de déplacer les entrées dans le fichier.

L’ennemi standard a 2 PV et retire 1 PV à la base s’il l’atteint. Le rapide est plus fragile, avec 1 PV, mais il avance deux fois plus vite et inflige 2 dégâts. Le résistant a 4 PV et avance deux fois moins vite que le standard, mais il inflige 3 dégâts. Les trois profils utilisent le même code de déplacement. Le jeu lit leurs caractéristiques dans le fichier JSON.

La deuxième vague commence dès que tous les ennemis de la première ont été éliminés ou ont atteint la base. Le joueur garde ses tours, son or et les PV restants. Lors du test sans poser de tour, la base est passée de 10 à 4 PV après la première vague, puis à 0 pendant la deuxième. Le jeu a alors affiché « Défaite ».

## Ajout d’un profil d’ennemi

Avec des tours simples placées le long du chemin, la base a conservé ses 10 PV jusqu’à la fin de la deuxième vague. Le jeu a alors affiché « Victoire ».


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
