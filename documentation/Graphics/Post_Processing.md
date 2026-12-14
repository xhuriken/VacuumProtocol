# Post-processing (SSOT)

## Profils (`Assets/4_Graphics/PostProcess/`)
- **Tout le post-process est dans ce dossier.** Le prefab **`PP_Volumes`** est le seul endroit où vivent les Volumes ; chaque scène (`MainMenu`, `Lobby`, `MECHA`) en a une instance, rangée sous `= RENDERING`. Ne jamais ajouter de Volume ailleurs.
- **`PP_Base`** : le look commun du jeu (tonemapping, bloom, vignette, color adjustments, aberration chromatique, lens distortion de base). Enfant `PP_Base` de `PP_Volumes` (layer `Default`, priorité 0). C'est **ici** qu'on règle le look en jeu.
- **`PP_Menu`** : uniquement les différences du menu (aujourd'hui : `LensDistortion`). Enfant `PP_Menu` de `PP_Volumes`, sur le layer **`PostUI`**, priorité 10. Seule la caméra UI voit ce layer.
- **Teinte de fond** : ce n'est pas du post-process. Le fond est la couleur de la Main Camera (menu, lobby) ou le `Background` de `UI_Menu_Pause` (pause). Les trois sont en noir pour avoir la même teinte partout.
- Un futur `PP_Game` (effets propres au jeu) suivra le même principe : un profil qui n'active que ses différences, sur un layer vu par la caméra du joueur.
- Les valeurs non cochées d'un profil delta reprennent celles de `PP_Base` : on n'y met jamais une copie du profil de base.

## Le CRT
Ce n'est pas un effet de profil : c'est le renderer feature `FullScreenPass` (`RetroShaderMat`, après le post-process) du renderer `PC_Renderer`. Il s'applique à **chaque caméra qui fait du post-process**.

## Une seule caméra fait le post-process
Si la caméra de jeu et la caméra UI le font toutes les deux, le CRT passe deux fois et l'image s'assombrit. `UIOverlayCamera.OwnsPostProcess` décide :
- **Menu principal** (`UI_Menu`, `_ownsPostProcess = true`) : la caméra UI fait le post-process de toute la pile (`PP_Base` + `PP_Menu`), la `Main Camera` non. La lens distortion couvre donc aussi le menu.
- **En jeu** (`UI_Menu_Pause`, `false`) : la caméra du joueur fait le post-process (`PP_Base`, motion blur), la caméra UI non.
- **Pause ouverte** : `InGameMenuController.SetMenuState` passe la main à la caméra UI → toute la pause prend le look menu. Fermée → retour à la caméra du joueur.

## Scripts qui modifient le post-process
`PlayerV2_FearEffects` (vignette de peur) et `GameplaySettingsConsumer` (motion blur) visent le volume global **de base** (layer différent de `PostUI`), jamais le volume du menu.
