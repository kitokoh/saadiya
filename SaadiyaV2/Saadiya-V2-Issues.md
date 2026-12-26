# Saadiya Desktop V2 · Plan de livraison

Les 24 tâches de ce plan sont publiées dans kitokoh/saadiya, issues #17 à #40. Les identifiants SD restent les repères internes. Les critères se cochent après vérification de la révision livrée.

**Produit** — Automatiser les tâches répétitives sur le poste Windows. Priorité aux réseaux sociaux et à la continuité des usages payants. L’ERP reste hors périmètre. La suite métier Laravel fournit à terme l’identité, sans dépendance à un serveur FastAPI local.

**Ordre de travail** — Commencer en parallèle par SD-01, SD-03 et SD-04. Examiner le remplacement volontaire du planificateur dans SD-02 avant toute manipulation sur un poste client. Préparer SD-05 à SD-09 et SD-10 à SD-12, puis réunir ces deux parcours en SD-13 et SD-14. Ouvrir la discussion du contrat Laravel SD-17 dès la conception. Avant une diffusion commerciale, exiger SD-23 et SD-24 et toutes leurs dépendances, même si certaines sont classées P1.

**Priorités** — P0 protège l’existant ou prouve le cœur métier. P1 complète la continuité de service. P2 étend les canaux après preuve du premier parcours. Un lot de données préparé, un processus démarré, un résultat déclaré par l’opérateur et une publication confirmée par la plateforme sont quatre preuves différentes.

**Point de départ** — Saadiya main 9db1fb8. Le contrôleur marketing_robots_controller.py de la refonte modifie un statut alors que la télécommande historique démarre des programmes. La version commercialisée est la référence de recette. L’inventaire du dépôt ne permet pas de garantir que le binaire vendu correspond à cette révision.

## Index

