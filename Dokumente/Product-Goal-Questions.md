# Ist-Zustand
- 1. Wie macht der Kunde heute sein Geschäft? (Business)
Frage an den Kunden: Wie sieht der aktuelle Arbeitsablauf/Prozess derzeit aus? Welche Werkzeuge, Programme oder manuellen Schritte (z. B. Excel, Zettel, verschiedene Apps) werden aktuell genutzt?

Aktuell läuft die Ofenberatung und der Verkauf größtenteils über persönliche Gespräche vorallem auf Messen statt. Kundenvorstellungen werden oft handschriftlich auf Notizzetteln oder in klassischen Formularen festgehalten. Angebote werden manuell in Word oder Excel zusammengestellt, kalkuliert und als PDF per E-Mail verschickt. Es gibt kein zentrales digitales System, in dem Kunden ihre Öfen selbst vorab konfigurieren können.

- 2. Wo ist das Problem / Bedürfnis?

Was funktioniert schlecht: Es gibt keine visuelle Vorschau der verschiedenen Ofen-Varianten (z. B. Arten von den Öfenseiten, verschiedene Platten, sowie verschiedene Dächer) für den Kunden vorab.

Zeitverlust: Das Heraussuchen von Preisen und das manuelle Erstellen von Angeboten dauert unnötig lange.

Fehler: Unstimmigkeiten bei Maßen, Ausstattungen oder Sonderwünschen bei der telefonischen Aufnahme.

Nachteile: Kein moderner digitaler Auftritt, keine Möglichkeit für Kunden, dauerhaft direkt Konfigurationen einzusehen oder eine Anfrage zu starten.

# Ist-Kontext
1. UML Use-Case-Diagramm (Ist)
1.1 Akteure: Wer (Personen, Rollen, externe Systeme) ist aktuell am Prozess beteiligt?

1.2 Zentrale Use Cases: Was tun diese Akteure derzeit konkret? Welche Aufgaben führen sie aus?

Selbst beantworten: Zeichnet das Use-Case-Diagramm für den Ist-Zustand.

2. DFD (Data Flow Diagram – Ist)
Welche Daten fließen aktuell im System?

Input: Welche Daten gibt der Nutzer oder ein externes System aktuell ein?

Output: Welche Daten oder Berichte kommen aktuell heraus?

Selbst beantworten: Erstellt eine Tabelle für eingehende/ausgehende Daten und zeichnet ggf. das DFD.

# Soll-Kontext
1. UML Use-Case-Diagramm (Soll-Zustand)
Fragen an den Kunden:

- Wer soll das neue System später nutzen? (Welche Benutzerrollen gibt es?)

Rollen: 
        - Kunde kann Öfen konfigurieren, sich einloggen, Anfragen abschicken 
        - Admin / Verkäufer: Firma Faschang – kann Preise anpassen, neue Optionen hinzufügen, Aufträge einsehen und bearbeiten.


Drittsysteme: Keine zwingenden Drittsysteme (wie Zahlungsanbieter nötig, da reiner Anfrage- und kein direkter Onlineshop-Kauf).

Aktionen: Kunde wählt Ofenmodell + Zubehör im Konfigurator, sieht Live-Preis, sendet Auftrag ab -> Backend generiert PDF-Angebot -> Admin sieht Auftrag im Dashboard.

Selbst beantworten: Das finale Soll-Use-Case-Diagramm zeichnen und die Akteure beschreiben.

2. DFD (Data Flow Diagram – Soll)
Selbst beantworten (im Team erarbeiten):

Hintergrund-Prozesse: Preiskalkulations-Service, PDF-Generierungs-Service, Authentifizierungs-Service.

Datenspeicher: Relationale SQL-Datenbank (für Ofenmodelle, Teile, Preise, Benutzer, Bestellungen).

Input: Nutzer-Klicks im Konfigurator, Admin-Eingaben für Preisänderungen.

Output: Live-Preise sowie Live-Konfiguration, visuelle Ofen-Vorschau, generiertes PDF-Angebot, Admin-Dashboard-Ansicht.

3. API (Soll-Schnittstellen)
Selbst beantworten (technische Planung aus den Kundenanforderungen):

Welche Endpunkte braucht euer System (z. B. für Login, Profil, Kernfunktionen)?

Welche externen Schnittstellen (APIs von Händlern, Zahlungsanbietern etc.) müssen integriert werden?

4. UI / UX (Soll-Konzept)
Fragen an den Kunden:

- Ansichten / Geräte: Web-App (Responsive, nutzbar auf Desktop, Tablet im Verkaufsraum und Smartphone).

- Rollen & Berechtigungen: 
    - Kunde (nur Konfigurator, eigene Anfragen)  
    - Admin (Vollzugriff auf Verwaltung, Preisgestaltung und alle Kundenaufträge).

Selbst beantworten / Ausarbeiten:

Rollen: Welche Berechtigungen haben Nutzer vs. Admin?

Zentrale Screens: Wireframes oder Figma-Entwürfe für die Haupt-Bildschirme erstellen und beschreiben.

UX-Prinzipien: Einfache, intuitive Bedienung (auch für nicht-technische Kunden und den Admin), Echtzeit-Preisanzeige, sauberes Corporate Design passend zum Thema.



Fragen an den Kunden / Selbst beantworten:

Änderbarkeit / Wartbarkeit: Hohe Modularität durch .NET-Backend und saubere Code-Struktur, damit die Firma auch ohne IT-Abteilung (durch einfache Admin-Masken) Daten pflegen kann.

Benutzbarkeit: Zielgruppe sind Ofenkäufer jeden Alters sowie der Betrieb – es bedarf einer selbsterklärenden UI.

Effizienz / Performance: Ladezeiten der Konfiguration und Preisberechnung unter 1 Sekunde.

Sicherheit: Sichere Passwort-Speicherung (Hashing), JWT-Token-Authentifizierung, Schutz des Admin-Bereichs vor unbefugtem Zugriff.

Übertragbarkeit: Läuft in allen modernen Browsern (Chrome, Safari, Firefox, Edge) dank Cloud-Hosting.

Zuverlässigkeit: Hohe Verfügbarkeit durch Cloud-Hosting (Docker) und automatisierte Backups. Überprüfung durch Unit-Tests und Funktionstests.

# Ziele (SMART-Ziele)
Fragen an den Kunden / Gemeinsam festlegen:

Wann ist das Projekt für euch ein Erfolg?

Welche konkreten, messbaren Verbesserungen erwartet ihr euch?

Selbst beantworten: Formuliert 5–8 SMART-Ziele (Spezifisch, Messbar, Aktraktiv, Realistisch, Terminiert).

Schema: Spezifisch: Was genau soll erreicht werden? | Messbar: Vorher/Nachher-Zahl (z. B. Einkaufsplanung von 30 Minuten auf unter 10 Minuten reduzieren).
