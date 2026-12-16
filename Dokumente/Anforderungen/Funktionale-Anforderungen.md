# Funktionale Anforderungen

[Dokumentübersicht und Kennzeichnung der Anforderungen](../Anforderungsdokument.md#dokumente-und-kennzeichnung)

Die Anforderungen sind in kleine Teilanforderungen zerlegt. Jede Teilanforderung beschreibt ein einzelnes Verhalten, das später geplant und geprüft werden kann. Die Priorität ist als Muss, Soll oder Kann angegeben. Unbeantwortete Geschäftsfragen sind in der [zentralen Fragensammlung](Fragen.md) nach Team und Kunde gesammelt.

## F-01 – Auswahlmöglichkeiten konfigurieren

**Umsetzung und Prüfung (UAT-01, TECH-02).** Der Katalog liefert Kategorien, aktive Optionen und Auswahlvorgaben. Auch Besucher können ohne Anmeldung konfigurieren. Ein Angular-Service verwaltet die Auswahl über Signals anhand stabiler Options-IDs. Abhängige Ansichten lesen denselben Stand. Für [S2-01 bis S2-04](../Sprint-2.md) gelten die dortigen Testdaten. Die endgültige Pflicht- und Mehrfachauswahl je Kategorie setzt eine Freigabe voraus.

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

Für [Sprint 2](../Sprint-2.md) gelten F-02.1 bis F-02.4. Verwende für die Demo ausschließlich die gekennzeichneten Testregeln gemäß [Sprint-2-API](../Solution-Design.md#sprint-2-api). Produktiv gelten nur fachlich bestätigte Einschränkungen. Bestehen keine, ist keine dauerhafte Regelverwaltung erforderlich. Prüfe jede Teilanforderung im zugehörigen Issue anhand von [UAT-01](Abnahmetests.md#uat-01--konfiguration-auswählen-und-vorschau-abgleichen). Die fachliche Abnahme erfordert bestätigte Regeln oder die Bestätigung, dass keine Einschränkungen gelten.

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

**Umsetzung und Prüfung (UAT-01, UAT-09).** Die Vorschau liest die Auswahl aus F-01.3. Kombiniere die transparenten 2D-Bildschichten in fester Perspektive. Ordne jeder darzustellenden Variante über ihre ID die zugehörige Ebene zu. Prüfe Wechsel und Abwahl mit unterscheidbaren Testbildern. Für die optische Abnahme sind freigegebene Bilder und Referenzansichten nötig.

### F-03.1 – Vorschau für die aktuelle Auswahl darstellen

- **Beschreibung:** Die Vorschau zeigt die Ofenausführung entsprechend der aktuellen Auswahl.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Für eine vereinbarte Beispielkonfiguration stimmt die angezeigte Vorschau mit den gewählten Komponenten überein.

### F-03.2 – Vorschau nach Änderungen aktualisieren

- **Beschreibung:** Eine Änderung an einer Auswahl aktualisiert die betroffenen Teile der Vorschau.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Nach jeder Änderung der Beispielauswahl zeigt die Vorschau den neuen Stand und keine zuvor abgewählten Komponenten.

## F-04 – Preis berechnen und anzeigen

**Umsetzung und Prüfung (UAT-02, UAT-09).** Das Backend ermittelt Preise anhand der Options-IDs aus F-01 und der Preisdaten aus F-10.2. Berücksichtige Privatkunden in Österreich, Deutschland und der Schweiz. Verwende bis zur Freigabe der länderspezifischen Berechnungsregeln isolierte Testpreise mit unabhängig berechneten Sollwerten. Leite daraus keine produktiven Steuer-, Rundungs- oder Lieferkostenregeln ab. Die Preisverwaltung gehört zu F-10.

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

**Umsetzung und Prüfung (UAT-02).** Lies für F-05.1 die Auswahl aus F-01.3 und das dazugehörige Ergebnis aus F-04. Berechne keinen zweiten Preis in der Zusammenfassung. Prüfe bei F-05.2 zusätzlich die Vorschau aus F-03. Der Wechsel zurück zur Auswahl löst keine Anfrage aus.

### F-05.1 – Zusammenfassung anzeigen

- **Beschreibung:** Vor dem Absenden zeigt die Webapp eine Zusammenfassung aller ausgewählten Komponenten und des berechneten Preises.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Die Zusammenfassung enthält jede ausgewählte Komponente und denselben Preis wie der Konfigurator.

### F-05.2 – Auswahl aus der Zusammenfassung korrigieren

- **Beschreibung:** Der Kunde kann von der Zusammenfassung zurück zur Konfiguration wechseln und Änderungen vornehmen.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Nach einer Korrektur werden Vorschau, Zusammenfassung und Preis auf denselben neuen Auswahlstand aktualisiert.

## F-06 – Anfrage erfassen und speichern

**Umsetzung und Prüfung (UAT-03, für Kombinationen UAT-01).** Verwende bis zur Freigabe der Kontaktfelder ein Testformular mit einem Pflichtfeld und einem optionalen Feld. Prüfe serverseitig Anmeldung (F-09.3), Pflichtangaben, Verfügbarkeit, Kombinationen (F-02.5) und Preis (F-04). Übergib denselben geprüften Stand an F-07 und nach erfolgreicher PDF-Erstellung an F-08. Teste PDF-Fehler und erneutes Absenden gemeinsam. Beachte bei zwischenzeitlichen Preisänderungen [Solution Design, Abschnitt 4.1](../Solution-Design.md#41-ofen-konfigurieren-und-anfrage-senden).

### F-06.1 – Kontaktdaten erfassen

- **Beschreibung:** Das Anfrageformular erfasst die vom Unternehmen festgelegten Kontaktdaten. Für das Absenden gilt [F-09.3](#f-093--konto-für-anfrage-voraussetzen).
- **Priorität:** Muss
- **Akzeptanzkriterien:** Die festgelegten Felder sind im Formular vorhanden und werden mit der Anfrage gespeichert.

### F-06.2 – Eingaben prüfen

- **Beschreibung:** Beim Absenden prüft das Backend die Pflichtfelder und berechnet den aktuellen Preis unabhängig vom übermittelten Browserwert. Zusätzliche Formatregeln sind nicht erforderlich.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Fehlende Pflichtangaben verhindern das Absenden. Die Rückmeldung nennt das betroffene Feld verständlich. Hat sich der Preis seit der Zusammenfassung geändert, zeigt die Webapp den neuen Gesamtpreis vor der endgültigen Bestätigung erneut an. Erst nach Bestätigung dieses Preisstands folgen PDF-Erstellung und Speicherung.

### F-06.3 – Anfrage absenden und speichern

- **Beschreibung:** Nach erfolgreicher Prüfung und Erstellung der PDF-Konfigurationsübersicht speichert die Webapp die Anfrage zusammen mit Konfiguration, Kontaktdaten und Preisstand.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Die Webapp speichert die gültige Anfrage mit eindeutiger Kennung, Positionen und Zuordnung zum abrufbaren PDF genau einmal in einem gemeinsamen Vorgang. Danach finden der anfragende Kunde und Admin/Vertrieb die Anfrage samt PDF in ihren jeweiligen Ansichten.

### F-06.4 – Ergebnis des Absendevorgangs anzeigen

- **Beschreibung:** Die Webapp informiert den Kunden, ob die Anfrage erfolgreich gespeichert wurde.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Bei Erfolg wird eine eindeutige Bestätigung angezeigt. Bei einem Fehler erklärt die Website, dass die Übermittlung fehlgeschlagen ist und wie der Kunde fortfahren kann. Bei einem PDF-Fehler nennt sie ausdrücklich die fehlgeschlagene PDF-Erstellung und deren Ursache in verständlicher Sprache. Die gewählten Komponenten und Formulareingaben bleiben sichtbar erhalten und können für einen erneuten Absendeversuch verwendet werden.

### F-06.5 – Eingang einer Anfrage per E-Mail bestätigen

- **Beschreibung:** Nach erfolgreicher Speicherung gemäß F-06.3 sendet das Backend über Brevo eine Eingangsbestätigung an die E-Mail-Adresse des anfragenden Kunden. Absender ist `faschang@backöfen.at`.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Erst nach erfolgreicher PDF-Erstellung und Speicherung wird der Versand ausgelöst. Bei vorherigem Abbruch erfolgt kein Versand. Ein Versandfehler verändert die gespeicherte Anfrage nicht und führt nicht zu einer zweiten Anfrage. Die Website unterscheidet erfolgreiche Speicherung von fehlgeschlagenem oder unbestätigtem E-Mail-Versand. Wiederholtes Absenden erzeugt keinen weiteren Versand für denselben erfolgreichen Absendevorgang. Ein Timeout darf nicht als sichere Nichtzustellung behandelt werden. Inhalt, Anzeigename und PDF-Anhang sind noch abzustimmen. Prüfung gemäß UAT-15.

### F-06.6 – Brevo-Versand einrichten

- **Beschreibung:** Für F-06.5 und F-06.7 werden ein Brevo-Konto, ein freigegebener Absender und die Backend-Konfiguration bereitgestellt.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Der Kontozugang ist für die Übergabe an Faschang dokumentiert, ohne Zugangsdaten im Repository abzulegen. `faschang@backöfen.at` und die zugehörige Domain sind gemäß Brevo-Vorgaben verifiziert. Ein API-Schlüssel ist erzeugt und ausschließlich im Backend verfügbar, lokal über .NET User Secrets und gehostet über Railway-Variablen. Ein Versand an ein kontrolliertes Testpostfach ist nachgewiesen. Fehlende oder ungültige Konfiguration wird als Versandfehler behandelt. Die Einrichtung ist vor echtem Versand erforderlich und gehört zur Umsetzung dieser Anforderung. Prüfung gemäß TECH-06.

### F-06.7 – Alle Admins über neue PDFs benachrichtigen

- **Beschreibung:** Nach jeder erfolgreichen Erstellung und dauerhaften Speicherung eines neuen PDF-Dokuments gemäß F-07.4 sendet das Backend über Brevo von `faschang@backöfen.at` eine Benachrichtigung an alle Benutzerkonten mit Adminrolle.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Bei der Speicherung der neuen Dokument-ID wird die Empfängermenge aus allen Konten mit Adminrolle ermittelt und ein Versandauftrag je Admin angelegt. Vor der Übergabe an Brevo wird die Adminrolle erneut geprüft. Für jede neue Dokument-ID wird pro Admin genau ein Auftrag ausgelöst. Die Mail nennt die zugehörige Anfrage und verlinkt auf die geschützte Admin-Detailansicht. Ein Öffnen oder Herunterladen desselben PDFs löst keinen Versand aus. Bei fehlgeschlagener Erstellung oder Speicherung erfolgt keine Benachrichtigung. Ein Fehler bei einem Empfänger verhindert die Benachrichtigung der übrigen Admins nicht. Anfrage und gespeichertes PDF bleiben bei Versandfehlern erhalten. Fehlende Empfängeradressen und unklare Versandresultate werden protokolliert. Es gelten die Konfiguration aus F-06.6 und die Versandfehlerregeln aus dem Solution Design. Prüfung gemäß UAT-16.

**Abhängigkeiten und Abgrenzung für F-06.5 bis F-06.7.** F-06.3 und F-07.4 müssen Speicherung und PDF bereitstellen. F-09 liefert das anfragende Kundenkonto, F-12 die Adminrollen. Die Versandschnittstelle bleibt im Backend. [Solution Design, Abschnitt 4.6](../Solution-Design.md#46-verbindlicher-ablauf-für-speicherung-und-versand) legt Transaktion, Eindeutigkeit, Zustände und Fehlerbehandlung fest. Ein offener Mailauftrag nach Neustart muss erhalten bleiben. Eine Annahme durch Brevo wird von einer Postfachzustellung unterschieden. Kundenbestätigung und Adminbenachrichtigung sind getrennte Aufträge. Eine spätere PDF-Version löst nur die neue Adminbenachrichtigung aus. E-Mails für Passwortreset oder Registrierung werden durch diese Anforderungen nicht zusätzlich festgelegt.

## F-07 – PDF-Konfigurationsübersicht erzeugen

**Umsetzung und Prüfung (UAT-03, UAT-06).** Der PDF-Generator erhält die geprüften Anfragewerte aus F-06 und liefert ein lesbares PDF oder einen Fehler an den Absendeablauf zurück. Er versendet selbst keine Anfrage. Teste den Generator unabhängig mit Beispieldaten. Die vollständige Feldabnahme setzt die abgestimmte Feldliste für F-11.4 voraus.

### F-07.1 – PDF vor der Übermittlung erzeugen

- **Beschreibung:** Beim Absenden erstellt die Webapp zuerst die PDF-Konfigurationsübersicht für die geprüfte Konfiguration.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Jede erfolgreich übermittelte Anfrage hat ein zugehöriges PDF, das geöffnet werden kann. Scheitert die PDF-Erstellung, wird keine Anfrage gespeichert oder an den Vertrieb übermittelt. Die Website zeigt den Fehler gemäß F-06.4 an.

### F-07.2 – Vereinbarte Angaben in das PDF übernehmen

- **Beschreibung:** Das PDF enthält die für Beratung und manuelle Übernahme nach AMS-ERP vereinbarten Angaben.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Das PDF enthält die vollständige Auswahl und den bestätigten Preisstand der Anfrage. Kontaktdaten und weitere für die ERP-Übergabe vereinbarte Pflichtfelder stimmen mit den gespeicherten Werten überein. Die genaue Feldliste ist mit Faschang abzustimmen.

### F-07.3 – PDF als Konfigurationsübersicht kennzeichnen

- **Beschreibung:** Das PDF wird als Konfigurationsübersicht und nicht als offizielles Angebot ausgegeben.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Das PDF ist für den Kunden eindeutig als unverbindliche Konfigurationsübersicht erkennbar. Es behauptet nicht, ein verbindliches Angebot zu sein. Eine Nennung des intern verwendeten ERP-Systems ist dafür nicht erforderlich.

### F-07.4 – PDF-Dokumente dauerhaft speichern

- **Beschreibung:** Die Webapp speichert die erzeugte PDF-Datei mit Dokument-ID, Anfragezuordnung, Erstellungszeitpunkt und Version dauerhaft. Admins können das gespeicherte Dokument in der Adminansicht öffnen.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Nach Neuladen, Neustart und Deployment ist dieselbe gespeicherte PDF-Datei weiterhin abrufbar. Ein Abruf erzeugt kein neues PDF. Neue Versionen erhalten neue Dokument-IDs, bisherige Dateien werden nicht überschrieben. Das Backend prüft vor jedem Abruf die Berechtigung gemäß F-09 und F-12. Admins können die Dokumente einer Anfrage in F-11.2 öffnen. Die Dateien werden in Sicherung und Wiederherstellung gemäß Q-07 einbezogen. Für jedes neue gespeicherte Dokument gilt F-06.7. Aufbewahrung und Löschung bleiben gemäß Q-08 abzustimmen.

## F-08 – Historische Anfragewerte erhalten

**Umsetzung und Prüfung (UAT-05).** Übernimm bei F-06.3 die damaligen Bezeichnungen, ausgewählten Varianten, Preiswerte und das Ergebnis aus F-04. F-09 und F-11 lesen diesen Stand unabhängig vom aktuellen Katalog. Vergleiche Altanfrage und PDF vor und nach einer Änderung aus F-10. Aufbewahrungsfristen richten sich nach Q-08.

### F-08.1 – Konfiguration zum Absendezeitpunkt speichern

- **Beschreibung:** Eine gespeicherte Anfrage behält die zum Absendezeitpunkt ausgewählten Komponenten, auch wenn Optionen später geändert oder deaktiviert werden.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Nach einer Änderung oder Deaktivierung einer Option zeigen eine ältere Anfrage und ihr PDF weiterhin die ursprüngliche Auswahl mit den damaligen Bezeichnungen.

### F-08.2 – Preisstand zum Absendezeitpunkt speichern

- **Beschreibung:** Eine gespeicherte Anfrage behält die zum Absendezeitpunkt verwendeten Preiswerte und das berechnete Ergebnis.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Nach einer Preisänderung zeigen eine ältere Anfrage und ihr PDF weiterhin den ursprünglichen Preisstand. Eine neue Anfrage verwendet die aktualisierten Preise.

## F-09 – Kundenkonto und eigene Anfragen

**Umsetzung und Prüfung.** Prüfe F-09.3 mit einem Testkonto und einem Gast (UAT-03). Verwende für F-09.1 und F-09.2 zwei Konten mit je einer Anfrage aus F-06 einschließlich PDF. Prüfe die Zuordnung auch beim direkten Abruf über die API (UAT-04). Teste F-09.4 bis F-09.6 getrennt nach UAT-10. Bis zur Freigabe der Kontoabläufe und der Regeln aus Q-08 keine automatische Löschung von Anfragen oder PDFs ableiten. Für die Anmeldung gelten Q-04, TECH-01 und TECH-05.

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

**Umsetzung und Prüfung (UAT-05, UAT-11).** Schütze jede Verwaltungsaktion gemäß F-12.1. Prüfe das Ergebnis in einer neuen Auswahl (F-01) bzw. Berechnung (F-04) und die unveränderten historischen Werte (F-08). Bearbeite F-10.3 zusammen mit der jeweiligen Änderung. Bis zur Klärung der Löschregel für bereits verwendete Optionen nur die Deaktivierung dieser Optionen umsetzen.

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

- **Beschreibung:** Das Datenmodell sieht je Options-ID Kategorie, Bezeichnung, Preis, Vorschaubild und Aktivstatus vor. Nur zusätzliche Detailfelder sind noch abzustimmen.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Admins können die vorgesehenen Optionsangaben über die Verwaltung pflegen. Die entsprechenden Werte erscheinen gemäß F-10.3 in neuen Konfigurationen. Für zusätzliche Felder gilt dies nach Freigabe der Feldliste.

### F-10.5 – Optionen deaktivieren und löschen

- **Beschreibung:** Berechtigte Admins können Optionen über die Verwaltung aus dem aktiven Katalog nehmen.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Eine deaktivierte Option bleibt in der Verwaltung auffindbar und ist in neuen Konfigurationen nicht mehr auswählbar. Eine bisher ungenutzte Option lässt sich löschen. Für bereits verwendete Optionen gilt die bestätigte Löschregel. In jedem Fall behalten frühere Anfragen und ihre PDFs die ursprüngliche Auswahl und den damaligen Preisstand gemäß F-08.

## F-11 – Anfragen administrieren und manuell an AMS-ERP übergeben

**Umsetzung und Prüfung (UAT-06, UAT-11).** Verwende eine gespeicherte Anfrage aus F-06 mit PDF aus F-07 und historischem Stand aus F-08. Beschränke den Zugriff gemäß F-12.1. Liste und Detailansicht können unabhängig von den offenen Bearbeitungsrechten umgesetzt werden. Für F-11.3 sind die bearbeitbaren Felder, Statuswerte und Übergänge noch festzulegen. Die manuelle Markierung nach F-11.5 ist davon unabhängig.

### F-11.1 – Anfragenübersicht anzeigen

- **Beschreibung:** Admin/Vertrieb kann alle eingegangenen Anfragen in einer Verwaltungsansicht sehen.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Eine gespeicherte Testanfrage erscheint mit Kennung und den gespeicherten Angaben in der Übersicht.

### F-11.2 – Anfrage im Detail öffnen

- **Beschreibung:** Admin/Vertrieb kann die vollständigen gespeicherten Angaben einer Anfrage öffnen.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Die Detailansicht enthält Konfiguration, Kontaktdaten und den Preisstand, die mit der Anfrage gespeichert wurden. Alle gespeicherten PDF-Versionen werden mit Dokument-ID, Version und Erstellungszeitpunkt angezeigt und lassen sich gemäß F-07.4 öffnen.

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
- **Akzeptanzkriterien:** Admin/Vertrieb markiert eine Anfrage nach manueller Übernahme in AMS-ERP. Nach erneutem Öffnen ist die gespeicherte Markierung sichtbar. Es findet kein automatischer Statusabgleich mit AMS-ERP statt.

## F-12 – Rollen und Berechtigungen durchsetzen

**Umsetzung und Prüfung (UAT-11, TECH-05).** Prüfe die Rolle des angemeldeten Kontos im Backend bei jedem Verwaltungszugriff aus F-10 und F-11. Teste dieselbe Aktion als Gast, Kunde und Admin/Vertrieb auch direkt über die API. Vergleiche nach abgewiesenen Schreibversuchen den Datenstand. Die Prüfung eigener Kundenanfragen gehört zu F-09.

### F-12.1 – Verwaltungsfunktionen auf Admin/Vertrieb beschränken

- **Beschreibung:** Nur Konten mit Admin-/Vertriebsrolle können Optionen, Preise und alle Anfragen verwalten.
- **Priorität:** Muss
- **Akzeptanzkriterien:** Ein Kundenkonto kann keine Verwaltungsfunktion ausführen. Ein Konto mit Admin-/Vertriebsrolle kann die vorgesehenen Verwaltungsfunktionen verwenden.
- **Abgrenzung:** Die technische Prüfung der Sicherheit ist in [Q-04](Qualitaetsanforderungen.md#q-04--schutz-von-anmeldung-und-rollen) festgelegt.

## F-13 – In bestehende Homepage einbinden

**Umsetzung und Prüfung (UAT-13).** Prüfe den Einstieg in F-01 ohne Anmeldung. Bis zur Freigabe von Position und Zieladresse kann eine Testseite auf die Testumgebung verweisen. Die Abnahme erfolgt über die tatsächliche Firmenhomepage. Die Einbindung umfasst keinen Umbau der Homepage.

### F-13.1 – Konfigurator über die Homepage erreichbar machen

- **Beschreibung:** Kunden können den Konfigurator über die vereinbarte Stelle der bestehenden Firmenhomepage öffnen.
- **Priorität:** Soll
- **Akzeptanzkriterien:** Der vereinbarte Link oder Navigationseintrag öffnet den Konfigurator; dessen Kernabläufe sind über diesen Einstieg erreichbar.
