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

# Ist-Use-Case Diagramm
<img width="686" height="840" alt="image" src="https://github.com/user-attachments/assets/f5de2f72-6ede-4799-8b0e-1f4dc6de01c7" />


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

**Ablauf:** Ofen konfigurieren → Vorschau und Preis prüfen → Absenden auslösen → PDF-Konfigurationsübersicht erzeugen → Anfrage mit PDF übermitteln → Eingangsbestätigung an Kunden und PDF-Benachrichtigungen an alle Admins senden → Anfrage mit gespeicherten PDFs im Admin-Dashboard bearbeiten → Daten manuell in AMS-ERP übernehmen → offizielles Angebot dort erstellen.

Der angezeigte Gesamtpreis wird anhand der hinterlegten Preise der gewählten Bestandteile berechnet. Welche länder- und kundenspezifischen Regeln dabei anzuwenden sind und ob Lieferkosten enthalten sein müssen, ist noch offen. Die Preisangabe im Konfigurator ersetzt kein offizielles Angebot.

Die Webapp dient der Konfiguration und Angebotsanfrage. Ein direkter Kauf mit Onlinezahlung ist nicht vorgesehen. Herstellung, Lagerverwaltung, Lieferung und Rechnungslegung werden durch das Projekt nicht neu umgesetzt.

#### Anfrage, PDF und Benachrichtigungen im Geschäftsablauf

Der Kunde prüft vor dem Absenden seine Auswahl und den angezeigten Preis. Die Webapp prüft die Anfrage nach der Anmeldung erneut und erstellt die PDF-Konfigurationsübersicht. Erst wenn die PDF-Datei erfolgreich erzeugt wurde, werden Anfrage und Dokument dauerhaft gemeinsam gespeichert. Die Erfolgsbestätigung auf der Website bezieht sich auf diesen abgeschlossenen Speichervorgang.

Nach der Speicherung erhält der anfragende Kunde eine Eingangsbestätigung per E-Mail. Zusätzlich erhält jedes Benutzerkonto mit Adminrolle eine Benachrichtigung über das neue gespeicherte PDF. Beide Nachrichtenarten werden über Brevo von `faschang@backöfen.at` versendet. Die Adminbenachrichtigung dient dazu, den Vertrieb auf neue bearbeitbare Dokumente aufmerksam zu machen. Sie verweist auf die zugehörige Anfrage in der geschützten Adminansicht.

Die Benachrichtigung bezieht sich auf ein neues Dokument. Das wiederholte Öffnen oder Herunterladen einer bereits gespeicherten Datei löst keine weitere Benachrichtigung aus. Wird später im Rahmen eines vorgesehenen Ablaufs eine neue PDF-Version gespeichert, erhalten alle Admins eine Nachricht über diese neue Dokumentversion. Daraus entsteht kein zusätzlicher Auftrag für eine manuelle Neuerzeugungsfunktion.

Scheitert die PDF-Erstellung oder die gemeinsame Speicherung, wird die Anfrage nicht als erfolgreich übermittelt bestätigt und es werden keine E-Mails dafür versendet. Die Konfiguration und die Formulareingaben bleiben für die Korrektur oder einen erneuten Versuch erhalten. Scheitert dagegen erst der E-Mail-Versand, bleiben die erfolgreich gespeicherte Anfrage und ihr PDF für Kunde und Admin zugänglich. Der Kunde soll erkennen können, dass seine Anfrage gespeichert wurde, auch wenn ihre E-Mail-Bestätigung aussteht oder fehlgeschlagen ist.

Ein Fehler beim Versand an einen einzelnen Admin darf die Benachrichtigung der übrigen Admins nicht verhindern. Die Nachricht selbst begründet keine Zugriffsberechtigung. Der Zugriff auf den enthaltenen Link erfordert weiterhin Anmeldung und die Adminrolle.

### Soll-Use-Case Diagramm

<img width="940" height="1056" alt="Use-Case-Diagramm" src="https://github.com/user-attachments/assets/b463d911-22fe-4611-adc6-c792ab32ed31" />

Das oben eingebettete Diagramm zeigt einen früheren Entwurfsstand. Es bildet den erweiterten Ablauf noch nicht vollständig ab. Das folgende Diagramm beschreibt den aktuellen Ablauf von der Anfrage bis zur Bearbeitung. Die Use-Case-Grafik muss bei ihrer nächsten Überarbeitung ebenfalls PDF-Speicherung und beide Nachrichtenarten berücksichtigen.

