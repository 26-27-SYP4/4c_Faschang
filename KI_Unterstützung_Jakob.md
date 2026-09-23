# KI-Unterstützung im Softwareprojekt

## 1. Ziel der KI-Unterstützung

Künstliche Intelligenz wird in unserem Softwareprojekt als Unterstützung bei **Planung, Entwicklung, Fehlersuche, Tests, Code Reviews und Dokumentation** eingesetzt.

Das Ziel ist, Entwicklungszeit zu sparen und gleichzeitig sauberen und verständlichen Code zu erstellen. KI-generierte Änderungen werden überprüft und müssen vom Team nachvollzogen werden können.

---

## 2. Verwendete KI-Tools

### ChatGPT

ChatGPT verwenden wir hauptsächlich für:

* Planung neuer Features
* Aufteilung großer Aufgaben
* Erklärung von Code
* Architektur- und Datenbankfragen
* Problemanalyse
* Dokumentation
* Vorbereitung auf Präsentationen

### Coding Agents

Coding Agents wie **Codex** werden verwendet, wenn direkt am Repository gearbeitet werden soll.

Sie eignen sich besonders für:

* Implementierung von Features
* Bearbeitung mehrerer zusammenhängender Dateien
* Fehlersuche
* Refactoring
* Tests
* Code Reviews

Dadurch muss Code nicht ständig manuell zwischen Entwicklungsumgebung und KI kopiert werden.

---

## 3. Effizienter KI-Workflow

Unser grundlegender Workflow:

```text
Aufgabe
   ↓
Planung mit ChatGPT
   ↓
Aufteilung in kleine Tasks
   ↓
Coding Agent
   ↓
Implementierung
   ↓
Build & Tests
   ↓
Code Review
   ↓
Manuelle Kontrolle
   ↓
Git Commit
```

ChatGPT wird damit hauptsächlich zum **Denken, Planen und Erklären** verwendet, während Coding Agents konkrete Änderungen am Projekt durchführen.

---

## 4. Große Aufgaben in kleine Tasks zerlegen

Große Features werden nicht als eine einzige Aufgabe an die KI übergeben.

Stattdessen werden sie in kleinere, klar definierte Tasks aufgeteilt.

Beispiel:

```text
Benutzerverwaltung
│
├── Datenmodell
├── Registrierung
├── Login
├── Berechtigungen
├── Benutzeroberfläche
└── Tests
```

Dadurch können Änderungen einfacher getestet, kontrolliert und bei Problemen rückgängig gemacht werden.

---

## 5. Bestehenden Code zuerst analysieren

Bevor ein Coding Agent Änderungen durchführt, soll er zuerst:

1. relevante Dateien untersuchen
2. die bestehende Architektur verstehen
3. ähnliche Implementierungen suchen
4. vorhandene Komponenten wiederverwenden
5. erst danach Änderungen durchführen

Dadurch bleibt der Code konsistent und die KI erstellt keine unnötig neuen Strukturen.

---

## 6. Klare Aufgaben definieren

Coding Agents erhalten möglichst kleine und eindeutige Aufgaben.

Eine Aufgabe sollte enthalten:

* **Ziel:** Was soll funktionieren?
* **Anforderungen:** Was muss umgesetzt werden?
* **Kontext:** Welche bestehenden Komponenten sind relevant?
* **Grenzen:** Was soll nicht verändert werden?
* **Fertig wenn:** Wann gilt die Aufgabe als abgeschlossen?

Je genauer die Aufgabe definiert ist, desto zuverlässiger kann ein Agent arbeiten.

---

## 7. Möglichst kleine Änderungen

Die KI soll nur Dateien und Code verändern, die für die aktuelle Aufgabe notwendig sind.

Nicht gleichzeitig:

```text
Feature + Refactoring + neue Architektur + neue Libraries
```

Sondern:

```text
Feature
   ↓
Testen
   ↓
Commit
   ↓
nächste Aufgabe
```

Größere Refactorings werden als eigene Tasks behandelt.

---

## 8. KI für Fehlersuche