| ID | Priorité | Issue | Dépendances |
|---|---|---|---|
| [SD-01](https://github.com/kitokoh/saadiya/issues/17) | P0 | Établir la référence de la V1 commercialisée | Aucune |
| [SD-02](https://github.com/kitokoh/saadiya/issues/18) | P0 | Documenter la remise à zéro volontaire du planificateur | [SD-01](https://github.com/kitokoh/saadiya/issues/17) |
| [SD-03](https://github.com/kitokoh/saadiya/issues/19) | P0 | Assainir les données avant livraison | Aucune |
| [SD-04](https://github.com/kitokoh/saadiya/issues/20) | P0 | Créer l’atelier Windows autonome | Aucune |
| [SD-05](https://github.com/kitokoh/saadiya/issues/21) | P0 | Importer les publications et groupes Facebook | [SD-04](https://github.com/kitokoh/saadiya/issues/20) |
| [SD-06](https://github.com/kitokoh/saadiya/issues/22) | P0 | Importer et personnaliser les messages WhatsApp | [SD-04](https://github.com/kitokoh/saadiya/issues/20) |
| [SD-07](https://github.com/kitokoh/saadiya/issues/23) | P0 | Figer et vérifier un lot de travail | SD-05, SD-06 |
| [SD-08](https://github.com/kitokoh/saadiya/issues/24) | P0 | Planifier les préparations et reprendre hors ligne | [SD-07](https://github.com/kitokoh/saadiya/issues/23) |
| [SD-09](https://github.com/kitokoh/saadiya/issues/25) | P0 | Guider la publication dans le navigateur | [SD-07](https://github.com/kitokoh/saadiya/issues/23) |
| [SD-10](https://github.com/kitokoh/saadiya/issues/26) | P0 | Cartographier les instances et profils réels | SD-01, SD-04 |
| [SD-11](https://github.com/kitokoh/saadiya/issues/27) | P0 | Superviser les robots de la V1 | [SD-10](https://github.com/kitokoh/saadiya/issues/26) |
| [SD-12](https://github.com/kitokoh/saadiya/issues/28) | P0 | Arrêter la bonne mission et reprendre après incident | [SD-11](https://github.com/kitokoh/saadiya/issues/27) |
| [SD-13](https://github.com/kitokoh/saadiya/issues/29) | P0 | Piloter un vrai parcours Facebook de bout en bout | SD-08, SD-09, SD-12 |
| [SD-14](https://github.com/kitokoh/saadiya/issues/30) | P0 | Piloter un vrai parcours WhatsApp de bout en bout | SD-08, SD-09, SD-12 |
| [SD-15](https://github.com/kitokoh/saadiya/issues/31) | P1 | Exécuter plusieurs missions sans collision | SD-13, SD-14 |
| [SD-16](https://github.com/kitokoh/saadiya/issues/32) | P1 | Restaurer la planification Windows native | SD-02, SD-08, SD-12 |
| [SD-17](https://github.com/kitokoh/saadiya/issues/33) | P1 | Déléguer la connexion à Laravel par navigateur | [SD-04](https://github.com/kitokoh/saadiya/issues/20) |
| [SD-18](https://github.com/kitokoh/saadiya/issues/34) | P1 | Conserver les droits des clients payants | SD-01, SD-17 |
| [SD-19](https://github.com/kitokoh/saadiya/issues/35) | P1 | Retrouver la télécommande compacte | SD-12, SD-15 |
| [SD-20](https://github.com/kitokoh/saadiya/issues/36) | P1 | Gérer bibliothèque de médias et stratégies | SD-05, SD-06, SD-09 |
| [SD-21](https://github.com/kitokoh/saadiya/issues/37) | P2 | Qualifier les autres robots réseau par réseau | SD-01, SD-12 |
| [SD-22](https://github.com/kitokoh/saadiya/issues/38) | P1 | Valider les langues de la V1 | SD-04, SD-09 |
| [SD-23](https://github.com/kitokoh/saadiya/issues/39) | P0 | Automatiser la recette de non-régression | SD-03, SD-13, SD-14 |
| [SD-24](https://github.com/kitokoh/saadiya/issues/40) | P0 | Livrer la V2 pilote à côté de la V1 | SD-16, SD-18, SD-19, SD-22, SD-23 |

## A · Référence commerciale et protection des postes

### [SD-01] Établir la référence de la V1 commercialisée

**P0 · Lot A**<br>
Dépend de la seule disponibilité du périmètre de test.

Inventorier sur une copie autorisée la version installée, les  exécutables, les profils et les actions vendues. Comparer au dépôt sans extraire de secrets.

#### Critères de validation

- [ ] Pour chaque bouton, associer entrée, effet attendu, preuve et méthode d’arrêt.
- [ ] Rejouer une préparation Facebook et WhatsApp sur données fictives sans publication.

#### Référence

telecommande/telecommande.py et main.spec

Joindre la révision et la preuve de recette, sans données client.

### [SD-02] Documenter la remise à zéro volontaire du planificateur

**P0 · Lot A**<br>
Dépend de SD-01.

Distinguer le remplacement des activités Saadiya et la remise à zéro globale voulue par le propriétaire. Isoler la seconde dans une action administrative distincte et présenter sa portée exacte.

#### Critères de validation

- [ ] Un import invalide ne modifie rien. Un remplacement normal conserve une tâche tierce témoin.
- [ ] En machine virtuelle jetable, vérifier aperçu des suppressions, confirmation explicite, sauvegarde, restauration et rapport des refus Windows.

#### Référence

statistique/activiteprogramme.py, lignes 1708 à 1781

Joindre la révision et la preuve de recette, sans données client.

### [SD-03] Assainir les données avant livraison

**P0 · Lot A**<br>
Dépend de la seule disponibilité du périmètre de test.

Séparer clés, données client, profils et données de démonstration. Vérifier avec le propriétaire les éléments historiquement exposés et organiser leur remplacement si nécessaire.

#### Critères de validation

- [ ] Le paquet V2 ne contient aucune donnée V1 privée et aucun exécutable historique.
- [ ] Un contrôle de livraison rejette une clé ou une base de test injectée. Aucune valeur sensible dans les journaux.

#### Référence

main.spec et resources/data

Joindre la révision et la preuve de recette, sans données client.

## B · Atelier local Facebook et WhatsApp

### [SD-04] Créer l’atelier Windows autonome

**P0 · Lot B**<br>
Dépend de la seule disponibilité du périmètre de test.

Prévoir création, file de missions, télécommande et persistance locale par utilisateur. Maintenir la V1 installée en parallèle.

#### Critères de validation

- [ ] Démarrer hors ligne sur Windows propre, sans Python, service Laravel ni FastAPI.
- [ ] Fermer, rouvrir et retrouver les missions. Vérifier que les dossiers V1 sont inchangés.

#### Référence

main.py et leopardo_v2/app/main.py

Joindre la révision et la preuve de recette, sans données client.

### [SD-05] Importer les publications et groupes Facebook

**P0 · Lot B**<br>
Dépend de SD-04.

Lire posts avec text et image, puis groups sous forme de liens ou de fiches avec link. Permettre la sélection d’une variante.

#### Critères de validation

- [ ] Les deux formats V1 produisent la même destination normalisée. Deux liens identiques donnent une seule cible.
- [ ] Refuser les hôtes étrangers et les fichiers mal formés. Afficher les médias à resélectionner sans modifier la source.

#### Référence

resources/demoData et facebooksmodule/libs/scraper.py

Joindre la révision et la preuve de recette, sans données client.

### [SD-06] Importer et personnaliser les messages WhatsApp

**P0 · Lot B**<br>
Dépend de SD-04.

Lire les tableaux wamessage.json et wacontact.json. Remplacer {name} individuellement et préserver les caractères multilingues.

#### Critères de validation

- [ ] Deux contacts distincts donnent deux aperçus corrects. Les doublons de numéro sont regroupés.
- [ ] Signaler une donnée incomplète et refuser toute pièce non prise en charge sans perte silencieuse.

#### Référence

instancesLab/wabon-main/wabon-main/envoie.py

Joindre la révision et la preuve de recette, sans données client.

### [SD-07] Figer et vérifier un lot de travail

**P0 · Lot B**<br>
Dépend de SD-05, SD-06.

Créer un répertoire distinct par mission, copier le média choisi et écrire les fichiers attendus par chaque robot. Conserver la source en lecture seule.

#### Critères de validation

- [ ] Un média modifié après planification bloque la préparation. Un lot existant ne peut être écrasé.
- [ ] Relire les sorties de chaque canal et comparer les cibles, le contenu et les pièces avec la sélection.

#### Référence

facebooksmodule/libs/scraper.py et instancesLab

Joindre la révision et la preuve de recette, sans données client.

### [SD-08] Planifier les préparations et reprendre hors ligne

**P0 · Lot B**<br>
Dépend de SD-07.

Enregistrer échéance, état et progression. Autoriser pause, reprise, annulation et traitement des échéances dépassées à la réouverture.

#### Critères de validation

- [ ] Une mission suspendue ou annulée ne démarre pas. Une échéance déclenche une seule préparation.
- [ ] Un arrêt en cours de revue laisse la mission à vérifier et ne provoque aucun renvoi.

#### Référence

statistique/activiteprogramme.py et campaign_scheduler_model.py

Joindre la révision et la preuve de recette, sans données client.

### [SD-09] Guider la publication dans le navigateur

**P0 · Lot B**<br>
Dépend de SD-07.

Afficher la destination et le texte préparé. Ouvrir le groupe ou le brouillon WhatsApp à la demande. Expliquer les données transmises.

#### Critères de validation

- [ ] L’ouverture du navigateur ne marque jamais la publication comme réussie.
- [ ] Une confirmation avance d’une seule destination. Une interruption exige une vérification manuelle.

#### Référence

facebooksmodule/libs/automate.py et envoie.py

Joindre la révision et la preuve de recette, sans données client.

## C · Robots, profils et planification Windows

### [SD-10] Cartographier les instances et profils réels

**P0 · Lot C**<br>
Dépend de SD-01, SD-04.

Découvrir robotN y compris les dossiers masqués. Relier chaque instance au lanceur, à ses fichiers et à son profil sans lire ses cookies.

#### Critères de validation

- [ ] Une installation absente donne un diagnostic précis. Deux installations ambiguës imposent un choix.
- [ ] Les chemins avec espaces, accents et indices non consécutifs sont testés sur copie de recette.

#### Référence

lesClesNova360/icons/batofexe/fb-multi.ps1

Joindre la révision et la preuve de recette, sans données client.

### [SD-11] Superviser les robots de la V1

**P0 · Lot C**<br>
Dépend de SD-10.

Démarrer uniquement un lanceur installé et choisi explicitement. Montrer son chemin et rappeler que sa configuration peut produire des envois réels.

#### Critères de validation

- [ ] Double clic sans second lancement. Afficher PID, heure et code de sortie, y compris code non nul.
- [ ] Un échec au démarrage libère le verrou. Un code zéro ne prouve aucune livraison sociale.

#### Référence

telecommande/telecommande.py, lignes 881 à 981 et 1441 à 1496

Joindre la révision et la preuve de recette, sans données client.

### [SD-12] Arrêter la bonne mission et reprendre après incident

**P0 · Lot C**<br>
Dépend de SD-11.

Suivre les processus enfants par mission et indépendamment des onglets. Conserver les sorties utiles expurgées.

#### Critères de validation

- [ ] Réordonner deux onglets puis arrêter le second sans effet sur le premier ni sur un navigateur personnel.
- [ ] Après arrêt anormal, détecter les processus encore actifs et proposer une reprise explicite sans doublon.

#### Référence

telecommande/telecommande.py et fb-multi.ps1

Joindre la révision et la preuve de recette, sans données client.

### [SD-13] Piloter un vrai parcours Facebook de bout en bout

**P0 · Lot C**<br>
Dépend de SD-08, SD-09, SD-12.

Brancher le lot sur une instance de recette dédiée. Ouvrir le bon profil, préparer le groupe, le texte et le média puis contrôler la cible.

#### Critères de validation

- [ ] Sur groupe de test autorisé, comparer à la V1 le compte, le groupe et le média avant validation.
- [ ] Après accord de publication, enregistrer la preuve obtenue ou l’état incertain. Ne pas répéter un résultat incertain.

#### Référence

facebooksmodule/libs/scraper.py

Joindre la révision et la preuve de recette, sans données client.

### [SD-14] Piloter un vrai parcours WhatsApp de bout en bout

**P0 · Lot C**<br>
Dépend de SD-08, SD-09, SD-12.

Relier la sélection à une instance et à un contact de recette consentant. Contrôler chaque étape texte, image, vidéo ou PDF.

#### Critères de validation

- [ ] Vérifier sur un compte de test le numéro, le prénom et les pièces avant confirmation.
- [ ] Simuler une interruption après le texte. Ne pas réexpédier le texte si seule la pièce reste à traiter.

#### Référence

instancesLab/wabon-main/wabon-main/envoie.py

Joindre la révision et la preuve de recette, sans données client.

### [SD-15] Exécuter plusieurs missions sans collision

**P1 · Lot C**<br>
Dépend de SD-13, SD-14.

Distribuer les tâches entre profils distincts. Verrouiller une même session et présenter les résultats individuels.

#### Critères de validation

- [ ] Deux missions du même profil passent en série. Deux profils distincts peuvent travailler simultanément.
- [ ] Un échec n’efface pas les succès et le bouton collectif reflète les tâches réellement en cours.

#### Référence

telecommande/telecommande.py, lignes 992 à 1037

Joindre la révision et la preuve de recette, sans données client.

### [SD-16] Restaurer la planification Windows native

**P1 · Lot C**<br>
Dépend de SD-02, SD-08, SD-12.

Retrouver déclenchements récurrents, jours, pause, modification et exécution à la demande. Séparer préparation et opérations interactives.

#### Critères de validation

- [ ] Tester logiciel fermé, veille et écran verrouillé. Une tâche interactive attend la session adéquate.
- [ ] Les tâches appartenant à Saadiya sont identifiées et restaurables. Les relances ne doublent pas les actions.

#### Référence

statistique/activiteprogramme.py

Joindre la révision et la preuve de recette, sans données client.

## D · Connexion, licences et usage quotidien

### [SD-17] Déléguer la connexion à Laravel par navigateur

**P1 · Lot D**<br>
Dépend de SD-04.

Valider le contrat d’application desktop avec la suite métier. Prévoir autorisation dans le navigateur système, retour lié à la demande et stockage protégé par Windows.

#### Critères de validation

- [ ] Aucun mot de passe Laravel ni cookie de navigateur stocké dans Saadiya. Tester annulation, retour expiré, rejeu et déconnexion.
- [ ] Une panne de Laravel laisse accessibles les fonctions locales prévues par la licence. Les sessions sociales restent indépendantes.

#### Référence

leopardo-hr, API Auth, contrat desktop à confirmer

Joindre la révision et la preuve de recette, sans données client.

### [SD-18] Conserver les droits des clients payants

**P1 · Lot D**<br>
Dépend de SD-01, SD-17.

Cartographier les droits actuels par produit et instance. Définir avec le propriétaire les règles hors connexion avant toute migration.

#### Critères de validation

- [ ] Tester les droits mensuels, annuels et permanents avec données fictives et changement de poste.
- [ ] Un retour à la V1 conserve licences et configuration, sans activation doublée.

#### Référence

checklicence.py et licenceYonetimi

Joindre la révision et la preuve de recette, sans données client.

### [SD-19] Retrouver la télécommande compacte

**P1 · Lot D**<br>
Dépend de SD-12, SD-15.

Ajouter une fenêtre épinglable, indicateurs de progression, journaux par robot et raccourcis vers les instances.

#### Critères de validation

- [ ] L’affichage compact permet de suivre, suspendre et demander l’arrêt sans ouvrir le panneau complet.
- [ ] Fermer ou masquer un onglet ne change pas l’identité du processus. Tester clavier et affichage 125 % et 150 %.

#### Référence

telecommande/telecommande.py

Joindre la révision et la preuve de recette, sans données client.

### [SD-20] Gérer bibliothèque de médias et stratégies

**P1 · Lot D**<br>
Dépend de SD-05, SD-06, SD-09.

Rendre réutilisables textes, listes et pièces. Conserver la rotation de contenus de la V1 avec prévisualisation du tirage.

#### Critères de validation

- [ ] Après reprise, le même groupe conserve la même variante et le même média.
- [ ] Prendre en charge les pièces multiples vérifiées ou empêcher explicitement leur perte. Un fichier absent reste visible.

#### Référence

ModulesUI, media_manager.py et scraper.py, lignes 182 à 196

Joindre la révision et la preuve de recette, sans données client.

## E · Autres réseaux et langues

### [SD-21] Qualifier les autres robots réseau par réseau

**P2 · Lot E**<br>
Dépend de SD-01, SD-12.

Ouvrir une fiche de recette distincte pour Instagram, LinkedIn, YouTube, X, TikTok, Pinterest, Reddit, Telegram et Snapchat. Distinguer candidature LinkedIn et publication.

#### Critères de validation

- [ ] Pour chaque canal, identifier l’action métier exacte, le lanceur, les formats, le profil et le résultat observable.
- [ ] Classer chaque intégration comme vérifiée, assistée, indisponible ou à développer. Aucune certification par simple présence d’un EXE.

#### Référence

ModulesUI et lesClesNova360/icons/exeCle

Joindre la révision et la preuve de recette, sans données client.

### [SD-22] Valider les langues de la V1

**P1 · Lot E**<br>
Dépend de SD-04, SD-09.

Externaliser les textes de l’atelier et reprendre les langues clients après vérification. Tester le sens de lecture arabe.

#### Critères de validation

- [ ] Les parcours clés en français, anglais, turc, arabe et portugais ne tronquent aucun bouton.
- [ ] Les variables, accents et numéros restent corrects dans les fichiers et les aperçus.

#### Référence

resources/lang et fichiers de traduction Qt

Joindre la révision et la preuve de recette, sans données client.

## F · Recette et distribution

### [SD-23] Automatiser la recette de non-régression

**P0 · Lot F**<br>
Dépend de SD-03, SD-13, SD-14.

Séparer tests locaux sans réseau, tests de processus témoins et tests autorisés sur comptes de recette.

#### Critères de validation

- [ ] Chaque livraison fournit les résultats par canal, version Windows, révision et scénario. Les essais simulés sont identifiés.
- [ ] Les tests ne modifient ni données client ni tâches Windows réelles. Une absence de preuve bloque le statut validé.

#### Référence

leopardo_v2/tests et .github/workflows

Joindre la révision et la preuve de recette, sans données client.

### [SD-24] Livrer la V2 pilote à côté de la V1

**P0 · Lot F**<br>
Dépend de SD-16, SD-18, SD-19, SD-22, SD-23.

Construire et signer un installateur séparé, vérifier les mises à jour et permettre un retour arrière. Commencer par des clients volontaires.

#### Critères de validation

- [ ] Essai sur machine vierge puis sur machine V1. Installation, mise à jour, désinstallation et restauration documentées.
- [ ] Feu vert du propriétaire sur les parcours vendus et zéro perte de données ou d’accès. Les canaux non validés sont explicitement exclus.

#### Référence

main.spec, Updater et chaîne Windows

Joindre la révision et la preuve de recette, sans données client.
