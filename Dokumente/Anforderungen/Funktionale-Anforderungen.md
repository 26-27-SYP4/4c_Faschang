# Funktionale Anforderungen

**Zugehöriger Arbeitsauftrag:** [#2 – Funktionale Anforderungen ausarbeiten](../Anforderungsdokument.md#arbeitsauftrag-2--funktionale-anforderungen-ausarbeiten)

Die Anforderungen sind in kleine Teilanforderungen zerlegt. Jede Teilanforderung beschreibt ein einzelnes Verhalten, das später geplant und geprüft werden kann. Die Priorität ist als Muss, Soll oder Kann angegeben. Unbeantwortete Geschäftsfragen sind unten nach Anforderungs-ID gesammelt.

## F-01 – Auswahlmöglichkeiten konfigurieren

### F-01.1 – Kategorien anzeigen

- **Beschreibung:** Der Konfigurator zeigt die Kategorien Grundkorpus, Seitenwände, Dach und Zubehör.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Alle vier Kategorien sind im Konfigurator erkennbar. Eine Kategorie ohne verfügbare Optionen wird nicht als auswählbar dargestellt.

### F-01.2 – Verfügbare Optionen je Kategorie anzeigen

- **Beschreibung:** Innerhalb einer Kategorie zeigt der Konfigurator alle dafür freigegebenen Optionen mit verständlicher Bezeichnung.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Jede aktive Option erscheint genau in ihrer vorgesehenen Kategorie. Archivierte oder deaktivierte Optionen können nicht neu ausgewählt werden.

### F-01.3 – Auswahl ändern

- **Beschreibung:** Der Kunde kann eine Option auswählen, wechseln oder – wo zulässig – abwählen.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Die Oberfläche zeigt eindeutig, welche Optionen ausgewählt sind. Für eine verpflichtende Auswahl wird intern ein boolescher Pflichtwert geführt. Nach einer Änderung werden alle davon abhängigen Ansichten aktualisiert.

## F-02 – Zulässige Kombinationen prüfen

### F-02.1 – Kombinationsregeln anwenden

- **Beschreibung:** Der Konfigurator prüft die Auswahl anhand der vom Unternehmen bestätigten Kombinationsregeln.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Für jede bestätigte Regel gibt es mindestens eine erlaubte und, falls zutreffend, eine verbotene Beispielkombination. Die Anwendung bewertet diese Beispiele wie in der Regel festgelegt.

### F-02.2 – Ungültige Auswahl erklären

- **Beschreibung:** Wenn eine Kombination nicht zulässig ist, zeigt der Konfigurator an, welche Auswahl geändert werden muss.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Bei einer ungültigen Kombination zeigt die Oberfläche die Rückmeldung „Komponente inkompatibel“; der Kunde kann die betroffene Auswahl ändern.

### F-02.3 – Ungültige Anfrage verhindern

- **Beschreibung:** Eine Konfiguration, die bestätigten Kombinationsregeln widerspricht, kann nicht als Anfrage abgesendet werden.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Der Absendevorgang wird für jede verbotene Beispielkombination abgelehnt; die Auswahl bleibt sichtbar und kann korrigiert werden.

## F-03 – Visuelle Vorschau anzeigen

### F-03.1 – Vorschau für die aktuelle Auswahl darstellen

- **Beschreibung:** Die Vorschau zeigt die Ofenausführung entsprechend der aktuellen Auswahl.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Für eine vereinbarte Beispielkonfiguration stimmt die angezeigte Vorschau mit den gewählten Komponenten überein.

### F-03.2 – Vorschau nach Änderungen aktualisieren

- **Beschreibung:** Eine Änderung an einer Auswahl aktualisiert die betroffenen Teile der Vorschau.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Nach jeder Änderung der Beispielauswahl zeigt die Vorschau den neuen Stand und keine zuvor abgewählten Komponenten.

## F-04 – Preis berechnen und anzeigen

### F-04.1 – Preise der gewählten Bestandteile verwenden

- **Beschreibung:** Für die Berechnung werden die aktuell gültigen, im System hinterlegten Preise der gewählten Bestandteile verwendet.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Für jede Testoption wird der im System hinterlegte Preis in der Berechnung berücksichtigt.

### F-04.2 – Gesamtpreis berechnen

- **Beschreibung:** Der Konfigurator berechnet den Gesamtpreis aus den gewählten Bestandteilen nach den bestätigten Preisregeln.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Für freigegebene Beispielkonfigurationen stimmt das Ergebnis mit einer unabhängig vorbereiteten Sollberechnung nach denselben Regeln überein.

### F-04.3 – Preis nach Auswahländerung aktualisieren

- **Beschreibung:** Eine Änderung der Auswahl löst eine neue Preisberechnung aus.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Nach Hinzufügen, Wechseln oder Entfernen einer preiswirksamen Option entspricht die Anzeige der neu berechneten Summe.

### F-04.4 – Preis als unverbindlich kennzeichnen

- **Beschreibung:** Der angezeigte Konfiguratorpreis wird nicht als offizielles Angebot dargestellt.
- **Priorität:** Muss
- **Akzeptanzkriterien:** In der Preisansicht und vor dem Absenden ist erkennbar, dass die Preisangabe kein offizielles Angebot ersetzt. Das offizielle Angebot wird in AMS-ERP erstellt.

## F-05 – Konfiguration vor dem Absenden prüfen

### F-05.1 – Zusammenfassung anzeigen

- **Beschreibung:** Vor dem Absenden zeigt die Webapp eine Zusammenfassung aller ausgewählten Komponenten und des berechneten Preises.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Die Zusammenfassung enthält jede ausgewählte Komponente und denselben Preis wie der Konfigurator.

### F-05.2 – Auswahl aus der Zusammenfassung korrigieren

- **Beschreibung:** Der Kunde kann von der Zusammenfassung zurück zur Konfiguration wechseln und Änderungen vornehmen.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Nach einer Korrektur werden Vorschau, Zusammenfassung und Preis auf denselben neuen Auswahlstand aktualisiert.

## F-06 – Anfrage erfassen und speichern

### F-06.1 – Kontaktdaten erfassen

- **Beschreibung:** Das Anfrageformular erfasst die vom Unternehmen festgelegten Kontaktdaten. Zum Absenden muss der Kunde angemeldet sein; Gäste ohne Konto können keine Anfrage senden.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Die festgelegten Felder sind im Formular vorhanden und werden mit der Anfrage gespeichert.

### F-06.2 – Eingaben prüfen

- **Beschreibung:** Vor dem Absenden prüft die Webapp, ob alle festgelegten Pflichtfelder ausgefüllt sind. Zusätzliche Formatregeln sind nicht erforderlich.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Fehlende Pflichtangaben verhindern das Absenden. Die Rückmeldung nennt das betroffene Feld verständlich. Es werden keine zusätzlichen, projektspezifischen Formatregeln geprüft.

### F-06.3 – Anfrage absenden und speichern

- **Beschreibung:** Nach erfolgreicher Prüfung speichert die Webapp die Anfrage zusammen mit Konfiguration, Kontaktdaten und Preisstand.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Eine gültig abgesendete Anfrage wird genau einmal gespeichert, erhält eine eindeutige Kennung und ist für Admin/Vertrieb auffindbar.

### F-06.4 – Ergebnis des Absendevorgangs anzeigen

- **Beschreibung:** Die Webapp informiert den Kunden, ob die Anfrage erfolgreich gespeichert wurde.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Bei Erfolg wird eine eindeutige Bestätigung angezeigt. Bei einem Fehler wird erklärt, dass die Anfrage nicht erfolgreich übermittelt wurde und welche nächsten Schritte möglich sind.

## F-07 – PDF-Konfigurationsübersicht erzeugen

### F-07.1 – PDF zur gespeicherten Anfrage erzeugen

- **Beschreibung:** Für eine gespeicherte Anfrage erstellt die Webapp eine PDF-Konfigurationsübersicht.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Nach erfolgreichem Speichern ist der Anfrage eine PDF-Datei zugeordnet, die geöffnet werden kann.

### F-07.2 – Vereinbarte Angaben in das PDF übernehmen

- **Beschreibung:** Das PDF enthält die für Beratung und manuelle Übernahme nach AMS-ERP vereinbarten Angaben.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Jedes später festgelegte Pflichtfeld erscheint im PDF mit demselben Wert wie in der gespeicherten Anfrage.

### F-07.3 – PDF als Konfigurationsübersicht kennzeichnen

- **Beschreibung:** Das PDF wird als Konfigurationsübersicht und nicht als offizielles Angebot ausgegeben.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Das PDF ist eindeutig als Konfigurationsübersicht erkennbar. Es behauptet nicht, ein verbindliches Angebot zu sein. Das offizielle Angebot wird anschließend in AMS-ERP erstellt.

## F-08 – Historische Anfragewerte erhalten

### F-08.1 – Konfiguration zum Absendezeitpunkt speichern

- **Beschreibung:** Eine gespeicherte Anfrage behält die zum Absendezeitpunkt ausgewählten Komponenten, auch wenn Optionen später geändert oder deaktiviert werden.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Nach einer Änderung oder Deaktivierung einer Option zeigt eine ältere Anfrage weiterhin die ursprünglich gespeicherte Komponentenauswahl.

### F-08.2 – Preisstand zum Absendezeitpunkt speichern

- **Beschreibung:** Eine gespeicherte Anfrage behält die zum Absendezeitpunkt verwendeten Preiswerte und das berechnete Ergebnis.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Nach einer Preisänderung zeigt eine ältere Anfrage weiterhin ihre ursprünglichen Preiswerte; eine neue Anfrage verwendet die aktualisierten Preise.

## F-09 – Kundenkonto und eigene Anfragen

### F-09.1 – Eigene Anfragen auflisten

- **Beschreibung:** Ein angemeldeter Kunde kann seine gespeicherten Anfragen in einer Übersicht sehen.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Die Übersicht zeigt nur Anfragen an, die dem angemeldeten Kundenkonto zugeordnet sind.

### F-09.2 – Eigene Anfrage öffnen

- **Beschreibung:** Ein Kunde kann die Details einer eigenen Anfrage ansehen.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Die Detailansicht zeigt die gespeicherte Konfiguration und den gespeicherten Preisstand dieser Anfrage. Der Kunde kann die zugehörige PDF-Konfigurationsübersicht in seinem Konto öffnen.

### F-09.3 – Konto für Anfrage voraussetzen

- **Beschreibung:** Zum Absenden einer Anfrage muss ein Kundenkonto angemeldet sein.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Ein angemeldeter Kunde kann eine Anfrage absenden. Ein Gast ohne Anmeldung kann keine Anfrage absenden.

### F-09.4 – Kundenkonto verwalten

- **Beschreibung:** Kunden können ein Konto registrieren, ihr Passwort zurücksetzen und die Löschung ihres Kontos veranlassen.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Nach Festlegung der Abläufe kann ein Kunde die bestätigten Kontoaktionen durchführen.

## F-10 – Optionen und Preise administrieren

### F-10.1 – Optionen pflegen

- **Beschreibung:** Berechtigte Admins können Konfigurationsoptionen ohne Codeänderung anlegen, Details und Beschreibungen bearbeiten, Optionen deaktivieren und löschen. Preise werden in F-10.2 gepflegt.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Admins können eine Option anlegen, Details/Beschreibung bearbeiten, deaktivieren und löschen. Deaktivierte Optionen stehen für neue Konfigurationen nicht mehr zur Auswahl.

### F-10.2 – Preise pflegen

- **Beschreibung:** Berechtigte Admins können den Preis einer Option ohne Codeänderung ändern.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Nach dem Speichern wird der neue Preis bei einer neuen Konfiguration verwendet. Bereits gespeicherte Anfragen bleiben gemäß F-08 nachvollziehbar.

### F-10.3 – Änderungen im Konfigurator verwenden

- **Beschreibung:** Der Konfigurator verwendet die aktuell freigegebenen Optionen und Preise.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Nach dem Speichern einer Admin-Änderung zeigt eine neu gestartete Konfiguration den aktualisierten Stand.

### F-10.4 – Detailfelder für Optionen festlegen

- **Beschreibung:** Die genauen Detailangaben, die Admins bei einer Option pflegen können, werden festgelegt.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Nach Festlegung der Feldliste können Admins diese Angaben an einer Option pflegen und im Konfigurator anzeigen.

## F-11 – Anfragen administrieren und manuell an AMS-ERP übergeben

### F-11.1 – Anfragenübersicht anzeigen

- **Beschreibung:** Admin/Vertrieb kann alle eingegangenen Anfragen in einer Verwaltungsansicht sehen.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Eine gespeicherte Testanfrage erscheint mit Kennung und den gespeicherten Angaben in der Übersicht.

### F-11.2 – Anfrage im Detail öffnen

- **Beschreibung:** Admin/Vertrieb kann die vollständigen gespeicherten Angaben einer Anfrage öffnen.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Die Detailansicht enthält Konfiguration, Kontaktdaten und den Preisstand, die mit der Anfrage gespeichert wurden.

### F-11.3 – Anfrage im vereinbarten Umfang bearbeiten

- **Beschreibung:** Admin/Vertrieb kann eine Anfrage im vom Unternehmen festgelegten Umfang bearbeiten.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Nach Festlegung der erlaubten Änderungen können diese gespeichert und anschließend in der Anfrageansicht wiedergefunden werden.

### F-11.4 – Manuelle ERP-Übergabe unterstützen

- **Beschreibung:** Die Anfrage und PDF-Konfigurationsübersicht stellen die vereinbarten Angaben für die manuelle Übernahme nach AMS-ERP bereit.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Admin/Vertrieb kann die vereinbarten Angaben aus der Anfrage bzw. PDF ablesen und manuell in AMS-ERP übertragen. Die Webapp erstellt kein offizielles Angebot und führt keine automatische ERP-Übertragung durch.

### F-11.5 – ERP-Übergabe in der Webapp markieren

- **Beschreibung:** Die Webapp kann festhalten, ob eine Anfrage manuell nach AMS-ERP übernommen wurde.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Falls diese Funktion bestätigt wird, kann Admin/Vertrieb eine Anfrage als nach AMS-ERP übernommen kennzeichnen und den gespeicherten Stand wiedersehen.

## F-12 – Rollen und Berechtigungen durchsetzen

### F-12.1 – Verwaltungsfunktionen auf Admin/Vertrieb beschränken

- **Beschreibung:** Nur Konten mit Admin-/Vertriebsrolle können Optionen, Preise und alle Anfragen verwalten.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Ein Kundenkonto kann keine Verwaltungsfunktion ausführen. Ein Konto mit Admin-/Vertriebsrolle kann die vorgesehenen Verwaltungsfunktionen verwenden.
- **Abgrenzung:** Die technische Prüfung der Sicherheit ist in [Q-04](Qualitaetsanforderungen.md#q-04--schutz-von-anmeldung-und-rollen) festgelegt.

## F-13 – In bestehende Homepage einbinden

### F-13.1 – Konfigurator über die Homepage erreichbar machen

- **Beschreibung:** Kunden können den Konfigurator über die vereinbarte Stelle der bestehenden Firmenhomepage öffnen.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Der vereinbarte Link oder Navigationseintrag öffnet den Konfigurator; dessen Kernabläufe sind über diesen Einstieg erreichbar.

## Offene Fragen nach Anforderungs-ID

Die folgenden Fragen betreffen noch ungeklärte fachliche Details. Bereits im [Solution Design](../Solution-Design.md) oder [README](../../README.md) beschriebene Festlegungen werden nicht erneut erfragt. Vorschläge bleiben bis zu ihrer Bestätigung offen; Zuständigkeitsfragen sind nicht Bestandteil dieser Liste.

- **F-01.2 / F-01.3:** Welche konkreten Optionen und Pflichtauswahlen gibt es je Kategorie? Welche Optionen dürfen mehrfach ausgewählt oder abgewählt werden?
- **F-02.1:** Gibt es Komponenten, die nicht miteinander kombiniert werden dürfen? Wenn ja, welche Kombinationen sind erlaubt oder ausgeschlossen?
- **F-03.1:** Welche Komponenten sollen in der vorgesehenen 2D-Vorschau sichtbar sein, und welche transparenten Bauteilbilder stehen dafür zur Verfügung?
- **F-04.2 / F-10.2:** Welche Währung, Rundungs-, Netto-/Bruttopreis- und Steuerregeln gelten für Privatkunden in Österreich, Deutschland und der Schweiz? Werden Lieferkosten oder weitere Zuschläge einberechnet?
- **F-06.1:** Welche Kontaktdaten sind Pflichtfelder?
- **F-06.4:** Reicht eine Bestätigung auf der Webseite oder soll zusätzlich eine E-Mail versendet werden?
- **F-07.2:** Welche Angaben muss das PDF enthalten?
- **F-08.1 / F-10.1:** Wie wird das Löschen bereits in einer Anfrage verwendeter Optionen behandelt? Der Erhalt historischer Bezeichnungen und Preise ist bereits festgelegt.
- **F-09.4:** Welche Abläufe sollen für Registrierung, Passwortzurücksetzung und Kontolöschung gelten? Was geschieht nach der Kontolöschung mit bestehenden Anfragen und PDFs?
- **F-10.4:** Welche zusätzlichen Detailangaben sollen Admins über Kategorie, Bezeichnung, Preis, Vorschaubild und Aktivstatus aus dem Datenmodellentwurf hinaus pflegen können?
- **F-11.3:** Welche Angaben dürfen Admins an einer Anfrage bearbeiten, und wie wirken sich Änderungen auf die ursprünglichen Angaben und das PDF aus? Welche internen Notizen oder Zuweisungen werden benötigt? Werden die vorgeschlagenen Bearbeitungszustände aus dem Solution Design übernommen, und welche Übergänge sind erlaubt?
- **F-11.5:** Soll die manuelle Übernahme nach AMS-ERP in der Webapp als erledigt markiert werden können?
- **F-13.1:** Welches Produktivhosting, welche Domain bzw. welcher Unterpfad und welcher Navigationseintrag werden für die Einbindung in die bestehende Homepage verwendet?
