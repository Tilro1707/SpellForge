---
tags: [roadmap]
status: aktiv
---
# Roadmap

Ziel: [[Ziel]] · Stand: [[Fortschritt]] · Regeln: [[CLAUDE]]

> [!warning] Spielregeln
> - Jeder Meilenstein beantwortet **eine Frage**, darf hässlich sein (Kreise reichen) und hat ein **Zeitlimit**.
> - Nächster Meilenstein erst, wenn der aktuelle **committet** ist.
> - **Kein** neues Element, **kein** Engine-Wechsel, **keine** Story vor M6.
> - Zeitlimit überschritten? Nicht weiterbauen, sondern Scope kleiner machen.

| # | Meilenstein | Frage | Zeit |
|---|---|---|---|
| M0 | Godot kennenlernen | Komme ich in Godot zurecht? | 3–5 Tage |
| M1 | Spieler + Gegner | Läuft der Grundstein (Bewegung, Kamera, Pixel-Look)? | 3–5 Tage |
| M2 | Ein Spell + XP | Macht Auto-Schießen und Einsammeln schon Spaß? | 1 Woche |
| M3 | Level-Up-Screen | Funktionieren 3 zufällige Optionen? | 1 Woche |
| M4 | **Kombi-Kern** (Feuer + Wasser) | **Ist Mischen interessanter als Stapeln?** | 2 Wochen |
| M5 | Alle 4 Elemente, 6 Mischungen | Trägt das System mehr als ein Paar? | 2 Wochen |
| M6 | Run-Struktur + 4 Gegner + Bosse | Ist ein ganzer Run spielbar? | 2–3 Wochen |
| M7 | Meta (Startelement, Items) | Gibt es einen Grund für den nächsten Run? | 2 Wochen |
| M8 | Art, Sound, Juice, Playtest | Spielt ein Fremder 15 Min. ohne Erklärung? | offen |

> [!tip] Fun-Gate nach M4
> Spiel 3 Runs. Wenn Mischen nicht besser ist als „einfach alles Feuer“, ändere die **Regeln** (Gewichtung, Vorschau, Anzahl Slots). Nicht die Engine, nicht das Thema.

---

## M0 – Godot kennenlernen (3–5 Tage)
- [x] Godot .NET installiert; Stufe 0–2 des Lernpfads aus dem November erledigt (`D:\GameDev\Godot\FORTSCHRITT.md`)
- [x] Projekt `SpellForge` in diesem Ordner anlegen
- [x] Offizielles Tutorial **„Your first 2D game“** (Dodge the Creeps) komplett durcharbeiten (2026-12-21)
- [x] Begriffe aus [[CLAUDE]] (Unity ↔ Godot) einmal selbst nachschlagen und 5 Stück abhaken (2026-12-21)
- [x] Git-Repo + Godot-.gitignore, erster Commit
**Fertig wenn:** Dodge the Creeps läuft, und du kannst erklären, was eine Scene, ein Node und ein Signal ist.

## M1 – Spieler + Gegner (3–5 Tage)
- [x] Pixel-Einstellungen: Texture Filter = Nearest, Stretch Mode passend zu Pixel Art
- [x] `Player` (CharacterBody2D), Bewegung mit WASD, `Camera2D` folgt
- [ ] `Enemy` (Basic) läuft auf den Spieler zu, Spieler verliert Leben bei Kontakt
- [ ] Gegner spawnen am Bildschirmrand
**Fertig wenn:** Du läufst vor 30 Gegnern weg und stirbst.

## M2 – Ein Spell + XP (1 Woche)
- [ ] Feuerball feuert automatisch auf den nächsten Gegner
- [ ] Gegner hat Leben, stirbt, droppt XP-Gem
- [ ] Gem aufsammeln (Magnet-Radius), XP-Balken
**Fertig wenn:** Du spielst 2 Minuten und es macht ein bisschen Spaß.

## M3 – Level-Up-Screen (1 Woche)
- [ ] `ElementData` als **Resource** (Feuer, Wasser, Luft, Blitz mit Platzhalterwerten)
- [ ] Bei Level-Up Spiel pausieren, 3 zufällige Elemente anzeigen
- [ ] Auswahl in einen Slot legen (nur Leere und gleiches Element, noch ohne Mischung)
**Fertig wenn:** Level-Up → wählen → Spell wird stärker oder neu.

## M4 – Kombi-Kern (2 Wochen) ← das Herz
- [ ] `SpellSlot` mit zwei Elementen + Leveln
- [ ] `PairRecipe` als Resource (nur Feuer + Wasser = Dampf)
- [ ] `resolve(slot)` als reine Funktion, Ausgabe zuerst nur als Text
- [ ] Spell-Szene bekommt Parameter (Schaden, Größe, Anzahl, Aspekt-Stärken)
- [ ] **Keine** Vorschau vor der Wahl (Spieler probiert aus). Optional: nach dem Kombinieren Name/Bild des neuen Spells einblenden.
**Fertig wenn:** Feuer 4 + Wasser 1 fühlt sich anders an als Feuer 1 + Wasser 4, und du siehst es im Spiel. → **Fun-Gate**

## M5 – Alle Elemente (2 Wochen)
- [ ] Luft und Blitz als `ElementData`
- [ ] 5 weitere `PairRecipe`-Resources (je eine Datei, kein neuer Systemcode)
**Fertig wenn:** Ein neues Paar hinzuzufügen heißt: Resource anlegen + Szene bauen.

## M6 – Run-Struktur (2–3 Wochen)
- [ ] 4 Gegnertypen (Basic, Schnell, Tank, Fernkampf), Wellen nach Zeit
- [ ] Timer, Mini-Boss ~5:00, Boss ~10:00 (erst nur ein Boss reicht)
- [ ] Sieg-/Tod-Screen, Neustart
**Fertig wenn:** Ein ganzer Run von Anfang bis Ende ist spielbar.

## M7 – Meta (2 Wochen)
- [ ] Startelement wählbar
- [ ] 2–3 Items (Stab, Rüstung), Speicherstand
**Fertig wenn:** Du willst einen zweiten Run mit anderem Startelement starten.

## M8 – Look & Playtest (offen)
- [ ] Pixel-Art-Sprites aus der Challenge einbauen, Treffer-Feedback, Sound
- [ ] 3–5 Fremde, 15 Min., keine Erklärung. Notieren, wo sie zögern.
