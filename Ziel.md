---
tags: [ziel, core]
status: aktiv
---
# Ziel: Survivor-like mit Element-Kombination

> [!info] Legende
> ✅ = entschieden · ❓ = offen · Stand: 2026-12-16

**Ein Satz:** Ein 2D-Pixelart-Survivor-like (5–10 Min. pro Run), in dem jeder Level-Up Elemente in Zauberslots verschmilzt. Die Mischung aus Element A und B bestimmt, welcher Spell entsteht und wie stark welcher Aspekt davon ist.

**Rahmen ✅:** Godot 4 · 2D · Pixel Art · Solo · PC · Spells feuern automatisch. (Ein älteres Unity-Projekt liegt als Referenz, siehe [[Fortschritt]].)
**Nicht Ziel:** Story, Coop, Charakter-Editor, mehr als 4 Elemente (vor Release 1.0).

---

## Der Kern-Loop ✅
1. Run startet mit **einem Startelement** (Level 1) in Slot 1.
2. Gegner kommen in Wellen, droppen **XP**.
3. XP aufsammeln → **Level-Up** → **3 zufällige Optionen** (je ein Element, aus Feuer / Wasser / Luft / Blitz).
4. Gewähltes Element in einen Slot legen:
   - in einen **leeren Slot** → neuer Spell dieses Elements (Level 1)
   - in einen Slot mit **gleichem Element** → dieses Element steigt auf (max. Level 4)
   - in einen Slot mit **anderem Element** → **Mischung** (z. B. Feuer + Wasser = Dampf)
5. Bei ~5:00 Mini-Boss, bei ~10:00 Boss. Zwischendurch immer wieder Schritt 2–4.
6. Tod oder Sieg → Meta-Belohnung → neuer Run.

## Die Kombi-Regeln
- Ein Slot enthält **ein oder zwei Elemente**, jedes Level 1–4 ✅.
- **Pro Slot ist jedes Element nur einmal** möglich ✅. Ein Slot mit nur einem Element wird allein gelevelt (Feuer 1 → 4).
- **Dasselbe Element darf in mehreren Slots liegen** ✅ (z. B. Feuer + Wasser in Slot 1, Feuer + Luft in Slot 2). Das sorgt für Build-Vielfalt, siehe Risiko 7.
- **Reine Elemente:** 4 Elemente × Level 1–4 = derselbe Spell, der mit dem Level skaliert (Schaden, Größe, Projektile …).
- **Mischungen:** 6 Paare → 6 eigene Spells:

| | Wasser | Luft | Blitz |
|---|---|---|---|
| **Feuer** | Dampf | Firecane | Kugelblitz |
| **Wasser** | | Tornado in Blase | Zapnami |
| **Luft** | | | Stormwinds |

  (Skizzen zu allen 6 Mischungen liegen im Design-Board.)
- **Gewichtung ✅:** Das höhere Level dominiert. Feuer 4 + Wasser 1 ist *fast ein Feuerball mit etwas Dampf*, Feuer 4 + Wasser 4 zeigt beide Aspekte voll. Der schwächere Aspekt (z. B. Blitz 1 bei Feuer 4) ist **visuell kaum zu sehen** und im Gameplay nur schwach ausgeprägt ✅. Beispiel: Die Chain ist da, springt aber selten oder kurz. ❓ Genaue Schwelle (z. B. ab Level 2) legst du beim Ausprobieren fest.
- **Anzahl Slots ✅:** Start mit 2, Maximum 4, später ausprobieren, ob 6 besser ist.

## Wie die Daten gedacht sind (der Teil, an dem es bisher gescheitert ist)
Nicht jede Kombination von Hand bauen. Es sind sonst 6 Paare × 16 Level-Kombinationen = 96 Zustände. Gebraucht werden nur:

| Daten | Anzahl | Godot-Typ |
|---|---|---|
| `ElementData`: Farbe, Name, Werte pro Level 1–4, Aspekt-Beschreibung pro Level | 4 | custom **Resource** (= ScriptableObject) |
| `PairRecipe`: Element A, Element B, Name, Spell-Scene, Aspekt-Effekt A, Aspekt-Effekt B | 6 | custom **Resource** |
| `SpellSlot`: Element A + Level, Element B + Level | zur Laufzeit | normale Klasse (`RefCounted`) |
| `resolve(slot) → SpellParams` | 1 Funktion | reiner Code, ohne Szenen, testbar |

