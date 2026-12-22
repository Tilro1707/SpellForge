---
tags: [fortschritt]
status: aktiv
---
# Fortschritt

Ziel: [[Ziel]] · Plan: [[Roadmap]] · Regeln: [[CLAUDE]]

## Engine: Godot 4 ✅ (2026-12-16)
Entschieden: **Neustart in Godot.** Das Unity-Projekt `D:\GameDev\TheLastPixel` (Stand 10.12.: Bewegung, Spawner, XP-Drops, Auto-Shooter, Pierce/Chain, halbes Level-Up-Panel) bleibt **unangetastet als Referenz**. Nichts daraus wird portiert, bevor M4 steht. Ideen daraus dürfen nachgeschlagen werden, der Code wird in Godot neu getippt (so lernst du die Begriffe).
Das Spiel heißt vorerst **SpellForge**.

## Jetzt
**Aktueller Meilenstein:** M1 – Spieler + Gegner
**Nächster kleiner Schritt:** Mob-Bewegung nach `_PhysicsProcess`, committen. Danach: Player verliert Leben bei Kontakt mit dem Gegner.
**Letzte Aktivität:** 2026-12-22 (Player und Mob mit MoveAndSlide, Mob findet Player über Group)
**Repo:** https://github.com/Tilro1707/SpellForge (Wurzel `D:\GameDev\Godot\SpellForge`, Godot-Projekt im Unterordner `spell-forge`; Tutorial liegt in `D:\GameDev\Godot\DodgeTheCreeps`)

## Erledigt
- [x] Godot-Projekt `spellforge` angelegt, Git-Repo, erster Commit, Merge mit Initial commit, Push (2026-12-19)
- [x] Tutorial „Dodge the Creeps“: Player-Szene und Player-Code (Signals, Animation, InputMap) (2026-12-19)
- [x] Konzept Survivor-like + Element-Kombi festgehalten ([[Ziel]])
- [x] Roadmap M0–M8 angelegt ([[Roadmap]])

## Ideen-Parkplatz
Neue Ideen landen **hier**, nicht im Code. Einmal pro Meilenstein ansehen.
- 5. Element (erst nach Release 1.0)
- Brotato-Struktur: Runden à 30–60 s, Shop dazwischen (Upgrades, Elemente als „Waffen“ für Slots). Entscheiden vor M3 (2026-12-22)
- Status-Interaktion Nass + Blitz (nach M4 prüfen)
- Resistenzen pro Gegnertyp (nach M6 prüfen)
- Umbenennen des Projekts („The Last Pixel“ o. ä.)

## Logbuch
Pro Session 2–3 Zeilen: Was gemacht? Was hängt? Was ist der nächste Schritt?

### 2026-12-16
- Neuausrichtung auf Godot 4, 2D-Pixelart-Survivor mit 4 Elementen.
- Alte Vault-Notizen (Magicka-artiges Konzept, Unity) wurden gelöscht, Neuanfang.
- Offene Fragen: siehe [[Ziel]] (❓).

### 2026-12-19
- Godot-Projekt angelegt, `git init`, erster Commit. Push wurde abgelehnt (Remote hatte „Initial commit“), gelöst mit `git pull --allow-unrelated-histories`, danach Push.
- Gelernt: lokaler und entfernter Verlauf müssen zusammenpassen, `fetch` vs. `pull`.
- Offen: `bin/`, `obj/`, `.vs/` später in `.gitignore`, sobald das erste C#-Script gebaut wird.
- Tutorial „Your first 2D game“ bis einschließlich „Coding the player“ durch. Erstmals Signals benutzt, dazu Animation (AnimatedSprite2D) und InputMap.
- Nächster Schritt: „Creating the enemy“, dann „The main game scene“.

### 2026-12-20
- Enemy und Main-Szene fertig, Mobs spawnen, Player verschwindet bei Treffer. Debugging selbst gelöst.
- Gelernt: Signale werden über den **Namen** aufgelöst, in C# PascalCase (`OnStartTimerTimeout`), der Editor schlägt snake_case vor. `GetNode` sucht per Name, Tippfehler zeigen sich erst zur Laufzeit (Errors-Tab lesen!).
- Nächster Schritt: Tutorial weiter (HUD, GameOver, Neustart), dann Roadmap-Haken für M0.

### 2026-12-21
- „Dodge the Creeps“ komplett durch, läuft. Tutorial in der Roadmap abgehakt.
- Offen für M0: Begriffsliste (5 Unity↔Godot-Begriffe) und Scene/Node/Signal in eigenen Worten.
- M0-Abschlussfragen beantwortet (Node ≈ GameObject, Scene ≈ Prefab, Signal Hit, `Instantiate<Mob>()` + `AddChild`, `[Export]`, `_Process`, Groups, Canvas/Control). Schwach: der Typ in `Instantiate<Mob>()` ist ein Typ-Parameter, kein Name.
- M0 abgeschlossen. Nächster Schritt: M1, Pixel-Einstellungen und Player in `spellforge`.

### 2026-12-22
- Tutorial nach `DodgeTheCreeps` verschoben, leeres Projekt `spell-forge` angelegt. Merge-Konflikte in den Doku-Dateien mit `git checkout --ours` gelöst, gepusht.
- Nächster Schritt: Pixel-Look, dann Player.
- Pixel-Look (320×180) und Aseprite Wizard laufen, Player bewegt sich. Mob-Script angefangen, findet den Player noch nicht (`GetNode` sucht unter dem Mob).
- Hängt: Unsicherheit, welcher Node-Typ wofür passt. Morgen als Erstes mit mehr Hilfe durchgehen.

### 2026-12-22 (Abend)
- Player und Mob sind `CharacterBody2D` mit `MoveAndSlide()`, Mob findet den Player über eine Group (Cast).
- Nächster Schritt: Kontaktschaden.
