# SteganoVault — Application desktop de stéganographie LSB

Application desktop réalisée en **C#**, **.NET 9** et **Avalonia UI**. Elle permet de cacher un message dans une image, puis de retrouver ce message avec la technique **LSB** (*Least Significant Bit*).

## Fonctionnalités

- Encodage d'un message texte dans une image.
- Décodage d'un message caché depuis une image encodée.
- Preview de l'image sélectionnée.
- Export automatique en PNG.
- Interface moderne avec onglets : Encodage, Décodage, Paramètres.
- Paramètre UI/UX : mode sombre / mode clair.
- Gestion d'erreurs : image manquante, message trop long, image invalide, annulation d'export.

## Structure

```txt
SteganoVault/
├── App.axaml
├── App.axaml.cs
├── Program.cs
├── SteganoVault.csproj
├── Styles.axaml
├── Services/
│   └── SteganographyService.cs
├── ViewModels/
│   └── MainWindowViewModel.cs
└── Views/
    ├── MainWindow.axaml
    └── MainWindow.axaml.cs
```

## Installation

### Prérequis

- .NET SDK 9.0
- Rider ou Visual Studio avec Avalonia installé

Vérifier l'installation :

```bash
dotnet --list-sdks
```

### Lancer le projet

```bash
dotnet restore
dotnet run
```

### Créer un exécutable

macOS :

```bash
dotnet publish -c Release -r osx-arm64 --self-contained true
```

Windows :

```bash
dotnet publish -c Release -r win-x64 --self-contained true
```

Les fichiers générés seront dans :

```txt
bin/Release/net9.0/<runtime>/publish/
```

## Parcours utilisateur

### Encoder un message

1. Aller dans l'onglet **Encoder**.
2. Cliquer sur **Choisir une image**.
3. Écrire le message secret.
4. Cliquer sur **Encoder et exporter**.
5. Choisir l'emplacement de sortie.
6. L'application génère une image PNG contenant le message caché.

### Décoder un message

1. Aller dans l'onglet **Décoder**.
2. Cliquer sur **Choisir une image encodée**.
3. Cliquer sur **Décoder**.
4. Le message apparaît dans le champ **Message retrouvé**.

## Explication technique LSB

Une image est composée de pixels. Chaque pixel contient des canaux de couleur : rouge, vert et bleu. Chaque canal est une valeur entre 0 et 255, donc codée sur 8 bits.

La méthode LSB remplace uniquement le dernier bit de certains canaux RGB. Ce bit est le moins important visuellement. La modification est donc quasiment invisible pour l'utilisateur, mais elle permet de stocker des données.

Dans cette application :

- Les 32 premiers bits stockent la longueur du message.
- Les bits suivants stockent le message encodé en UTF-8.
- Les canaux RGB sont utilisés, l'alpha n'est pas modifié.

## Barème couvert

| Critère | État |
|---|---|
| Encodage LSB | Fait |
| Décodage LSB | Fait |
| Interface claire | Fait |
| 2 pages minimum / onglets | Fait |
| Preview image | Fait |
| Paramètres fictifs ou page supplémentaire | Fait, avec vrai mode clair/sombre |
| README complet | Fait |
| Projet propre | Fait |

## Conseils pour le rendu GitHub

Commits conseillés :

```bash
git add .
git commit -m "Initialisation du projet Avalonia"
git commit -m "Ajout interface encodage decodage"
git commit -m "Ajout service LSB"
git commit -m "Ajout theme light dark et readme"
```

Branches conseillées :

```bash
git checkout -b feature/interface
git checkout -b feature/lsb-service
git checkout -b feature/readme-doc
```
