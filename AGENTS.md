# Weißenhorn 1796, Playtest-Kopie | Regeln für KI-Werkzeuge

Dieses Repository ist Michaels Kopie von `Nirco420/SeriousGame` für Playtests im Browser. Das Spiel baut das Team BM2N im Team-Repo. Diese Datei gehört nur in die Kopie.

## Git

- Schreibe auf Deutsch und verzichte auf Gedankenstriche.
- Nie in `Nirco420/SeriousGame` pushen und dort keine PRs, Issues oder Kommentare anlegen, außer Michael beauftragt genau das. PRs aus dieser Kopie zielen auf `develop` in `mRetsu/SeriousGame`. GitHub schlägt sonst das Team-Repo als Ziel vor.
- Soll etwas ins Team-Repo, bleiben `AGENTS.md`, `CLAUDE.md` und die Playtest-Dateien außen vor.
- `web-build` ist erzeugt und wird beim Veröffentlichen überschrieben. Nie von Hand ändern.
- Veröffentliche einen neuen Playtest nur auf ausdrücklichen Auftrag.

## Projekt

- Unity-Version steht in `ProjectSettings/ProjectVersion.txt`. Eigener Code liegt unter `Assets/_Project/Scripts`, Spielszenen unter `Assets/_Project/Scenes/Gameplay`.
- Halte Änderungen klein, damit sich der Stand des Teams weiter einspielen lässt. Bestehende Dateinamen und Klassen behalten, auch mit Tippfehlern wie `DemendManger`.
- Web-Anpassungen liegen in `Tools/web`, `Assets/_Project/Editor/WebPlaytestBuild.cs` und `Assets/_Project/Scripts/Core/Web`.
- `Documentation/UML` zeigt den Stand vom 16.11.2026. Im Zweifel gilt der Code.
- Offene Designfragen entscheidet Michael. Werte und Regeln nicht nebenbei ändern.

## Prüfung und Übergabe

- Lokal bauen ohne Veröffentlichen: `powershell -ExecutionPolicy Bypass -File Tools\web\build_local.ps1 -NoPublish`. Das Skript zieht vorher `develop`, `-NoPull` schaltet das ab.
- Ohne Unity lässt sich der Code hier nicht kompilieren. Sage dann klar, was ungeprüft ist.
- Nenne in der Übergabe, was auf Handy und PC im Browser zu testen ist.
