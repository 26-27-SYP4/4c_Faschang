# Leitfaden: Einsatz von KI im Softwareprojekt

## 1. Grundphilosophie & Haltung

> **KI ist ein Assistent (Co-Pilot), kein Ersatz für Entwickler (Autopilot).**

* **Letztverantwortung:** Der Entwickler ist zu 100 % für den geschriebenen Code, dessen Sicherheit, Performance und Richtigkeit verantwortlich – unabhängig davon, ob der Code von einer KI generiert wurde.

* **Kritisches Hinterfragen:** KI-Generierungen dürfen niemals ungeprüft übernommen werden. Code muss verstanden, getestet und hinterfragt werden ("Blind-Trust-Verbot").

## 2. Was KI nicht kann

### Architektur & Kritische Entscheidungen

* **Keine fundamentalen Systementscheidungen:** KI darf keine finale Anwendungsarchitektur, Datenbankdesign oder Sicherheitskonzepte eigenständig festlegen (muss davor fragen).

### Blinder Code-Einsatz

* **Kein Verstehen = Kein Commit:** Code, den der Entwickler nicht versteht, darf **nicht** in das Repository commitet werden.

## 3. Was KI kann

### Standard-Code

* **Automatisierung von Routine-Code:** KI eignet sich zur schnellen Generierung von wiederkehrendem Standard-Code (Boilerplate-Code). Dies spart Zeit bei repetitiven Aufgaben, sodass mehr Fokus auf der eigentlichen Fachlogik liegt.

### Code-Generierung & Refactoring

* **Reguläre Ausdrücke (Regex) & SQL:** Schreiben und Erklären komplexer Regex-Muster oder SQL-Queries.

* **Refactoring:** Vorschläge zur Code-Optimierung, Reduzierung von Duplikaten und Verbesserung der Lesbarkeit.

### Testing & Dokumentation

* **Unit-Tests & Testdaten:** Erstellen von Testfällen, Mock-Daten und Edge-Case-Szenarien für bestehende Funktionen.

* **Dokumentation:** Generieren von JSDoc/Docstrings, README-Entwürfen oder API-Dokumentations-Mustern.

### Problembehebung

* **Fehlermeldungen analysieren:** Verstehen von kryptischen Stack Traces, Compiler-Fehlern oder Build-Abbrüchen.
