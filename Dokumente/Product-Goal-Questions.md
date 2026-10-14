# Product Goal – Fragen und Anforderungen

## 1. Ist-Zustand

### 1.1 Wie laufen Beratung und Angebotserstellung heute ab?

Die Firma Faschang berät und verkauft Innviertler Holzbacköfen hauptsächlich persönlich, besonders auf Messen. Kundenwünsche werden auf Zetteln oder Formularen erfasst. Preise werden in Excel kalkuliert, Angebote in Word erstellt und als PDF per E-Mail verschickt. Kunden können ihren Ofen bisher nicht selbst online konfigurieren.

### 1.2 Welches Problem soll gelöst werden?

Der bisherige Ablauf ist ineffizient: Wünsche, Bauteile und Preise müssen manuell zusammengestellt und in mehrere Programme übertragen werden. Das kostet Zeit und erhöht das Fehlerrisiko. Zudem fehlt eine visuelle Vorschau, mit der Kunden ihre gewünschte Ausführung vor einer Anfrage beurteilen können.

## 2. Ist-Kontext

### 2.1 Welche Akteure und Anwendungsfälle zeigt das Ist-Use-Case-Diagramm?

- **Kunde:** Wünsche nennen, Beratung erhalten und Angebot prüfen.
- **Verkäufer:** Wünsche erfassen, passende Ausführung zusammenstellen, Preis berechnen und Angebot verschicken.

**Diagramm-Aufgabe:** Diese Anwendungsfälle und ihre Zuordnung zu den beiden Akteuren darstellen.

### 2.2 Welche Daten fließen im bisherigen Ablauf?

| Datenfluss | Inhalt |
| --- | --- |
| Kunde → Verkäufer | Kontaktdaten, gewünschte Ofenausführung, Zubehör und Sonderwünsche |
| Verkäufer → Kalkulation | Gewählte Bestandteile und zugehörige Preise |
| Kalkulation → Angebot | Zusammenstellung und berechneter Gesamtpreis |
| Verkäufer → Kunde | PDF-Angebot per E-Mail |

**DFD-Aufgabe:** Wunschaufnahme, Kalkulation und Angebotserstellung mit den verwendeten Zetteln, Excel- und Word-Dateien darstellen.

## 3. Soll-Kontext

### 3.1 Wer nutzt die Webapp und welche Funktionen werden benötigt?

- **Kunde:** Grundkorpus, Seitenwände, Dach und Zubehör auswählen, Vorschau und aktuellen Preis sehen sowie eine Anfrage senden. Ein Kundenkonto ermöglicht den Zugriff auf eigene Anfragen.
- **Admin / Verkäufer:** Konfigurationsoptionen und Preise pflegen sowie eingegangene Anfragen einsehen und bearbeiten.

**Ablauf:** Ofen konfigurieren → Vorschau und Preis prüfen → Anfrage senden → PDF-Angebot automatisch erzeugen → Anfrage im Admin-Dashboard anzeigen und bearbeiten.

Der Gesamtpreis wird aus den hinterlegten Preisen der gewählten Bestandteile berechnet und in das PDF-Angebot übernommen.

Die Webapp dient der Konfiguration und Angebotsanfrage. Ein direkter Kauf mit Onlinezahlung ist nicht vorgesehen.

**Diagramm-Aufgabe:** Die genannten Funktionen den beiden Rollen zuordnen.

### 3.2 Welche Daten verarbeitet und speichert die Webapp?

| Bereich | Inhalt |
| --- | --- |
| Eingaben | Login-Daten, Auswahl von Grundkorpus, Seitenwänden, Dach und Zubehör; Kontaktdaten; Preis- und Optionsänderungen durch Admins |
| Verarbeitung | Auswahl erfassen, Gesamtpreis anhand hinterlegter Preise berechnen, Anfrage speichern und PDF-Angebot automatisch erzeugen; Anmeldung und Zugriffsrechte prüfen |
| Speicherung | Ofenbestandteile, verfügbare Optionen, Preise, Benutzer und Anfragen in einer relationalen SQL-Datenbank |
| Ausgaben | Visuelle Vorschau, aktueller Gesamtpreis, PDF-Angebot und Anfragenübersicht |

**DFD-Aufgabe:** Kunde, Admin, Verarbeitung und Datenbank mit diesen Datenflüssen verbinden.

