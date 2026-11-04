# Product Goal – Fragen und Anforderungen

## Übergeordnetes Produktziel

Die Firma Faschang möchte ihren Vertrieb durch einen Online-Konfigurator auf der bestehenden Homepage unterstützen. Kunden sollen ihre gewünschte Ofenausführung selbst zusammenstellen und als Anfrage mit einer PDF-Konfigurationsübersicht übermitteln können. Diese bildet die Grundlage für die weitere persönliche Beratung und Angebotserstellung im bestehenden AMS-ERP-System.

## 1. Ist-Zustand

### 1.1 Vertrieb und Beratung

Die Firma Faschang vertreibt ihre Innviertler Holzbacköfen über Messen und Veranstaltungen, Mundpropaganda sowie die bestehende Homepage. Zusätzlich gibt es einen Ausstellungsraum, in dem Kunden die Öfen besichtigen können.

Kunden können ihre gewünschte Ofenausführung anhand eines Informationsblatts zusammenstellen und anschließend persönlich kaufen. Auf Messen wird die gewünschte Konfiguration schriftlich aufgenommen. Das offizielle Angebot wird danach im bestehenden AMS-ERP-System erstellt. Ein Online-Konfigurator steht bisher nicht zur Verfügung.

### 1.2 Entwicklung und Konstruktion

Die grundlegende Entwicklung und Konstruktion der Öfen ist abgeschlossen. Änderungen sind derzeit nicht geplant. Der Schwerpunkt liegt auf der Weiterentwicklung von Vertrieb und Verkauf.

Technische Zeichnungen liegen für den Grundkorpus vor, der bei der Firma Faschang hergestellt wird. Für die weiteren Komponenten beziehungsweise deren Zusammenstellung bestehen laut bisheriger Auskunft keine technischen Zeichnungen.

### 1.3 Herstellung, Einkauf und Lager

Der Grundkorpus wird bei der Firma Faschang auf Vorrat produziert und auf Lager gehalten. Weitere Komponenten werden zugekauft, beschichtet und anschließend zur jeweiligen Ofenausführung zusammengeschraubt.

Der Bedarf für Nachbestellungen wird durch Kontrolle der Lagerbestände festgestellt. Die Komponentenbestände werden laut bisheriger Auskunft nicht im ERP-System verwaltet.

### 1.4 Auftragsabwicklung und Rechnungslegung

AMS-ERP unterstützt die kaufmännische Abwicklung von der Angebotserstellung über die Auftrags- und Lieferabwicklung bis zur Rechnungslegung.

Beim Verkauf in Deutschland, Österreich und der Schweiz müssen länder- und kundenspezifische Preis- und Steuerregeln berücksichtigt werden. Es ist wichtig zu Erwähnen das der Verkauf an Privatpersonen geht. Die konkreten Regeln, insbesondere für die Schweiz, sind noch zu klären.

### 1.5 Lieferung und Aufstellung

Als Möglichkeiten wurden die Bereitstellung ab Werk sowie eine Lieferung mit Einschulung genannt. Bei einer Lieferung wird der Ofen bis zu einer vereinbarten Aufstellfläche gebracht. Die weitere Positionierung am endgültigen Stellplatz übernimmt der Kunde.

## 2. Probleme und Handlungsbedarf

Die schriftlich aufgenommenen Kundenwünsche müssen für die Angebotserstellung manuell in AMS-ERP übertragen werden. Die digitale Unterstützung der Produktauswahl soll den Vertrieb verbessern und eine strukturierte Grundlage für die weitere Bearbeitung schaffen.

### 2.1 Welche Akteure und Anwendungsfälle zeigt das Ist-Use-Case-Diagramm?

- **Kunde:** Wünsche nennen, Beratung erhalten und Angebot prüfen.
- **Verkäufer:** Wünsche erfassen, passende Ausführung zusammenstellen und das offizielle Angebot in AMS-ERP erstellen.

**Diagramm-Aufgabe:** Diese Anwendungsfälle und ihre Zuordnung zu den beiden Akteuren darstellen.

### 2.2 Welche Daten fließen im bisherigen Ablauf?

| Datenfluss | Inhalt |
| --- | --- |
| Kunde → Verkäufer | Kontaktdaten, gewünschte Ofenausführung, Zubehör |
| Verkäufer → AMS-ERP | Manuelle Übernahme der schriftlich erfassten Kundenwünsche zur Angebotserstellung |
| AMS-ERP → Verkäufer → Kunde | Offizielles Angebot |

**DFD-Aufgabe:** Schriftliche Wunschaufnahme, manuelle Datenübernahme und Angebotserstellung mit AMS-ERP darstellen.

## 3. Soll-Zustand

### 3.1 Wer nutzt die Webapp und welche Funktionen werden benötigt?

- **Kunde:** Grundkorpus, Seitenwände, Dach und Zubehör auswählen, Vorschau und aktuellen Preis sehen sowie eine Anfrage senden. Ein Kundenkonto ermöglicht den Zugriff auf eigene Anfragen.
- **Admin / Verkäufer:** Konfigurationsoptionen und Preise pflegen sowie eingegangene Anfragen einsehen und bearbeiten.

**Ablauf:** Ofen konfigurieren → Vorschau und Preis prüfen → Anfrage senden → PDF-Konfigurationsübersicht erzeugen → Anfrage im Admin-Dashboard bearbeiten → Daten manuell in AMS-ERP übernehmen → offizielles Angebot dort erstellen.