Bei Fehlern soll nicht sofort Code verändert werden.

Der Ablauf ist:

```text
Fehler analysieren
      ↓
Ursache finden
      ↓
betroffenen Code bestimmen
      ↓
kleinsten sinnvollen Fix durchführen
      ↓
Build & Tests
```

Dadurch wird verhindert, dass die KI nur Symptome behebt oder unnötig große Änderungen durchführt.

---

## 9. KI für Code Reviews

Nach wichtigen Änderungen kann ein **zweiter Agent** für einen unabhängigen Code Review verwendet werden.

Dieser überprüft unter anderem:

* Bugs und Edge Cases
* unnötige Komplexität
* duplizierten Code
* Sicherheitsprobleme
* schlechte Fehlerbehandlung
* Verletzungen der Architektur
* unnötig veränderte Dateien

Optimal ist:

```text
Agent 1 → implementiert
             ↓
Agent 2 → kontrolliert
             ↓
Wir → überprüfen
```

Dadurch bewertet nicht derselbe KI-Kontext seine eigene Lösung.

---

## 10. Verschiedene KI-Agenten verwenden

Für größere Aufgaben können mehrere spezialisierte Agenten eingesetzt werden.

Zum Beispiel:

```text
                 Projekt
                    │
       ┌────────────┼────────────┐
       ↓            ↓            ↓
 Coding Agent   Test Agent   Review Agent
       │            │            │
   Feature        Tests       Kontrolle
       └────────────┼────────────┘
                    ↓
               Integration
```

Je nach Aufgabe können unterschiedliche Agenten verwendet werden:

* **Coding Agent:** implementiert Features
* **Debugging Agent:** sucht gezielt nach Fehlerursachen
* **Test Agent:** erstellt und verbessert Tests
* **Review Agent:** kontrolliert Änderungen
* **Dokumentations-Agent:** erstellt technische Dokumentation

Agenten sollten jedoch **nicht gleichzeitig dieselben Dateien verändern**, da dadurch Konflikte entstehen können.

---

## 11. Projektregeln für KI

Zentrale Regeln können in einer Datei wie `AGENTS.md` festgelegt werden.

Wichtige Regeln:

* bestehende Architektur beibehalten
* bestehende Namenskonventionen verwenden
* vorhandene Komponenten wiederverwenden
* keine unnötigen Libraries installieren
* keine unabhängigen Dateien verändern
* einfache Lösungen bevorzugen
* vor Änderungen bestehenden Code analysieren
* nach Änderungen Build und Tests durchführen

Dadurch arbeiten verschiedene Agenten nach denselben Regeln.

---

## 12. KI zum Lernen verwenden

KI wird nicht nur zur Codegenerierung verwendet.

Nach größeren Änderungen kann ChatGPT erklären:

* wie die Implementierung funktioniert
* wie Klassen miteinander kommunizieren
* wie der Datenfluss aussieht
* warum bestimmte Architekturentscheidungen getroffen wurden
* welche Aufgaben einzelne Komponenten besitzen

Dadurch können wir den entwickelten Code auch bei einer Projektpräsentation selbst erklären.

---

## 13. Was wir vermeiden

Wir vermeiden:

* ungeprüfte Übernahme von KI-Code
* komplette Features ohne vorherige Planung
* unnötig komplizierte Lösungen
* große Änderungen in einem einzigen Schritt
* Änderungen an funktionierendem Code ohne Grund
* mehrere Agenten gleichzeitig an denselben Dateien
* Code, den niemand im Team versteht

---

### Grundprinzip

**ChatGPT unterstützt bei Planung, Analyse und Verständnis.**

**Coding Agents übernehmen klar definierte Aufgaben direkt am Projekt.**

**Verschiedene Agenten können für Entwicklung, Tests, Reviews und Dokumentation eingesetzt werden.**

**Große Aufgaben werden in kleine Tasks aufgeteilt und unabhängige Tasks können parallel bearbeitet werden.**

Dadurch nutzen wir KI möglichst effizient, behalten aber gleichzeitig die Kontrolle und das Verständnis über unser Softwareprojekt.