```mermaid
flowchart TD
    A["Kunde prüft Konfiguration und Preis"] --> B["Anmelden und Absenden auslösen"]
    B --> C["Backend prüft Eingaben, Berechtigung und aktuellen Preis"]
    C --> D{"Anfrage gültig und Preis bestätigt?"}
    D -- Nein --> E["Auswahl erhalten und Korrektur ermöglichen"]
    D -- Ja --> F["PDF erstellen"]
    F --> G{"PDF erstellt?"}
    G -- Nein --> H["PDF-Fehler erklären und Eingaben erhalten"]
    G -- Ja --> I["Anfrage und PDF-Datei gemeinsam dauerhaft speichern"]
    I --> J{"Speicherung erfolgreich?"}
    J -- Nein --> K["Speicherfehler erklären, keine E-Mail auslösen"]
    J -- Ja --> L["Erfolg auf Website bestätigen"]
    L --> M["Eingangsbestätigung über Brevo an Kunden"]
    L --> N["Benachrichtigung über Brevo an alle Admins"]
    L --> O["Anfrage und gespeicherte PDFs abrufbar"]
    N --> P["Admin meldet sich an und öffnet Anfrage"]
    P --> Q["Gespeicherte PDF-Version ansehen"]
    Q --> R["Daten manuell nach AMS-ERP übernehmen"]
    R --> S["Offizielles Angebot in AMS-ERP erstellen"]
    M --> T["Versandergebnis getrennt vom Speicherergebnis behandeln"]
    N --> T
```

### 3.2 Welche Daten verarbeitet und speichert die Webapp?

| Bereich | Inhalt |
| --- | --- |
| Eingaben | Login-Daten, Auswahl von Grundkorpus, Seitenwänden, Dach und Zubehör; Kontaktdaten; Preis- und Optionsänderungen durch Admins |
| Verarbeitung | Auswahl erfassen, Preis anhand hinterlegter Preise und noch festzulegender Regeln berechnen, Anmeldung und Zugriffsrechte prüfen, PDF-Konfigurationsübersicht erzeugen und anschließend die Anfrage speichern |
| Speicherung | Ofenbestandteile, verfügbare Optionen, Preise, Benutzer, Anfragen und die erzeugten PDF-Dateien mit ihren Versionen in PostgreSQL |
| Ausgaben | Visuelle Vorschau, aktueller Preis, PDF-Konfigurationsübersicht, Anfragenübersicht und E-Mail-Eingangsbestätigung |

Die PDF-Datei selbst bleibt in PostgreSQL gespeichert. Jeder Dokumentdatensatz gehört zu einer Anfrage und enthält eine eindeutige Dokument-ID, einen Erstellungszeitpunkt und eine Version. Eine neue Version erhält eine neue Dokument-ID. Frühere Dateien bleiben erhalten und zeigen den damaligen Konfigurations- und Preisstand.

Kunden öffnen die zu ihren eigenen Anfragen gehörenden Dokumente im Kundenkonto. Admins öffnen die gespeicherten Dokumente über die Detailansicht einer Anfrage. Dort sind die vorhandenen Versionen voneinander unterscheidbar. Ein Abruf liefert die gespeicherte Datei und erzeugt keine neue PDF-Version. Die Dateien müssen Neustarts und Deployments überstehen und gemeinsam mit den übrigen Anfragedaten wiederhergestellt werden können. Aufbewahrungs- und Löschfristen werden noch abgestimmt.

**DFD-Aufgabe:** Kunde, Admin, Verarbeitung und Datenbank mit diesen Datenflüssen verbinden. Die manuelle Weitergabe an AMS-ERP als anschließenden Arbeitsschritt kennzeichnen. Neue gespeicherte PDFs lösen zusätzlich Benachrichtigungen über Brevo an alle Admins aus. Brevo als externen Empfänger des Versandauftrags und die Eingangsbestätigung an den Kunden ergänzen.

### 3.3 Wie wird die Webapp eingebunden und welche Schnittstellen werden benötigt?

Der Konfigurator soll in die bestehende Homepage eingebunden werden. Die konkrete technische Einbindung ist noch festzulegen.

Die interne API ermöglicht die Anmeldung, das Laden der Konfigurationsoptionen, die Preisberechnung und die Bearbeitung der Anfragen. Geschützte Admin-Funktionen unterstützen die Pflege von Optionen und Preisen.

Die PDF-Konfigurationsübersicht dient als Grundlage für die manuelle Übernahme der Kundenwünsche in AMS-ERP. Die vollständige Auswahl und der bestätigte Preisstand sind festgelegt. Zusätzliche Pflichtfelder sind noch abzustimmen. Für die E-Mail-Eingangsbestätigung verwendet das Backend die externe Brevo-API mit dem Absender faschang@backöfen.at. Derselbe Dienst und Absender benachrichtigen alle Admins über jedes neue gespeicherte PDF. Admins können die gespeicherten Dateien in der Adminansicht öffnen. Eine automatische ERP-Anbindung ist nicht vorgesehen.

