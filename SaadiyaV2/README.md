# Prototype desktop Saadiya V2

Ce dossier contient un prototype Windows WPF de l’atelier local Saadiya. Il ne publie rien automatiquement sur Facebook ou WhatsApp : il prépare des lots locaux et guide une validation manuelle. Le plan de livraison est suivi dans les 24 issues #17 à #40 du dépôt `kitokoh/saadiya`.

## Pré requis

- Windows 64 bits avec .NET Framework 4.x et son compilateur `csc.exe` dans `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319`.
- Aucun SDK .NET moderne, Python, service Laravel ou accès réseau n’est nécessaire pour compiler et lancer ce prototype.

## Construire et lancer

Dans PowerShell, depuis ce dossier :

```powershell
.\compiler.cmd
.\Saadiya.exe
```

Le script compile les sources et crée `Saadiya.exe` dans ce dossier. Les missions de l’application sont conservées dans le profil Windows courant, sous `%LOCALAPPDATA%\SaadiyaV2\Missions`.

## Recette locale

```powershell
.\compiler.cmd
.\Saadiya.exe --test
```

Le mode `--test` exécute les contrôles locaux sans compte social ni réseau, puis écrit `tests.log` dans un dossier `trial-*` créé dans le répertoire courant. Le prototype actuel passe neuf contrôles, dont l’import Facebook et WhatsApp, la reprise d’un lot et la fermeture d’un processus témoin. La recette ne prouve pas une publication réelle.

La GitHub Action `.github/workflows/saadiya-v2-windows.yml` répète la compilation et ces neuf contrôles sur Windows à chaque changement du prototype. Elle publie le SHA, la version de Windows et le journal en artefact conservé 30 jours.

## État et limites

La compilation et le mode de recette ont été exécutés sur Windows avec le compilateur .NET Framework fourni par le poste. Le chargement de `Window.xaml` passe dans cette recette. Un journal d’essai plus ancien contenait une erreur WPF à `Window.Resources`; il n’a pas été reproduit sur la révision de cette branche.

Cette branche reste un prototype. La validation sur une installation Windows propre, la comparaison avec la V1 installée, les parcours sociaux autorisés, la distribution et la signature restent à traiter dans les issues #20, #29, #30, #39 et #40. Les exécutables déjà livrés et les données locales d’essai ne sont pas versionnés.
