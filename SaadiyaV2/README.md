# Prototype desktop Saadiya V2

Ce dossier contient le prototype Windows issu du dossier de travail SaadiyaV2. Le plan de livraison renvoie aux 24 tâches publiées dans `kitokoh/saadiya`, issues #17 à #40.

## Construction

Sous Windows, utiliser le compilateur .NET Framework et les assemblies WPF attendues par `compiler.cmd`. La commande crée `Saadiya.exe` dans ce dossier.

## État actuel

Cette branche est un prototype, pas un paquet de livraison. Le dossier de travail contenait un journal d’essai antérieur réussi et un échec de démarrage distinct avec une erreur de lecture XAML à `Window.Resources`. La preuve de construction Windows et la non-régression restent à établir dans l’issue #39. Les exécutables et les données locales d’essai ne sont pas inclus.