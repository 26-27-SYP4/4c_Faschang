# Funktionale Anforderungen

[Dokumentübersicht und Kennzeichnung der Anforderungen](../Anforderungsdokument.md#dokumente-und-kennzeichnung)

Die Anforderungen sind in kleine Teilanforderungen zerlegt. Jede Teilanforderung beschreibt ein einzelnes Verhalten, das später geplant und geprüft werden kann. Die Priorität ist als Muss, Soll oder Kann angegeben. Unbeantwortete Geschäftsfragen sind in der [zentralen Fragensammlung mit Antwortvorschlägen](Antwortvorschlaege.md) nach Anforderungs-ID gesammelt.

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

Für Sprint 2 gelten F-02.1 bis F-02.4. Verwende bis zur Freigabe ausschließlich gekennzeichnete Testregeln. Prüfe jede Teilanforderung im zugehörigen Issue anhand von [UAT-01](Abnahmetests.md#uat-01--konfiguration-auswählen-und-vorschau-abgleichen). Die fachliche Abnahme erfordert bestätigte Regeln oder die Bestätigung, dass keine Einschränkungen gelten.

### F-02.1 – Kombinationsregeln abbilden

- **Beschreibung:** Das Backend bildet Ausschlüsse zwischen Optionen als austauschbare Daten anhand der Options-IDs aus F-01 ab.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Jede Regel hat eine eindeutige ID und verweist auf unterschiedliche, vorhandene Optionen. Fehlerhafte Referenzen werden beim Laden erkannt. Je Regel liegen ein erlaubtes und, falls zutreffend, ein verbotenes Beispiel vor. Ein leerer Regelsatz ist darstellbar.

### F-02.2 – Kombinationsregeln serverseitig anwenden

- **Beschreibung:** Der Konfigurator prüft die Auswahl anhand der vom Unternehmen bestätigten Kombinationsregeln.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Das Backend bewertet die Beispiele aus F-02.1 unabhängig von der Reihenfolge der Auswahl korrekt. Es liefert für jede verletzte Regel genau einen Konflikt mit Regel-ID und allen beteiligten Options-IDs. Bei einer erlaubten Kombination oder leerem Regelsatz ist die Konfliktliste leer.

### F-02.3 – Kombinationsprüfung in den Auswahlablauf integrieren

- **Beschreibung:** Nach Auswahl, Wechsel oder Abwahl gemäß F-01.3 übermittelt das Frontend den aktuellen Stand an die serverseitige Prüfung aus F-02.2.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Die Prüfung funktioniert ohne Anmeldung auch für unvollständige Zwischenstände. Nur die Antwort zur jüngsten Auswahl aktualisiert den Prüfstatus. Bei einem Verbindungsfehler bleibt die Auswahl erhalten und die Prüfung kann wiederholt werden. Eine ausstehende oder fehlgeschlagene Prüfung gilt nicht als erfolgreiche Prüfung.

### F-02.4 – Inkompatible Komponenten kennzeichnen

- **Beschreibung:** Wenn eine Kombination nicht zulässig ist, zeigt der Konfigurator an, welche Auswahl geändert werden muss.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Bei einer ungültigen Kombination erscheint die Meldung „Komponente inkompatibel“. Die Oberfläche markiert jede betroffene Komponente direkt in der Auswahl. Nach einer Änderung passen die Markierungen zu den noch bestehenden Konflikten. Sobald die Kombination gültig ist, verschwinden Meldung und Markierungen.

### F-02.5 – Absenden ungültiger Anfragen verhindern

- **Beschreibung:** Eine Konfiguration, die bestätigten Kombinationsregeln widerspricht, kann nicht als Anfrage abgesendet werden.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Beim Absenden in F-06 prüft das Backend die Auswahl vor der PDF-Erstellung erneut gemäß F-02.2. Jede verbotene Beispielkombination wird auch bei direktem API-Aufruf abgelehnt. Die Anfrage wird weder gespeichert noch übermittelt. Die Auswahl bleibt sichtbar und kann korrigiert werden.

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
- **Akzeptanzkriterien:** In der Preisansicht und vor dem Absenden ist für den Kunden klar erkennbar, dass die Preisangabe unverbindlich ist und kein offizielles Angebot ersetzt. Eine Nennung des intern verwendeten ERP-Systems ist dafür nicht erforderlich.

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

- **Beschreibung:** Das Anfrageformular erfasst die vom Unternehmen festgelegten Kontaktdaten. Für das Absenden gilt [F-09.3](#f-093--konto-für-anfrage-voraussetzen).
- **Priorität:** Muss
- **Akzeptanzkriterien:** Die festgelegten Felder sind im Formular vorhanden und werden mit der Anfrage gespeichert.

### F-06.2 – Eingaben prüfen

- **Beschreibung:** Vor dem Absenden prüft die Webapp, ob alle festgelegten Pflichtfelder ausgefüllt sind. Zusätzliche Formatregeln sind nicht erforderlich.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Fehlende Pflichtangaben verhindern das Absenden. Die Rückmeldung nennt das betroffene Feld verständlich. Es werden keine zusätzlichen, projektspezifischen Formatregeln geprüft.

### F-06.3 – Anfrage absenden und speichern

- **Beschreibung:** Nach erfolgreicher Prüfung und Erstellung der PDF-Konfigurationsübersicht speichert die Webapp die Anfrage zusammen mit Konfiguration, Kontaktdaten und Preisstand.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Eine gültig abgesendete Anfrage wird genau einmal gespeichert, erhält eine eindeutige Kennung und ist für Admin/Vertrieb auffindbar.

### F-06.4 – Ergebnis des Absendevorgangs anzeigen

- **Beschreibung:** Die Webapp informiert den Kunden, ob die Anfrage erfolgreich gespeichert wurde.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Bei Erfolg wird eine eindeutige Bestätigung angezeigt. Bei einem Fehler erklärt die Website, dass die Übermittlung fehlgeschlagen ist und wie der Kunde fortfahren kann. Bei einem PDF-Fehler nennt sie ausdrücklich die fehlgeschlagene PDF-Erstellung und deren Ursache in verständlicher Sprache. Die gewählten Komponenten und Formulareingaben bleiben sichtbar erhalten und können für einen erneuten Absendeversuch verwendet werden.

## F-07 – PDF-Konfigurationsübersicht erzeugen

### F-07.1 – PDF vor der Übermittlung erzeugen

- **Beschreibung:** Beim Absenden erstellt die Webapp zuerst die PDF-Konfigurationsübersicht für die geprüfte Konfiguration.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Jede erfolgreich übermittelte Anfrage hat ein zugehöriges PDF, das geöffnet werden kann. Scheitert die PDF-Erstellung, wird keine Anfrage gespeichert oder an den Vertrieb übermittelt. Die Website zeigt den Fehler gemäß F-06.4 an.

### F-07.2 – Vereinbarte Angaben in das PDF übernehmen

- **Beschreibung:** Das PDF enthält die für Beratung und manuelle Übernahme nach AMS-ERP vereinbarten Angaben.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Jedes später festgelegte Pflichtfeld erscheint im PDF mit demselben Wert wie in der gespeicherten Anfrage.

### F-07.3 – PDF als Konfigurationsübersicht kennzeichnen

- **Beschreibung:** Das PDF wird als Konfigurationsübersicht und nicht als offizielles Angebot ausgegeben.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Das PDF ist für den Kunden eindeutig als unverbindliche Konfigurationsübersicht erkennbar. Es behauptet nicht, ein verbindliches Angebot zu sein. Eine Nennung des intern verwendeten ERP-Systems ist dafür nicht erforderlich.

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

### F-09.4 – Kundenkonto registrieren

- **Beschreibung:** Kunden können ein eigenes Konto registrieren.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Ein neuer Testkunde durchläuft die Registrierung einschließlich der vereinbarten Bestätigungsschritte. Anschließend kann er sich mit den gewählten Zugangsdaten anmelden und seinen eigenen Kundenbereich öffnen.

### F-09.5 – Passwort zurücksetzen

- **Beschreibung:** Ein Kunde kann für sein bestehendes Konto ein vergessenes Passwort zurücksetzen.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Nach Abschluss des vereinbarten Rücksetzablaufs kann sich der Testkunde in einer neuen Sitzung mit dem neuen Passwort am selben Konto anmelden. Ein Anmeldeversuch mit dem bisherigen Passwort wird abgelehnt.

### F-09.6 – Kontolöschung veranlassen

- **Beschreibung:** Ein Kunde kann die Löschung seines eigenen Kontos veranlassen.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Nach Abschluss des vereinbarten Löschablaufs wird eine neue Anmeldung mit dem gelöschten Konto abgelehnt. An einer vorab gespeicherten Testanfrage und ihrem PDF lässt sich der vereinbarte Zustand nach der Löschung überprüfen.

## F-10 – Optionen und Preise administrieren

### F-10.1 – Optionen anlegen und bearbeiten

- **Beschreibung:** Berechtigte Admins können Optionen in der Verwaltung anlegen und deren Beschreibung und Details bearbeiten.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Eine neu angelegte aktive Testoption ist in der vorgesehenen Kategorie auswählbar. Ändert der Admin ihre Beschreibung oder ein freigegebenes Detailfeld, zeigt eine neue Konfiguration den gespeicherten Wert an. Beide Änderungen erfolgen über die Admin-Oberfläche.

### F-10.2 – Preise pflegen

- **Beschreibung:** Berechtigte Admins können den Preis einer Option ohne Codeänderung ändern.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Nach dem Speichern wird der neue Preis bei einer neuen Konfiguration verwendet. Bereits gespeicherte Anfragen bleiben gemäß F-08 nachvollziehbar.

### F-10.3 – Änderungen im Konfigurator verwenden

- **Beschreibung:** Gemeinsames Integrationskriterium für F-10.1, F-10.2 und F-10.5. Der Konfigurator verwendet die aktuell freigegebenen Optionen und Preise.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Nach dem Speichern einer Admin-Änderung zeigt eine neu gestartete Konfiguration den aktualisierten Stand.

### F-10.4 – Detailfelder für Optionen festlegen

- **Beschreibung:** Die genauen Detailangaben, die Admins bei einer Option pflegen können, werden festgelegt.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Nach Festlegung der Feldliste können Admins diese Angaben an einer Option pflegen und im Konfigurator anzeigen.

### F-10.5 – Optionen deaktivieren und löschen

- **Beschreibung:** Berechtigte Admins können Optionen über die Verwaltung aus dem aktiven Katalog nehmen.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Eine deaktivierte Option bleibt in der Verwaltung auffindbar und ist in neuen Konfigurationen nicht mehr auswählbar. Eine bisher ungenutzte Option lässt sich löschen. Für bereits verwendete Optionen gilt die bestätigte Löschregel. In jedem Fall behalten frühere Anfragen und ihre PDFs die ursprüngliche Auswahl und den damaligen Preisstand gemäß F-08.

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