### 3.3 Welche Schnittstellen benötigt die Webapp?

Die interne API ermöglicht die Anmeldung, das Laden der Konfigurationsoptionen und die Preisberechnung. Kunden können Konfigurationsanfragen senden und im Kundenkonto wieder ansehen. Das PDF-Angebot wird automatisch aus der gewählten Konfiguration und den hinterlegten Preisen erzeugt. Geschützte Admin-Funktionen ermöglichen die Pflege von Optionen und Preisen sowie die Bearbeitung aller Anfragen. Externe Schnittstellen sind bisher nicht vorgesehen.

### 3.4 Wie soll die Bedienung aussehen?

Die Webapp soll auf Desktop, Tablet und Smartphone bedienbar sein. Im Konfigurator wählen Kunden schrittweise Grundkorpus, Seitenwände, Dach und Zubehör. Vorschau und Gesamtpreis aktualisieren sich bei Änderungen. Vor dem Absenden zeigt eine Zusammenfassung die gewählte Ausführung.

**Zentrale Ansichten:** Startseite mit Konfigurator, Anfrageformular, Anmeldung, eigene Anfragen und Admin-Verwaltung.

**Berechtigungen:** Kunden sehen nur ihre eigenen Anfragen. Admins verwalten alle Anfragen, Optionen und Preise. Die Oberfläche soll verständliche Bezeichnungen und ein zum Betrieb passendes Design verwenden.

### 3.5 Welche Qualitätsanforderungen gelten?

| Merkmal | Konkrete Anforderung |
| --- | --- |
| Wartbarkeit | Das .NET-Backend ist modular aufgebaut; Optionen und Preise sind über Admin-Masken pflegbar. |
| Benutzbarkeit | Kunden können die Konfiguration ohne technische Vorkenntnisse durchführen. |
| Performance | Preis und Vorschau aktualisieren sich nach einer Auswahl zügig, sodass die Konfiguration flüssig und ohne störende Wartezeiten bedienbar bleibt. |
| Sicherheit | Passwörter werden sicher gehasht; Anmeldung und Rollenprüfung schützen eigene Anfragen und Admin-Funktionen. |
| Kompatibilität | Die Kernfunktionen sind in aktuellen Versionen von Chrome, Safari, Firefox und Edge nutzbar. |
| Zuverlässigkeit | Gespeicherte Anfragen bleiben erhalten; automatisierte Backups und eine geprüfte Wiederherstellung sichern die Daten. |

## 4. Ziele

### 4.1 Wann ist das Projekt erfolgreich und wie wird das geprüft?

Die folgenden Ziele gelten für die Projektabnahme. Der Abnahmetermin und die noch offenen Messwerte müssen gemeinsam festgelegt werden.

| Ziel | Nachweis bei der Abnahme |
| --- | --- |
| Ofen selbst konfigurieren | Grundkorpus, Seitenwände, Dach und Zubehör lassen sich auswählen und in einer Vorschau prüfen. |
| Manuelle Arbeit reduzieren | Konfiguration und Preis werden ohne erneute Übertragung in Excel oder Word in die Anfrage und das PDF-Angebot übernommen. |
| Bearbeitungszeit verkürzen | Zeit für einen vergleichbaren Angebotsfall vor und nach Einführung messen; Ausgangswert und angestrebte Reduktion noch festlegen. |
| Fehler vermeiden | Die gewählten Bestandteile und ihre hinterlegten Preise werden korrekt in Anfrage und PDF-Angebot übernommen; Beispielkonfigurationen bestätigen dies. |
| Anfragen zentral bearbeiten | Eine abgesendete Anfrage erscheint vollständig im Admin-Dashboard und ist dort bearbeitbar. |
| Daten selbst pflegen | Ein Admin kann Preise und Optionen ohne Codeänderung anpassen; Änderungen erscheinen im Konfigurator. |

### 4.2 Welche Angaben sind noch zu klären?

- Welche Grundkorpusse, Seitenwände, Dächer und Zubehörteile gibt es? Etwaige Einschränkungen bei Kombinationen werden später mit dem Unternehmen geklärt.
- Wie lange dauert die Angebotserstellung heute, und welche Zeitersparnis soll erreicht werden?
- Wann findet die Projektabnahme statt?