Der angezeigte Gesamtpreis wird anhand der hinterlegten Preise der gewählten Bestandteile berechnet. Welche länder- und kundenspezifischen Regeln dabei anzuwenden sind und ob Lieferkosten enthalten sein müssen, ist noch offen. Die Preisangabe im Konfigurator ersetzt kein offizielles Angebot.

Die Webapp dient der Konfiguration und Angebotsanfrage. Ein direkter Kauf mit Onlinezahlung ist nicht vorgesehen. Herstellung, Lagerverwaltung, Lieferung und Rechnungslegung werden durch das Projekt nicht neu umgesetzt.

### Use-Case-Diagramm

<img width="940" height="1056" alt="Use-Case-Diagramm" src="https://github.com/user-attachments/assets/b463d911-22fe-4611-adc6-c792ab32ed31" />

Das bestehende Diagramm ist auf Übereinstimmung mit dem aktualisierten Soll-Ablauf zu prüfen, insbesondere hinsichtlich der PDF-Konfigurationsübersicht und der Angebotserstellung in AMS-ERP.

### 3.2 Welche Daten verarbeitet und speichert die Webapp?

| Bereich | Inhalt |
| --- | --- |
| Eingaben | Login-Daten, Auswahl von Grundkorpus, Seitenwänden, Dach und Zubehör; Kontaktdaten; Preis- und Optionsänderungen durch Admins |
| Verarbeitung | Auswahl erfassen, Preis anhand hinterlegter Preise und noch festzulegender Regeln berechnen, Anfrage speichern und PDF-Konfigurationsübersicht erzeugen; Anmeldung und Zugriffsrechte prüfen |
| Speicherung | Ofenbestandteile, verfügbare Optionen, Preise, Benutzer und Anfragen in einer relationalen SQL-Datenbank |
| Ausgaben | Visuelle Vorschau, aktueller Preis, PDF-Konfigurationsübersicht und Anfragenübersicht |

**DFD-Aufgabe:** Kunde, Admin, Verarbeitung und Datenbank mit diesen Datenflüssen verbinden. Die manuelle Weitergabe an AMS-ERP als anschließenden Arbeitsschritt kennzeichnen.

### 3.3 Wie wird die Webapp eingebunden und welche Schnittstellen werden benötigt?

Der Konfigurator soll in die bestehende Homepage eingebunden werden. Die konkrete technische Einbindung ist noch festzulegen.

Die interne API ermöglicht die Anmeldung, das Laden der Konfigurationsoptionen, die Preisberechnung und die Bearbeitung der Anfragen. Geschützte Admin-Funktionen unterstützen die Pflege von Optionen und Preisen.

Die PDF-Konfigurationsübersicht dient als Grundlage für die manuelle Übernahme der Kundenwünsche in AMS-ERP. Ihr genauer Inhalt ist noch festzulegen. Eine automatische ERP-Anbindung und weitere externe Datenschnittstellen sind zunächst nicht vorgesehen.

### 3.4 Wie soll die Bedienung aussehen?

Die Webapp soll auf Desktop, Tablet und Smartphone bedienbar sein. Im Konfigurator wählen Kunden die Bestandteile schrittweise aus. Vorschau und Preis aktualisieren sich bei Änderungen. Vor dem Absenden zeigt eine Zusammenfassung die gewählte Ausführung.

**Zentrale Ansichten:** Konfigurator, Anfrageformular, Anmeldung, eigene Anfragen und Admin-Verwaltung.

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

## 4. Ziele und Abnahme

Die folgenden Ziele gelten für die Projektabnahme. Der Abnahmetermin und die noch offenen Messwerte müssen gemeinsam festgelegt werden.

| Ziel | Nachweis bei der Abnahme |
| --- | --- |
| Ofen selbst konfigurieren | Grundkorpus, Seitenwände, Dach und Zubehör lassen sich auswählen und in einer Vorschau prüfen. |
| Kundenwünsche strukturiert erfassen | Die Auswahl wird vollständig in der Anfrage und der PDF-Konfigurationsübersicht wiedergegeben. |
| Weiterbearbeitung unterstützen | Ein Verkäufer kann die für die Angebotserstellung vereinbarten Angaben aus der Übersicht manuell in AMS-ERP übernehmen. |
| Bearbeitungsaufwand bewerten | Den Aufwand für einen vergleichbaren Fall vor und nach Einführung messen; Ausgangswert und angestrebte Verbesserung noch festlegen. |
| Konfigurations- und Preisdaten korrekt ausgeben | Beispielkonfigurationen bestätigen die korrekte Übernahme der Auswahl sowie die Preisberechnung nach den vereinbarten Regeln. |
| Anfragen zentral bearbeiten | Eine abgesendete Anfrage erscheint vollständig im Admin-Dashboard und ist dort bearbeitbar. |
| Daten selbst pflegen | Ein Admin kann Preise und Optionen ohne Codeänderung anpassen; Änderungen erscheinen im Konfigurator. |

## 5. Offene Fragen

- Gibt es Komponenten, die nicht miteinander kombiniert werden dürfen?
- Welche Preis- und Steuerregeln muss der Konfigurator für die jeweiligen Länder und Kundentypen berücksichtigen?
- Welche Angaben muss die PDF-Konfigurationsübersicht enthalten?
- Müssen Lieferkosten mit eingerechnet werden?
- Wie wird der Konfigurator technisch in die bestehende Homepage eingebunden?
- Welcher Abnahmetermin und welche messbaren Zielwerte werden vereinbart?