Vor echtem Versand werden das Brevo-Konto, die Absenderfreigabe und die Verifizierung der Firmendomain eingerichtet. Der API-Schlüssel bleibt im Backend. Kontozugang und Betriebsinformationen müssen bei der Übergabe an Faschang nachvollziehbar sein. Die Einrichtung ist als eigener Arbeitsumfang in F-06.6 beschrieben. Sie ist derzeit eine umzusetzende Voraussetzung und keine bereits erledigte Betriebsaufgabe.

Der genaue Nachrichtentext, der Anzeigename, eine mögliche Antwortadresse und ein möglicher PDF-Anhang sind noch nicht festgelegt. Die Adminbenachrichtigung enthält bereits verbindlich die Zuordnung zur Anfrage und den geschützten Link. Die Entscheidung für diese beiden Nachrichtenarten legt keine E-Mails für Registrierung oder Passwortzurücksetzung fest.

### 3.4 Wie soll die Bedienung aussehen?

Die Webapp soll auf Desktop, Tablet und Smartphone bedienbar sein. Im Konfigurator wählen Kunden die Bestandteile schrittweise aus. Vorschau und Preis aktualisieren sich bei Änderungen. Vor dem Absenden zeigt eine Zusammenfassung die gewählte Ausführung.

**Zentrale Ansichten:** Konfigurator, Anfrageformular, Anmeldung, eigene Anfragen und Admin-Verwaltung.

**Berechtigungen:** Kunden sehen nur ihre eigenen Anfragen. Admins verwalten alle Anfragen, Optionen und Preise. Die Oberfläche soll verständliche Bezeichnungen und ein zum Betrieb passendes Design verwenden.

In der Admin-Detailansicht werden die gespeicherten PDFs einer Anfrage mit Version und Erstellungszeitpunkt angeboten. Nach dem Öffnen einer Mailbenachrichtigung gelangt ein angemeldeter Admin zur zugehörigen Anfrage und kann das Dokument dort ansehen. Ohne Anmeldung wird zunächst die Anmeldung benötigt. Ein Kunde erhält dadurch keinen Zugang zur Adminansicht. Ein Versandproblem darf den Zugriff auf ein bereits gespeichertes PDF nicht sperren.

### 3.5 Welche Qualitätsanforderungen gelten?

| Merkmal | Konkrete Anforderung |
| --- | --- |
| Wartbarkeit | Das .NET-Backend ist modular aufgebaut; Optionen und Preise sind über Admin-Masken pflegbar. |
| Benutzbarkeit | Kunden können die Konfiguration ohne technische Vorkenntnisse durchführen. |
| Performance | Nach einer Auswahländerung sind der aktualisierte Preis und die aktualisierte Vorschau jeweils innerhalb von maximal 3 Sekunden sichtbar. Gemessen wird ab dem Auslösen der Änderung bis zur sichtbaren Darstellung des neuen Auswahlstands. |
| Sicherheit | Passwörter werden sicher gehasht; Anmeldung und Rollenprüfung schützen eigene Anfragen und Admin-Funktionen. |
| Kompatibilität | Die Kernfunktionen sind in aktuellen Versionen von Chrome, Safari, Firefox und Edge nutzbar. |
| Zuverlässigkeit | Gespeicherte Anfragen und PDF-Dateien einschließlich ihrer Zuordnung und Versionen bleiben erhalten. Automatisierte Backups und eine geprüfte Wiederherstellung sichern diesen Bestand. E-Mail-Fehler verändern ihn nicht. |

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
| Neue Dokumente erkennen | Alle Admins werden über jedes neue gespeicherte PDF benachrichtigt und können die zugehörige Datei nach Anmeldung in der Adminansicht öffnen. |
| Dokumente erhalten | Gespeicherte PDF-Versionen bleiben nach Neustart und Deployment sowie nach der geprüften Wiederherstellung abrufbar. |
| Eingang bestätigen | Nach erfolgreicher Anfrage wird die Kundenbestätigung über den festgelegten Brevo-Absender versendet. Versandfehler werden getrennt von der Speicherung behandelt. |
| Daten selbst pflegen | Ein Admin kann Preise und Optionen ohne Codeänderung anpassen; Änderungen erscheinen im Konfigurator. |

Die offenen Fragen zu diesem Product Goal sind in der [zentralen Fragensammlung](Anforderungen/Fragen.md) ausgelagert.
