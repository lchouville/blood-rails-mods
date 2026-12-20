# Mods Blood Rails de la partie

## Installer (pour les non-devs)
1. Telecharger ce depot : bouton vert **Code > Download ZIP**, puis extraire.
2. Fermer le jeu, double-cliquer sur **install.bat**.
3. Coller le chemin du dossier du jeu (Steam > clic droit > Gerer > Parcourir les fichiers locaux).
4. Lancer le jeu. Le premier demarrage est long (plusieurs minutes) : c'est normal.

**Mise a jour** : relancer `install.bat`. **Desinstaller** : supprimer `winhttp.dll`, `doorstop_config.ini` et le dossier `BepInEx` dans le dossier du jeu.

## Pour ajouter un mod (dev)
Mettre la DLL dans `plugins/` (et sa config dans `config/`), puis push. Pas de dossier `bin/` ni `obj/`.
Si le jeu est mis a jour et plante, c'est probablement un mod a recompiler.
