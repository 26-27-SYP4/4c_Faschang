# Funktionale Anforderungen

**Zugehöriger Arbeitsauftrag:** [#2 – Funktionale Anforderungen ausarbeiten](../Anforderungsdokument.md#arbeitsauftrag-2--funktionale-anforderungen-ausarbeiten)

Die Anforderungen sind in kleine Teilanforderungen zerlegt. Jede Teilanforderung beschreibt ein einzelnes Verhalten, das später geplant und geprüft werden kann. Prioritäten sind Vorschläge. Offene Geschäftsregeln sind als offen gekennzeichnet und werden nicht vorweggenommen.

## F-01 – Auswahlmöglichkeiten konfigurieren

### F-01.1 – Kategorien anzeigen

- **Beschreibung:** Der Konfigurator zeigt die Kategorien Grundkorpus, Seitenwände, Dach und Zubehör.
- **Priorität:** Muss
- **Status:** Fix
- **Akzeptanzkriterien:** Alle vier Kategorien sind im Konfigurator erkennbar. Eine Kategorie ohne verfügbare Optionen wird nicht als auswählbar dargestellt.

### F-01.2 – Verfügbare Optionen je Kategorie anzeigen

- **Beschreibung:** Innerhalb einer Kategorie zeigt der Konfigurator alle dafür freigegebenen Optionen mit verständlicher Bezeichnung.
- **Priorität:** Muss
- **Status:** Nicht fix – der konkrete Optionskatalog fehlt; siehe Frage F-01.2.
- **Akzeptanzkriterien:** Jede aktive Option erscheint genau in ihrer vorgesehenen Kategorie. Archivierte oder deaktivierte Optionen können nicht neu ausgewählt werden.

### F-01.3 – Auswahl ändern

- **Beschreibung:** Der Kunde kann eine Option auswählen, wechseln oder – wo zulässig – abwählen.
- **Priorität:** Muss
- **Status:** Nicht fix – die Auswahlregeln je Kategorie fehlen; siehe Frage F-01.3.
- **Akzeptanzkriterien:** Die Oberfläche zeigt eindeutig, welche Optionen ausgewählt sind. Nach einer Änderung werden alle davon abhängigen Ansichten aktualisiert.

## F-02 – Zulässige Kombinationen prüfen

### F-02.1 – Kombinationsregeln anwenden

- **Beschreibung:** Der Konfigurator prüft die Auswahl anhand der vom Unternehmen bestätigten Kombinationsregeln.
- **Priorität:** Muss
- **Status:** Nicht fix – es liegen noch keine bestätigten Kombinationsregeln vor; siehe Frage F-02.1.
- **Akzeptanzkriterien:** Für jede bestätigte Regel gibt es mindestens eine erlaubte und, falls zutreffend, eine verbotene Beispielkombination. Die Anwendung bewertet diese Beispiele wie in der Regel festgelegt.

### F-02.2 – Ungültige Auswahl erklären

- **Beschreibung:** Wenn eine Kombination nicht zulässig ist, zeigt der Konfigurator an, welche Auswahl geändert werden muss.
- **Priorität:** Soll
- **Status:** Nicht fix – hängt von den Kombinationsregeln ab; siehe Frage F-02.2.
- **Akzeptanzkriterien:** Bei jeder definierten ungültigen Beispielkombination wird eine verständliche Rückmeldung angezeigt; der Kunde kann die betroffene Auswahl ändern.

### F-02.3 – Ungültige Anfrage verhindern

- **Beschreibung:** Eine Konfiguration, die bestätigten Kombinationsregeln widerspricht, kann nicht als Anfrage abgesendet werden.
- **Priorität:** Muss
- **Status:** Nicht fix – hängt von den Kombinationsregeln ab; siehe Frage F-02.3.
- **Akzeptanzkriterien:** Der Absendevorgang wird für jede verbotene Beispielkombination abgelehnt; die Auswahl bleibt sichtbar und kann korrigiert werden.

## F-03 – Visuelle Vorschau anzeigen

### F-03.1 – Vorschau für die aktuelle Auswahl darstellen

- **Beschreibung:** Die Vorschau zeigt die Ofenausführung entsprechend der aktuellen Auswahl.
- **Priorität:** Muss
- **Status:** Nicht fix – verfügbare Vorschau-Assets und darstellbare Komponenten sind ungeklärt; siehe Frage F-03.1.
- **Akzeptanzkriterien:** Für eine vereinbarte Beispielkonfiguration stimmt die angezeigte Vorschau mit den gewählten Komponenten überein.

### F-03.2 – Vorschau nach Änderungen aktualisieren

- **Beschreibung:** Eine Änderung an einer Auswahl aktualisiert die betroffenen Teile der Vorschau.
- **Priorität:** Muss
- **Status:** Fix
- **Akzeptanzkriterien:** Nach jeder Änderung der Beispielauswahl zeigt die Vorschau den neuen Stand und keine zuvor abgewählten Komponenten.

## F-04 – Preis berechnen und anzeigen

### F-04.1 – Preise der gewählten Bestandteile verwenden

- **Beschreibung:** Für die Berechnung werden die aktuell gültigen, im System hinterlegten Preise der gewählten Bestandteile verwendet.
- **Priorität:** Muss
- **Status:** Fix
- **Akzeptanzkriterien:** Für jede Testoption wird der im System hinterlegte Preis in der Berechnung berücksichtigt.

### F-04.2 – Gesamtpreis berechnen

- **Beschreibung:** Der Konfigurator berechnet den Gesamtpreis aus den gewählten Bestandteilen nach den bestätigten Preisregeln.
- **Priorität:** Muss
- **Status:** Nicht fix – Preisregeln sind teilweise offen; siehe Frage F-04.2.
- **Akzeptanzkriterien:** Für freigegebene Beispielkonfigurationen stimmt das Ergebnis mit einer unabhängig vorbereiteten Sollberechnung nach denselben Regeln überein.

### F-04.3 – Preis nach Auswahländerung aktualisieren

- **Beschreibung:** Eine Änderung der Auswahl löst eine neue Preisberechnung aus.
- **Priorität:** Muss
- **Status:** Fix
- **Akzeptanzkriterien:** Nach Hinzufügen, Wechseln oder Entfernen einer preiswirksamen Option entspricht die Anzeige der neu berechneten Summe.

### F-04.4 – Preis als unverbindlich kennzeichnen

- **Beschreibung:** Der angezeigte Konfiguratorpreis wird nicht als offizielles Angebot dargestellt.
- **Priorität:** Muss
- **Status:** Fix
- **Akzeptanzkriterien:** In der Preisansicht und vor dem Absenden ist erkennbar, dass die Preisangabe kein offizielles Angebot ersetzt. Das offizielle Angebot wird in AMS-ERP erstellt.

## F-05 – Konfiguration vor dem Absenden prüfen

### F-05.1 – Zusammenfassung anzeigen

- **Beschreibung:** Vor dem Absenden zeigt die Webapp eine Zusammenfassung aller ausgewählten Komponenten und des berechneten Preises.
- **Priorität:** Muss
- **Status:** Fix
- **Akzeptanzkriterien:** Die Zusammenfassung enthält jede ausgewählte Komponente und denselben Preis wie der Konfigurator.

### F-05.2 – Auswahl aus der Zusammenfassung korrigieren

- **Beschreibung:** Der Kunde kann von der Zusammenfassung zurück zur Konfiguration wechseln und Änderungen vornehmen.
- **Priorität:** Soll
- **Status:** Fix
- **Akzeptanzkriterien:** Nach einer Korrektur werden Vorschau, Zusammenfassung und Preis auf denselben neuen Auswahlstand aktualisiert.

## F-06 – Anfrage erfassen und speichern

### F-06.1 – Kontaktdaten erfassen

- **Beschreibung:** Das Anfrageformular erfasst die vom Unternehmen festgelegten Kontaktdaten.
- **Priorität:** Muss
- **Status:** Nicht fix – die Kontaktdatenfelder und Gastregel fehlen; siehe Frage F-06.1.
- **Akzeptanzkriterien:** Die festgelegten Felder sind im Formular vorhanden und werden mit der Anfrage gespeichert.

### F-06.2 – Eingaben prüfen

- **Beschreibung:** Vor dem Absenden prüft die Webapp Pflichtfelder und deren festgelegtes Format.
- **Priorität:** Muss
- **Status:** Nicht fix – hängt von den festgelegten Pflichtfeldern ab; siehe Frage F-06.2.
- **Akzeptanzkriterien:** Fehlende oder ungültig formatierte Pflichtangaben verhindern das Absenden. Die Rückmeldung nennt das betroffene Feld verständlich.

### F-06.3 – Anfrage absenden und speichern

- **Beschreibung:** Nach erfolgreicher Prüfung speichert die Webapp die Anfrage zusammen mit Konfiguration, Kontaktdaten und Preisstand.
- **Priorität:** Muss
- **Status:** Fix
- **Akzeptanzkriterien:** Eine gültig abgesendete Anfrage wird genau einmal gespeichert, erhält eine eindeutige Kennung und ist für Admin/Vertrieb auffindbar.

### F-06.4 – Ergebnis des Absendevorgangs anzeigen

- **Beschreibung:** Die Webapp informiert den Kunden, ob die Anfrage erfolgreich gespeichert wurde.
- **Priorität:** Soll
- **Status:** Nicht fix – Bestätigungskanal ist offen; siehe Frage F-06.4.
- **Akzeptanzkriterien:** Bei Erfolg wird eine eindeutige Bestätigung angezeigt. Bei einem Fehler wird erklärt, dass die Anfrage nicht erfolgreich übermittelt wurde und welche nächsten Schritte möglich sind.

## F-07 – PDF-Konfigurationsübersicht erzeugen

### F-07.1 – PDF zur gespeicherten Anfrage erzeugen

- **Beschreibung:** Für eine gespeicherte Anfrage erstellt die Webapp eine PDF-Konfigurationsübersicht.
- **Priorität:** Muss
- **Status:** Fix
- **Akzeptanzkriterien:** Nach erfolgreichem Speichern ist der Anfrage eine PDF-Datei zugeordnet, die geöffnet werden kann.

### F-07.2 – Vereinbarte Angaben in das PDF übernehmen

- **Beschreibung:** Das PDF enthält die für Beratung und manuelle Übernahme nach AMS-ERP vereinbarten Angaben.
- **Priorität:** Muss
- **Status:** Nicht fix – die PDF-Feldliste und Downloadregel fehlen; siehe Frage F-07.2.
- **Akzeptanzkriterien:** Jedes später festgelegte Pflichtfeld erscheint im PDF mit demselben Wert wie in der gespeicherten Anfrage.

### F-07.3 – PDF als Konfigurationsübersicht kennzeichnen

- **Beschreibung:** Das PDF wird als Konfigurationsübersicht und nicht als offizielles Angebot ausgegeben.
- **Priorität:** Muss
- **Status:** Fix
- **Akzeptanzkriterien:** Das PDF ist eindeutig als Konfigurationsübersicht erkennbar. Es behauptet nicht, ein verbindliches Angebot zu sein. Das offizielle Angebot wird anschließend in AMS-ERP erstellt.

## F-08 – Historische Anfragewerte erhalten

### F-08.1 – Konfiguration zum Absendezeitpunkt speichern

- **Beschreibung:** Eine gespeicherte Anfrage behält die zum Absendezeitpunkt ausgewählten Komponenten, auch wenn Optionen später geändert oder deaktiviert werden.
- **Priorität:** Muss
- **Status:** Nicht fix – historische Konfigurationsstände sind im Product Goal nicht festgelegt; siehe Frage F-08.1.
- **Akzeptanzkriterien:** Nach einer Änderung oder Deaktivierung einer Option zeigt eine ältere Anfrage weiterhin die ursprünglich gespeicherte Komponentenauswahl.

### F-08.2 – Preisstand zum Absendezeitpunkt speichern

- **Beschreibung:** Eine gespeicherte Anfrage behält die zum Absendezeitpunkt verwendeten Preiswerte und das berechnete Ergebnis.
- **Priorität:** Muss
- **Status:** Nicht fix – historische Preisstände sind im Product Goal nicht festgelegt; siehe Frage F-08.2.
- **Akzeptanzkriterien:** Nach einer Preisänderung zeigt eine ältere Anfrage weiterhin ihre ursprünglichen Preiswerte; eine neue Anfrage verwendet die aktualisierten Preise.

## F-09 – Kundenkonto und eigene Anfragen

### F-09.1 – Eigene Anfragen auflisten

- **Beschreibung:** Ein angemeldeter Kunde kann seine gespeicherten Anfragen in einer Übersicht sehen.
- **Priorität:** Soll
- **Status:** Fix
- **Akzeptanzkriterien:** Die Übersicht zeigt nur Anfragen an, die dem angemeldeten Kundenkonto zugeordnet sind.

### F-09.2 – Eigene Anfrage öffnen

- **Beschreibung:** Ein Kunde kann die Details einer eigenen Anfrage ansehen.
- **Priorität:** Soll
- **Status:** Nicht fix – der PDF-Zugriff im Kundenkonto ist ungeklärt; siehe Frage F-09.2.
- **Akzeptanzkriterien:** Die Detailansicht zeigt die gespeicherte Konfiguration und den gespeicherten Preisstand dieser Anfrage.

### F-09.3 – Konto für Anfrage festlegen

- **Beschreibung:** Der Anfrageablauf berücksichtigt die vom Team festgelegte Regel für angemeldete Kunden und Gäste.
- **Priorität:** Muss
- **Status:** Nicht fix – Konto- und Gastablauf ist nicht festgelegt; siehe Frage F-09.3.
- **Akzeptanzkriterien:** Nach Festlegung der Regel kann eine Anfrage nur in den ausdrücklich erlaubten Konto-Szenarien abgesendet werden.

## F-10 – Optionen und Preise administrieren

### F-10.1 – Optionen pflegen

- **Beschreibung:** Berechtigte Admins können Konfigurationsoptionen ohne Codeänderung anlegen, bearbeiten, aktivieren und deaktivieren.
- **Priorität:** Muss
- **Status:** Nicht fix – Verwaltungsfelder und Archivierungsregeln fehlen; siehe Frage F-10.1.
- **Akzeptanzkriterien:** Eine gespeicherte Änderung ist in der Admin-Ansicht sichtbar. Deaktivierte Optionen stehen für neue Konfigurationen nicht mehr zur Auswahl.

### F-10.2 – Preise pflegen

- **Beschreibung:** Berechtigte Admins können den Preis einer Option ohne Codeänderung ändern.
- **Priorität:** Muss
- **Status:** Nicht fix – Länder-, Währungs- und Steuerregeln fehlen; siehe Frage F-10.2.
- **Akzeptanzkriterien:** Nach dem Speichern wird der neue Preis bei einer neuen Konfiguration verwendet. Bereits gespeicherte Anfragen bleiben gemäß F-08 nachvollziehbar.

### F-10.3 – Änderungen im Konfigurator verwenden

- **Beschreibung:** Der Konfigurator verwendet die aktuell freigegebenen Optionen und Preise.
- **Priorität:** Muss
- **Status:** Fix
- **Akzeptanzkriterien:** Nach dem Speichern einer Admin-Änderung zeigt eine neu gestartete Konfiguration den aktualisierten Stand.

## F-11 – Anfragen administrieren und manuell an AMS-ERP übergeben

### F-11.1 – Anfragenübersicht anzeigen

- **Beschreibung:** Admin/Vertrieb kann alle eingegangenen Anfragen in einer Verwaltungsansicht sehen.
- **Priorität:** Muss
- **Status:** Fix
- **Akzeptanzkriterien:** Eine gespeicherte Testanfrage erscheint mit Kennung und den gespeicherten Angaben in der Übersicht.

### F-11.2 – Anfrage im Detail öffnen

- **Beschreibung:** Admin/Vertrieb kann die vollständigen gespeicherten Angaben einer Anfrage öffnen.
- **Priorität:** Muss
- **Status:** Fix
- **Akzeptanzkriterien:** Die Detailansicht enthält Konfiguration, Kontaktdaten und den Preisstand, die mit der Anfrage gespeichert wurden.

### F-11.3 – Anfrage im vereinbarten Umfang bearbeiten

- **Beschreibung:** Admin/Vertrieb kann eine Anfrage im vom Unternehmen festgelegten Umfang bearbeiten.
- **Priorität:** Soll
- **Status:** Nicht fix – der Bearbeitungsumfang ist ungeklärt; siehe Frage F-11.3.
- **Akzeptanzkriterien:** Nach Festlegung der erlaubten Änderungen können diese gespeichert und anschließend in der Anfrageansicht wiedergefunden werden.

### F-11.4 – Manuelle ERP-Übergabe unterstützen

- **Beschreibung:** Die Anfrage und PDF-Konfigurationsübersicht stellen die vereinbarten Angaben für die manuelle Übernahme nach AMS-ERP bereit.
- **Priorität:** Muss
- **Status:** Nicht fix – eine Markierung für die ERP-Übergabe ist ungeklärt; siehe Frage F-11.4.
- **Akzeptanzkriterien:** Admin/Vertrieb kann die vereinbarten Angaben aus der Anfrage bzw. PDF ablesen und manuell in AMS-ERP übertragen. Die Webapp erstellt kein offizielles Angebot und führt keine automatische ERP-Übertragung durch.

## F-12 – Rollen und Berechtigungen durchsetzen

### F-12.1 – Verwaltungsfunktionen auf Admin/Vertrieb beschränken

- **Beschreibung:** Nur Konten mit Admin-/Vertriebsrolle können Optionen, Preise und alle Anfragen verwalten.
- **Priorität:** Muss
- **Status:** Fix
- **Akzeptanzkriterien:** Ein Kundenkonto kann keine Verwaltungsfunktion ausführen. Ein Konto mit Admin-/Vertriebsrolle kann die vorgesehenen Verwaltungsfunktionen verwenden.
- **Abgrenzung:** Die technische Prüfung der Sicherheit ist in [Q-04](Qualitaetsanforderungen.md#q-04--schutz-von-anmeldung-und-rollen) festgelegt.

## F-13 – In bestehende Homepage einbinden

### F-13.1 – Konfigurator über die Homepage erreichbar machen

- **Beschreibung:** Kunden können den Konfigurator über die vereinbarte Stelle der bestehenden Firmenhomepage öffnen.
- **Priorität:** Soll
- **Status:** Nicht fix – die technische Einbindung ist noch nicht festgelegt; siehe Frage F-13.1.
- **Akzeptanzkriterien:** Der vereinbarte Link oder Navigationseintrag öffnet den Konfigurator; dessen Kernabläufe sind über diesen Einstieg erreichbar.

## Offene Fragen nach Anforderungs-ID

Die folgenden Fragen müssen geklärt werden, bevor die jeweils betroffenen Anforderungen als **Fix** gelten. Wenn eine Antwort für die nächste Bearbeitung nötig ist, wird sie im Chat erfragt.

- **F-01.2:** Welche Optionen gibt es in jeder Kategorie, und welche Angaben sollen zu jeder Option gespeichert werden? 
- **F-01.3:** Muss pro Kategorie genau eine, mindestens eine oder dürfen mehrere Optionen ausgewählt werden? Welche Auswahl darf abgewählt werden? Wir machen intern eine bool variable mit pflichtfach oder nicht
- **F-02.1:** Gibt es Komponenten, die nicht miteinander kombiniert werden dürfen? Wenn ja, welche Kombinationen sind erlaubt oder ausgeschlossen?
- **F-02.2:** Welche Erklärung soll erscheinen, wenn eine Kombination ungültig ist, insbesondere wenn mehrere Änderungen möglich wären? so etwas wie "Kmponente Inkompatibel"
- **F-02.3:** Soll eine ungültige Konfiguration immer das Absenden blockieren? ja
- **F-03.1:** Welche Komponenten sollen in der Vorschau sichtbar sein, und welche Bilder oder 3D-Modelle stehen dafür zur Verfügung? 
- **F-04.2:** Welche Währung, Rundungs-, Steuer- und Länderregeln gelten? Werden Lieferkosten oder weitere Zuschläge einberechnet?
- **F-06.1:** Welche Kontaktdaten sind Pflichtfelder? Dürfen Gäste ohne Konto eine Anfrage absenden? noch nicht geklärt, Gäste ohne Konto keine Anfragen
- **F-06.2:** Welche Formatregeln sollen für die einzelnen Eingabefelder gelten? unwichtig
- **F-06.4:** Reicht eine Bestätigung auf der Webseite oder soll zusätzlich eine E-Mail versendet werden?
- **F-07.2:** Welche Angaben muss das PDF enthalten? Soll der Kunde es selbst herunterladen können?
- **F-08.1:** Muss die Anfrage die ursprüngliche Komponentenauswahl behalten, auch wenn Optionen später geändert oder deaktiviert werden?
- **F-08.2:** Muss die Anfrage die ursprünglichen Preise speichern? Ist der gespeicherte Preis nur eine Momentaufnahme oder hat er weitere Bedeutung?
- **F-09.2:** Soll das PDF im Kundenkonto abrufbar sein? ja
- **F-09.3:** Ist ein Kundenkonto zum Absenden verpflichtend? Welche Abläufe für Registrierung, Passwortzurücksetzung und Kontolöschung werden benötigt? ist verpflichtend
- **F-10.1:** Welche Felder können Admins bei Optionen pflegen? Dürfen Optionen gelöscht werden oder nur deaktiviert/archiviert? wird noch genauer gesagt, deaktivieren und löschen + details ändern/beschreibungen ändern + preise ändern
- **F-10.2:** Welche Preisfelder sind nötig, insbesondere für Länder, Währungen und Steuerbehandlung?
- **F-11.3:** Welche Angaben dürfen Admins bearbeiten? Welche Statuswerte, internen Notizen oder Zuweisungen werden benötigt? siehe Frage F-10.1
- **F-11.4:** Soll die manuelle Übernahme nach AMS-ERP in der Webapp als erledigt markiert werden können?
- **F-13.1:** Wo und wie soll der Konfigurator in die bestehende Homepage eingebunden werden (Hosting, Domain/Unterpfad und Navigation)?