Die Funktion `resolve` rechnet aus Slot-Inhalt + Rezept die Zahlen aus (Gewicht A = Level A / (Level A + Level B)). Das Ergebnis geht an **eine** generische Projektil-/Effekt-Szene, die nur Parameter bekommt. So bleiben es 4 + 6 Datensätze statt 96 Spells.

## Gegner ✅ (erstmal nur 4)
Basic · Schneller · Tank · Fernkämpfer. Plus Mini-Boss und Boss.
❓ Resistenzen/Schwächen pro Element? Erst nach M6 entscheiden.

## Meta-Progression ✅ (spät, ab M7)
Items (Stäbe, Rüstungen) ändern das **Startelement** oder buffen Elemente / helfen gegen Gegnertypen.

## Stil ✅
2D Pixel Art, aus der täglichen Pixel-Art-Challenge. Erst Platzhalter (Kreise, Quadrate), echte Sprites erst ab M8. **Endziel ✅:** eigene Sprites pro Spell (nicht nur eingefärbt), aber nicht vor dem Fun-Gate wichtig.

---

## Bewertung & Schwächen (Stand heute)
**Stark:** Die Idee hat einen klaren Haken (Mischen statt nur Stapeln), der Run ist kurz, und 4 Elemente sind überschaubar. 2D-Survivor ist das beste Genre, um klein anzufangen.

**Schwächen / Risiken:**
1. **Der Scope hängt nicht an den 20 Spells, sondern an der Optik.** Pro Mischung gibt es Level 1–4 und ein Gewichtungs-Spektrum. Lösung: Level ändert Zahlen und Partikel-Parameter (Größe, Anzahl, Farbe), nicht komplett neue Sprites.
2. **Fehlende Interaktion zwischen Slots.** Wenn jeder Slot alleine feuert, bauen Spieler 4 unabhängige Spells. Mögliche Antwort später: Status (Nass + Blitz). Erst entscheiden, wenn M4 spielbar ist.
3. **Zufall kann den Build killen.** 3 aus 4 Elementen: Man sieht oft dasselbe. ✅ Reroll gern, aber teuer: z. B. **1× pro Run** oder gegen Meta-Währung (bei Handy-Version evtl. Werbung).
4. **Ausprobieren statt Vorschau ✅.** Der Spieler muss raten und testen, ein Vorschaubild gibt es höchstens *nach* dem Kombinieren. Das Risiko: Ohne Gedächtnis fühlt sich das beim zweiten Run wie Zufall an. Mittel: ein **Entdeckungsbuch** (Meta), das gefundene Mischungen dauerhaft einträgt. Das passt zur Meta-Progression.
5. **Die Zahl der Level-Ups.** Bei 5–10 Min. gibt es vielleicht 15–25 Level-Ups. 4 Slots × 7 mögliche Upgrades = 28. Wenn alles in Minute 6 maxed ist, fehlen Entscheidungen. Die XP-Kurve gehört in die ersten Playtests.
7. **Wenige Slots = wenig Build-Vielfalt.** Würde jedes Element nur einmal vorkommen dürfen, landeten bei 2 Slots à 2 Elementen alle am Ende bei allen 4 Elementen (nur 3 mögliche Paarungen). Deshalb darf ein Element in mehreren Slots liegen. Mehr Vielfalt entsteht durch mehr Slots **und** dadurch, dass dasselbe Element in mehreren Slots liegen darf ✅ (so entschieden).
6. **Die größte Gefahr bist du, nicht das Design:** 5 Anläufe in 6 Jahren. Deshalb gibt es die Regeln in [[CLAUDE]] (kein Engine-Wechsel, kein neues Element, Parkplatz für Ideen).

## Release 1.0 ist fertig, wenn
- 4 Elemente, 6 Mischungen, 4 Gegnertypen, Mini-Boss, Boss
- Ein Run von Start bis Boss ist spielbar und endet in Sieg/Tod-Screen
- Startelement wählbar durch mindestens 2–3 Items
- Eine fremde Person spielt 15 Minuten ohne Erklärung

## Neuanfang
Die Notizen des früheren Magicka-artigen Konzepts wurden gelöscht. Dieses Dokument und das Design-Board sind die einzige Quelle.
