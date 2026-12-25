# Anleitung für dich

## Weg 1: GitHub baut die App (nichts installieren)
1. ZIP entpacken.
2. Auf github.com: **New repository**, Name `ModShelf`, **Public**, erstellen.
3. Am einfachsten mit **GitHub Desktop**: *File → Add local repository* → Ordner `ModShelf` wählen → *create a repository* → *Commit* → *Publish repository* (Häkchen „private“ entfernen).
   Dann das leere Repository aus Schritt 2 weglassen, GitHub Desktop legt es selbst an.
4. Auf der GitHub-Seite den Tab **Actions** öffnen und warten.
5. Grüner Haken: Lauf anklicken, unten **ModShelf-win-x64** herunterladen, entpacken, `ModShelf.exe` starten.
   Fragt Windows nach der „.NET Desktop Runtime“, installiere Version 10 über den angezeigten Microsoft-Link.
6. Roter Haken: den Schritt mit dem Fehler öffnen, Text kopieren und deiner KI geben.

## Weg 2: auf deinem PC bauen
PowerShell öffnen (Startmenü → „PowerShell“):

    winget install Microsoft.DotNet.SDK.10

Installiert das Entwicklerwerkzeug. Danach PowerShell neu öffnen und in den Projektordner wechseln (Pfad anpassen):

    cd "$HOME\Downloads\ModShelf"
    dotnet run --project src/ModShelf.App

Erfolg: Das ModShelf-Fenster öffnet sich. Bei Fehlern erscheinen Zeilen mit `error`; kopiere sie vollständig.

## Mit KI weiterentwickeln
Gib der KI das ganze Projekt und sage: „Lies zuerst AGENTS.md.“ Immer nur eine Funktion auf einmal.
