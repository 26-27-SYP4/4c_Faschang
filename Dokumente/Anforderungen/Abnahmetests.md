# Geplante Nutzerabnahmetests und technische Abnahmenachweise

**Zugehöriger Arbeitsauftrag:** [#4 – Abnahmetests planen](../Anforderungsdokument.md#arbeitsauftrag-4--abnahmetests-planen)

Alle folgenden Tests sind **geplant und noch nicht ausgeführt**. Sie beschreiben, wie die Abnahme durchgeführt und woran das Ergebnis erkannt wird. Vor dem Test müssen die jeweils genannten fachlichen Regeln und Testdaten bereitgestellt sein. Wo Entscheidungen noch offen sind, ist der betreffende Test bis zu ihrer Klärung nur teilweise oder nicht ausführbar. Ausschließlich künstliche Beispieldaten verwenden.

## Grundlagen und Abgrenzung

- [Product Goal](../Product-Goal.md): Produktumfang, manueller AMS-ERP-Ablauf und Ziele der Abnahme.
- [Funktionale Anforderungen](Funktionale-Anforderungen.md): zu prüfendes Verhalten und Akzeptanzkriterien nach F-ID.
- [Qualitätsanforderungen](Qualitaetsanforderungen.md): Prüfmethoden nach Q-ID sowie noch offene Messwerte und Bedingungen.
- [Anforderungsdokument](../Anforderungsdokument.md): Arbeitsauftrag und Dokumentstruktur.
- [Solution Design](../Solution-Design.md): technische Grundlage. Für diesen Testplan wurden die ausgefüllten Festlegungen auf [main](https://github.com/26-27-SYP4/4c_Faschang/blob/main/Dokumente/Solution-Design.md) herangezogen; den konkret verwendeten Stand bei der Durchführung protokollieren.

Die Priorität und der Bestätigungsstand einer Anforderung werden aus dem jeweiligen Anforderungsdokument übernommen. Eine geplante Prüfung macht einen Vorschlag nicht verbindlich. Kunden sind gemäß Product Goal Privatpersonen; länderspezifische Preisfälle für Deutschland, Österreich und die Schweiz werden erst nach Bestätigung der jeweiligen Regeln mit Sollwerten belegt. Herstellung, Lagerverwaltung, Lieferung, Rechnungslegung, Onlinezahlung und eine automatische ERP-Anbindung werden nicht als neue Webapp-Funktionen getestet. Falls Lieferkosten in die Preisberechnung einfließen sollen, werden ausschließlich die bestätigten Berechnungsregeln geprüft.

UAT-Tests beschreiben die Nutzerabnahme. TECH-01 bis TECH-04 enthalten die getrennten technischen Abnahmenachweise und werden von entsprechend berechtigten technischen Personen durchgeführt. Backup und Wiederherstellung wurden von UAT-08 nach TECH-04 verschoben; die übrigen Test-IDs bleiben unverändert. Die technischen Prüfungen weisen bestehende Anforderungen nach und führen keine zusätzlichen Produktanforderungen ein. Offene Festlegungen und Widersprüche zwischen den Grundlagen stehen gesammelt am Dokumentende.

## Allgemeine Durchführung und Protokollierung

1. Tests in einer vereinbarten Testumgebung mit den unten genannten Rollen und vorbereiteten Beispieldaten durchführen.
2. Vor jedem Test Test-ID, Datum, Testperson, Umgebung (Browser und Version, Gerät/Ansichtsgröße) und verwendete Testdaten notieren.
3. Jeden Schritt der Reihe nach ausführen und für jeden erwarteten Punkt **Bestanden**, **Nicht bestanden** oder **Nicht prüfbar** eintragen. Bei Abweichung den tatsächlich beobachteten Zustand, die Testdaten und einen Screenshot oder eine eindeutige Anfragekennung dokumentieren.
4. Einen Test nur dann als bestanden werten, wenn alle erwarteten Ergebnisse dieses Tests erfüllt sind. „Nicht prüfbar“ ist kein bestandenes Ergebnis; Grund und benötigte Klärung festhalten.

## Richtlinien

1. Im konkreten Arbeitsauftrag die betroffenen Anforderungs-/Test-IDs und die Tätigkeit angeben: Testplanung bearbeiten, Funktion implementieren oder Tests durchführen. Dieser Testplan allein beauftragt keine Testdurchführung.
2. Die verlinkten Anforderungen und den zugehörigen Test vollständig lesen. Fehlende Geschäftsregeln, Sollwerte oder Architekturentscheidungen nicht selbst festlegen. Widersprüche und fehlende Voraussetzungen mit Anforderungs-/Test-ID melden und unten als offen festhalten; unabhängig davon bearbeitbare Teile fortsetzen.
3. Vor einer Durchführung den Softwarestand (Commit oder Build), die Testumgebung und konkrete Testdaten einschließlich der unabhängig vorberechneten Sollwerte dokumentieren. Eine Sollberechnung darf nicht lediglich das Ergebnis der zu prüfenden Anwendung übernehmen.
4. Bei einer Durchführung je Test und Teilschritt Soll, tatsächlich beobachtetes Ergebnis, Bewertung und Nachweis protokollieren. Ohne Ausführung oder ausreichenden Nachweis kein „Bestanden“ eintragen. Im Arbeitsbericht unterscheiden, welche Teile geplant, umgesetzt, ausgeführt oder nicht prüfbar sind.
5. Für UAT-12 die Beobachtungen repräsentativer Testpersonen verwenden. Eine KI kann Aufgaben und Protokolle vorbereiten und Ergebnisse auswerten, ersetzt aber nicht die vorgesehenen Testpersonen. Technische Nachweise müssen durch die tatsächliche Umgebung, Konfiguration oder Implementierung belegt sein.

## Nutzerabnahmetests

### UAT-01 – Konfiguration auswählen und Vorschau abgleichen

- **Anforderungen:** F-01.1 bis F-01.3, F-02.1 bis F-02.3, F-03.1 und F-03.2. Gerätebedienbarkeit und Verständlichkeit werden ergänzend in UAT-07 und UAT-12 geprüft; der interne Pflichtwert aus F-01.3 in TECH-02.
- **Ziel:** Prüfen, ob die vier Auswahlkategorien bedienbar sind und die Vorschau den aktuellen Auswahlstand zeigt.
- **Voraussetzungen:** Freigegebener Optionskatalog für Grundkorpus, Seitenwände, Dach und Zubehör; Vorschau-Assets; dokumentierte Pflichtauswahlen und vollständige bestätigte Kombinationsregeln; gültige Beispielkonfigurationen und freigegebene Vorschau-Referenzen für die geprüften Auswahlstände; Testkundenkonto und technischer Zugriff für den Ablehnungsnachweis. Fehlende Regeln oder Beispiele als „Nicht prüfbar“ protokollieren. Sind ausdrücklich keine Kombinationsbeschränkungen bestätigt, dies dokumentieren.
- **Testdaten:** Options-IDs und Bezeichnungen der Beispielkonfigurationen; Alternativen zum Wechseln; abwählbare Option; Kategorie ohne aktive Optionen; archivierte/deaktivierte Optionen; vollständige Beispielsammlung mit erlaubten und, falls zutreffend, verbotenen Kombinationen je bestätigter Regel.
- **Schritte:**
  1. Konfigurator als nicht angemeldeter Besucher öffnen.
  2. Prüfen, dass die Kategorien Grundkorpus, Seitenwände, Dach und Zubehör erkennbar sind.
  3. In jeder Kategorie die vorgegebenen Optionen suchen und die Beispieloptionen auswählen.
  4. Prüfen, dass jede gewählte Option in der Oberfläche eindeutig als ausgewählt erkennbar ist.
  5. Die Vorschau mit der freigegebenen Referenz der Beispielkonfiguration vergleichen; jede vereinbarte sichtbare Komponente einzeln abhaken.
  6. Eine ausgewählte Option durch die angegebene Alternative ersetzen und erneut Vorschau sowie Auswahlmarkierung prüfen.
  7. Eine abwählbare Option entfernen und prüfen, dass Auswahlmarkierung und Vorschau den neuen Stand zeigen. Dies für jede zulässige Art der Abwahl wiederholen.
  8. Eine Testkategorie ohne aktive Optionen vorbereiten und prüfen, dass sie erkennbar, aber nicht auswählbar ist. Aktive Optionen anhand des Katalogs auf Vollständigkeit und richtige Kategorie prüfen; deaktivierte bzw. archivierte Optionen dürfen nicht neu auswählbar sein.
  9. Für jede bestätigte Kombinationsregel mindestens ein erlaubtes und, falls zutreffend, ein verbotenes Beispiel prüfen. Bei verbotenen Beispielen als angemeldeter Testkunde das Absenden versuchen, damit die Regelprüfung nicht durch die Anmeldesperre verdeckt wird. Rückmeldung und Möglichkeit zur Korrektur prüfen; F-02.2 verlangt die Rückmeldung „Komponente inkompatibel“. Ist bereits die Auswahl gesperrt, die Ablehnung der verbotenen Konfiguration zusätzlich über die Test-API prüfen und als technischen Nachweis beilegen.
- **Erwartetes Ergebnis:** Alle vorgesehenen Kategorien und aktiven Optionen werden in der richtigen Kategorie angezeigt. Eine Kategorie ohne aktive Optionen ist erkennbar, aber nicht auswählbar; archivierte oder deaktivierte Optionen können nicht neu gewählt werden. Die Auswahl ist eindeutig erkennbar. Die Vorschau zeigt nach Auswahl, Wechsel und zulässiger Abwahl den neuen Stand und keine abgewählte Komponente. Erlaubte und verbotene Beispiele werden gemäß der jeweiligen bestätigten Regel bewertet. Bei einer bestätigten verbotenen Kombination wird die Auswahl gemäß Regel verhindert oder klar als ungültig erklärt; eine ungültige Anfrage kann nicht abgesendet werden. Die Rückmeldung „Komponente inkompatibel“ benennt die betroffene Komponente verständlich, und die Auswahl kann korrigiert werden.

### UAT-02 – Preisberechnung und Konfigurationszusammenfassung prüfen

- **Anforderungen:** F-04, F-05
- **Ziel:** Prüfen, ob Optionen, angezeigter Preis und Zusammenfassung denselben Konfigurationsstand wiedergeben.
- **Voraussetzungen:** Bestätigte Währung, Preis-, Steuer-, Rundungs- und Lieferkostenregeln; Testoptionen mit gepflegten Preisen; unabhängig vorberechnete Sollwerte.
- **Testdaten:** Mindestens zwei gültige Konfigurationen, darunter eine mit mehreren preiswirksamen Bestandteilen; zulässige Ausgangsauswahl und unabhängig berechneter Sollpreis mit dokumentierter Berechnung je Konfiguration sowie für jeden der drei Änderungsfälle Hinzufügen, Wechseln und Entfernen.
- **Schritte:**
  1. Eine gültige Testkonfiguration im Konfigurator auswählen.
  2. Die hinterlegten Preise der gewählten Bestandteile aus dem freigegebenen Testkatalog und den angezeigten Gesamtpreis notieren. Die Berücksichtigung jedes Bestandteils anhand der unabhängig vorbereiteten Sollberechnung prüfen. Eine Anzeige sämtlicher Einzelpreise in der Kundenoberfläche wird dafür nicht vorausgesetzt.
  3. Die Zusammenfassung öffnen und jede ausgewählte Komponente sowie den Gesamtpreis mit dem Konfigurator vergleichen.
  4. Aus der Zusammenfassung zur Konfiguration zurückkehren und eine zulässige preiswirksame Option hinzufügen.
  5. Vorschau, Preis und erneut geöffnete Zusammenfassung mit dem Sollstand nach dem Hinzufügen vergleichen.
  6. Eine preiswirksame Option wechseln und den Vergleich aus Schritt 5 für diesen Stand wiederholen.
  7. Eine abwählbare preiswirksame Option entfernen und den Vergleich aus Schritt 5 für diesen Stand wiederholen.
  8. Die Kennzeichnung als unverbindlicher Preis in der Preisansicht und zusätzlich vor dem Absenden prüfen; beide Stellen getrennt protokollieren.
  9. Schritte 1 bis 8 für die zweite vorbereitete Konfiguration vollständig wiederholen. Jeden Durchlauf mit der Kennung seiner Ausgangskonfiguration, den geprüften Änderungsständen und den zugehörigen Sollpreisen getrennt protokollieren. Weitere vorbereitete Konfigurationen auf dieselbe Weise prüfen.
- **Erwartetes Ergebnis:** Der Gesamtpreis entspricht für beide Konfigurationen und alle geprüften Änderungsstände der unabhängig berechneten Summe nach den bestätigten Regeln. Vorschau, Preis und Zusammenfassung zeigen denselben Auswahlstand. In der Preisansicht und vor dem Absenden ist erkennbar, dass die Preisangabe kein offizielles Angebot ersetzt. Eine Nennung des internen Systems AMS-ERP in der Kundenoberfläche wird nicht vorausgesetzt; dessen Rolle im nachfolgenden Prozess wird in UAT-06 geprüft.

### UAT-03 – Pflichtfelder, Anfrageübermittlung und PDF prüfen

- **Anforderungen:** F-06, F-07, F-09.3
- **Ziel:** Prüfen, ob nur vollständige Anfragen gespeichert werden und Anfrage sowie PDF dieselben Kundeneingaben und Konfigurationswerte enthalten.
- **Voraussetzungen:** Testkundenkonto; festgelegte Pflichtfelder; gültige Testkonfiguration mit Sollpreis; vereinbarter PDF-Feldumfang; Zugriff auf die gespeicherte Anfrage und ihr PDF; abgestimmtes Fehlerverfahren ausschließlich in der Testumgebung, etwa gezieltes Ablehnen des Speichervorgangs vor dem Datenbank-Commit. Der Fehler darf nicht nur durch ein fehlendes Pflichtfeld entstehen.
- **Testdaten:** Künstliche Kontaktdaten; gültige Konfiguration; je Pflichtfeld ein Formularsatz mit genau dieser fehlenden Angabe; erwartete Werte für Anfrage und PDF; getrennte vollständige Datensätze für Doppelabsenden und Fehlerfall.
- **Schritte:**
  1. Als nicht angemeldeter Besucher die gültige Konfiguration herstellen, das Anfrageformular öffnen und einen Absendeversuch starten.
  2. Prüfen, ob die Anmeldung verlangt wird; anschließend sicherstellen, dass für den Besucher keine Anfrage gespeichert wurde.
  3. Als Testkunde anmelden und dieselbe gültige Konfiguration herstellen.
  4. Anfrageformular öffnen, alle Pflichtfelder bis auf eines ausfüllen und absenden.
  5. Die Rückmeldung und den Speicherbestand prüfen; notieren, ob eine Anfragekennung erzeugt wurde.
  6. Das fehlende Pflichtfeld ergänzen und erneut absenden.
  7. Erfolgsbestätigung und Anfragekennung notieren. Die Anfrage in der vorgesehenen Ansicht öffnen.
  8. Gespeicherte Kontaktdaten, gewählte Komponenten und Preisstand mit den eingegebenen Sollwerten vergleichen.
  9. Das zugehörige PDF öffnen und alle festgelegten Pflichtangaben einzeln mit der Anfrage vergleichen.
  10. Prüfen, dass das PDF für den Kunden deutlich als unverbindliche Konfigurationsübersicht erkennbar ist.
  11. Die Pflichtfeldprüfung für jedes weitere Pflichtfeld mit ansonsten vollständigen Angaben wiederholen; jeweils sicherstellen, dass keine Anfrage gespeichert wurde.
  12. Mit einem separaten vollständigen Formularsatz das Absenden rasch zweimal auslösen. Nach Abschluss die gespeicherten Anfragen prüfen; für diesen Absendevorgang darf nur eine Anfrage mit einer Kennung vorhanden sein.
  13. Für einen weiteren Testfall einen Speicher-/Übermittlungsfehler vor erfolgreicher Speicherung gemäß vorbereitetem Fehlerverfahren auslösen. Fehlermeldung, angebotene nächste Schritte und Speicherbestand protokollieren. Nach Behebung den vorgesehenen Wiederholungsweg nutzen und Anfrage sowie PDF prüfen.
- **Erwartetes Ergebnis:** Ein nicht angemeldeter Besucher kann keine Anfrage absenden; es wird keine Anfrage für diesen Absendeversuch gespeichert. Jedes fehlende Pflichtfeld verhindert ebenfalls die Speicherung und wird verständlich benannt. Bei vollständigen Angaben wird genau eine Anfrage mit eindeutiger Kennung gespeichert und der Erfolg angezeigt; Doppelabsenden erzeugt keine doppelte Anfrage. Im vorbereiteten Fehlerfall wird kein Erfolg behauptet und keine Anfrage gespeichert; die Rückmeldung erklärt den Fehler und mögliche nächste Schritte. Nach erfolgreicher Wiederholung existiert genau eine gespeicherte Anfrage dieses Vorgangs mit zugehörigem PDF. Anfrage und PDF enthalten die vereinbarten Werte ohne Abweichung. Das PDF ist für den Kunden eindeutig als unverbindliche Konfigurationsübersicht erkennbar und behauptet nicht, ein verbindliches Angebot zu sein. Eine Nennung des internen Systems AMS-ERP im PDF wird nicht vorausgesetzt. F-06.2 verlangt keine zusätzlichen projektspezifischen Formatregeln; solche Regeln werden durch diesen Test nicht eingeführt. Eine zusätzliche Bestätigungs-E-Mail ist bis zur Entscheidung zu F-06.4 kein Bestehenskriterium.

### UAT-04 – Zugriff auf eigene und fremde Anfragen prüfen

- **Anforderungen:** F-09.1, F-09.2, Q-04. Kontoabläufe werden in UAT-10 und Verwaltungsrechte nach F-12.1 in UAT-11 geprüft.
- **Ziel:** Prüfen, dass Kunden ihre eigenen Anfragen einsehen können, aber keine Daten anderer Kunden abrufen.
- **Voraussetzungen:** Zwei getrennte Kundenkonten A und B; je Konto mindestens eine gespeicherte Anfrage; bekannte Anfragekennungen und direkte Detail- sowie PDF-Endpunkte; voneinander getrennte Sitzungen ohne zuvor geladene Dokumente.
- **Testdaten:** Konto A mit Anfrage A1; Konto B mit Anfrage B1.
- **Schritte:**
  1. Als Kunde A anmelden und die Übersicht der eigenen Anfragen öffnen.
  2. Prüfen, ob A1 angezeigt wird und B1 nicht in der Liste erscheint.
  3. A1 öffnen und prüfen, ob Konfiguration, gespeicherter Preisstand und zugehöriges PDF verfügbar sind.
  4. Abmelden, als Kunde B anmelden und die gleichen Prüfungen für B1 durchführen.
  5. Während Kunde A angemeldet ist, den direkten Zugriff auf B1 über dessen bekannte Kennung versuchen; danach den umgekehrten Versuch für A1 als Kunde B durchführen.
  6. Die direkten PDF-Adressen bzw. Download-Endpunkte von A1 und B1 notieren. Als A das PDF von B1 und als B das PDF von A1 unmittelbar aufrufen; nicht nur den Link in der Oberfläche prüfen.
  7. Abmelden und die zuvor bekannten Detail- und PDF-Adressen erneut aufrufen.
- **Erwartetes Ergebnis:** A sieht und öffnet A1 einschließlich PDF; B sieht und öffnet B1 einschließlich PDF. In den Übersichten erscheint jeweils keine fremde Anfrage. Direkte Zugriffe auf fremde Anfragen und PDF-Dateien werden verweigert, ohne Kontaktdaten, Konfiguration oder PDF offenzulegen. Nach Abmeldung sind die geschützten Anfrage- und PDF-Endpunkte ebenfalls gesperrt.

### UAT-05 – Adminänderungen an Optionen und Preisen prüfen

- **Anforderungen:** F-08, F-10, Q-06
- **Ziel:** Prüfen, ob Adminänderungen für neue Konfigurationen gelten und historische Anfragewerte erhalten bleiben.
- **Voraussetzungen:** Admin-Konto mit Berechtigung zum Anlegen, Bearbeiten, Deaktivieren und Löschen von Optionen sowie zur Preispflege; Testkundenkonto zum Absenden neuer Anfragen; festgelegte Detailfelder und Kategorien; vorhandene gespeicherte Anfragen mit den Testoptionen; bestätigtes Löschverhalten für bereits verwendete Optionen. Alle Verwaltungsänderungen über die Admin-Maske ausführen.
- **Testdaten:** Option X mit dokumentiertem Ausgangspreis P1; gespeicherte Anfrage H mit Option X und Preisstand P1; neuer Testpreis P2 gemäß Testvorgabe; Kategorie und Angaben einer neu anzulegenden Testoption; Option Y mit Anfrage J; historische Ausgangswerte und PDF-Inhalte für H und J.
- **Schritte:**
  1. Als Admin anmelden und Option X in der Optionsverwaltung öffnen.
  2. Den aktuellen Preis P1 und Verfügbarkeitsstatus notieren.
  3. Preis auf P2 ändern und speichern.
  4. Eine neue Konfiguration starten, Option X auswählen und den verwendeten Preis prüfen.
  5. Die historische Anfrage H erneut öffnen und deren gespeicherten Komponenten- und Preisstand prüfen.
     Anschließend als Testkunde eine neue Anfrage mit Option X zum neuen Preis P2 absenden und ihren gespeicherten Preisstand prüfen; die Prüfung einer neuen Konfiguration allein reicht für F-08.2 nicht aus.
  6. Eine neue Option in einer festgelegten Kategorie mit den bestätigten Detailfeldern und einem Testpreis anlegen. Eine neue Konfiguration öffnen und richtige Kategorie, Angaben, Auswahl und Preis prüfen.
  7. Details und Beschreibung der Option X ändern. Eine neue Konfiguration öffnen und die Änderungen prüfen; anschließend Anfrage H einschließlich PDF mit dem dokumentierten historischen Stand vergleichen.
  8. Option X deaktivieren. In einer neuen Konfiguration prüfen, dass X nicht mehr auswählbar ist; Anfrage H und PDF müssen weiterhin die ursprüngliche Auswahl und Preiswerte wiedergeben.
  9. Die neu angelegte, noch nicht in Anfragen verwendete Option löschen und prüfen, dass sie in der Verwaltung und für neue Konfigurationen nicht mehr als aktive Option vorhanden ist.
  10. Die bereits vorbereitete Anfrage J mit Option Y und ihr PDF öffnen und die historischen Ausgangswerte abgleichen; keine neue Anfrage J anlegen. Anschließend als Admin das Löschen von Y nach der bestätigten Regel für verwendete Optionen prüfen. Danach dieselbe Anfrage J und ihr PDF auf unveränderte historische Auswahl und Preiswerte prüfen. Solange die Löschregel nicht festgelegt ist, diesen Teil als „Nicht prüfbar“ dokumentieren.
- **Erwartetes Ergebnis:** Anlegen, Bearbeiten, Deaktivieren, Löschen und Preisänderungen funktionieren gemäß F-10 und den bestätigten Löschregeln über die Admin-Maske ohne Codeänderung. Neue Konfigurationen verwenden die geänderten Optionen und Preise; eine neue Anfrage mit Option X speichert P2. Anfrage H behält nach Preis-, Detail- und Verfügbarkeitsänderungen den ursprünglichen Preisstand P1 und die ursprüngliche Auswahl. Deaktivierte oder gelöschte Optionen sind für neue Konfigurationen nicht auswählbar. Bestehende Anfragen einschließlich ihrer PDF-Konfigurationsübersichten behalten die ursprünglichen Komponenten und Preiswerte; für das Löschen verwendeter Optionen gilt die bestätigte Löschregel. Solange diese fehlt, bleibt der betreffende Teil aus Schritt 10 „Nicht prüfbar“.

### UAT-06 – Anfragebearbeitung und manuelle Übernahme nach AMS-ERP prüfen

- **Anforderungen:** F-07, F-11
- **Ziel:** Prüfen, ob Admin/Vertrieb alle vereinbarten Angaben findet und zur manuellen Angebotserstellung verwenden kann.
- **Voraussetzungen:** Admin-/Vertriebskonto; gespeicherte Testanfrage samt PDF; festgelegte Pflichtangaben für die Übergabe; dokumentierter Umfang der erlaubten Bearbeitung; Zugang zu einer Testumgebung von AMS-ERP oder vereinbartes Prüfverfahren ohne produktive Anlage.
- **Testdaten:** Anfragekennung; erwartete Kunden-, Konfigurations- und Preisangaben; Feldliste, die in AMS-ERP manuell zu übertragen ist.
- **Schritte:**
  1. Als Admin/Vertrieb anmelden und die Anfrageübersicht öffnen.
  2. Die Testanfrage anhand ihrer Kennung finden und öffnen.
  3. Kontaktdaten, Konfiguration und Preisstand mit den Sollwerten vergleichen.
  4. Das zugehörige PDF öffnen und die für die Übergabe festgelegten Angaben einzeln abhaken.
  5. Die Anfrage nur in dem zuvor vereinbarten Umfang bearbeiten und speichern; anschließend den gespeicherten Stand erneut öffnen.
  6. Die vereinbarten Angaben manuell in der AMS-ERP-Testumgebung erfassen oder die Übertragbarkeit anhand des abgestimmten Prüfverfahrens nachweisen.
  7. Prüfen, dass die Webapp selbst kein offizielles Angebot erstellt und keine automatische ERP-Übertragung behauptet.
- **Erwartetes Ergebnis:** Die Anfrage ist für Admin/Vertrieb auffindbar und enthält die gespeicherten Angaben. PDF und Detailansicht stellen die vereinbarten Übergabedaten vollständig und gleich dar. Vereinbarte Änderungen bleiben nach dem Speichern sichtbar. Die manuelle Übernahme ist möglich; das offizielle Angebot wird in AMS-ERP erstellt.

### UAT-07 – Kernabläufe auf Geräten und Browsern prüfen

- **Anforderungen:** Q-01, Q-03; Verständlichkeit wird separat in UAT-12 geprüft.
- **Ziel:** Prüfen, ob Konfiguration, Vorschau, Zusammenfassung und Anfrageformular in der vereinbarten Geräte- und Browsermatrix nutzbar sind.
- **Voraussetzungen:** Vereinbarte Desktop-, Tablet- und Smartphone-Ansichtsgrößen und Testgeräte; zum Testzeitpunkt aktuelle Versionen von Chrome, Safari, Firefox und Edge; gültiges Testkonto und vorbereitete Beispielkonfiguration. Die konkrete Zuordnung zu Geräten und Betriebssystemen bleibt bis zur Vereinbarung offen.
- **Testdaten:** Dieselbe gültige Beispielkonfiguration und derselbe Formularsatz für jede Umgebung; dokumentierte Browser-Versionen und Ansichtsgrößen.
- **Schritte:**
  1. Für jede vereinbarte Kombination aus Gerät/Ansichtsgröße und Browser eine neue Sitzung öffnen.
  2. Konfigurator öffnen und Grundkorpus, Seitenwände, Dach und Zubehör auswählen.
  3. Prüfen, dass Auswahlfelder, Vorschau und Preis ohne abgeschnittene Inhalte bedienbar und erkennbar sind.
  4. Zusammenfassung öffnen, zum Konfigurator zurückkehren und eine Auswahl ändern.
  5. Anfrageformular öffnen und prüfen, dass alle vorgesehenen Felder erreichbar und bedienbar sind.
  6. Ergebnis und Abweichungen für jede Umgebung getrennt protokollieren.
- **Erwartetes Ergebnis:** Die in der Testmatrix aufgeführten Kernschritte sind in jeder vereinbarten Umgebung bedienbar; Desktop, Tablet, Smartphone und die vier genannten Browser sind abgedeckt. Inhalte und Steuerelemente sind sichtbar und verwendbar; Vorschau und Preis lassen sich prüfen. Abweichungen sind mit Browser-Version und Ansichtsgröße reproduzierbar dokumentiert. Fehlende Umgebungen gelten als „Nicht prüfbar“ und dürfen nicht stillschweigend aus der Abdeckung entfallen. Unterstützung älterer Browserversionen wird bis zur Festlegung nicht vorausgesetzt.

### UAT-09 – Reaktionszeit von Vorschau und Preis messen

- **Anforderungen:** Q-05
- **Ziel:** Die Zeit zwischen einer Auswahländerung und der dazugehörigen Aktualisierung von Vorschau und Preis unter vereinbarten Bedingungen erfassen.
- **Voraussetzungen:** Vereinbarter Zielwert; festgelegtes Gerät, Browser, Ansichtsgröße und Netzwerk; repräsentative Testkonfiguration; messbare Anzeige oder vereinbartes Messverfahren.
- **Testdaten:** Dieselbe Ausgangskonfiguration und dieselbe Folge von preis- und vorschauwirksamen Änderungen für jeden Messlauf.
- **Schritte:**
  1. Gerät, Browser-Version, Ansichtsgröße, Netzwerkbedingung, Testkonfiguration und Messverfahren protokollieren.
  2. Ausgangskonfiguration laden und sicherstellen, dass Vorschau und Preis stabil angezeigt werden.
  3. Eine festgelegte Option ändern und die Zeit vom Auslösen der Änderung bis zur sichtbaren Aktualisierung von Vorschau und Preis messen.
  4. Für jede weitere festgelegte Änderung wiederholen; Anzahl der Messläufe und Pausen gemäß vereinbartem Messplan einhalten.
  5. Einzelmesswerte und zusammengefasste Kennzahl nach vereinbarter Methode dokumentieren und mit dem Zielwert vergleichen.
- **Erwartetes Ergebnis:** Die dokumentierten Messwerte erfüllen den vereinbarten Zielwert. Testbedingungen und Messmethode erlauben eine Wiederholung; Abweichungen sind einer konkreten Auswahländerung zuordenbar.

### UAT-10 – Kontoabläufe nach bestätigter Festlegung prüfen

- **Anforderungen:** F-09.4
- **Ziel:** Registrierung, Passwortzurücksetzung und Kontolöschung anhand der freigegebenen Abläufe prüfen.
- **Voraussetzungen:** Bestätigte Abläufe einschließlich etwaiger Bestätigungsnachrichten sowie festgelegte Auswirkungen der Kontolöschung auf bestehende Anfragen. Ohne diese Festlegungen ist der betreffende Teil nicht prüfbar.
- **Testdaten:** Neues künstliches Kundenkonto, bestehendes Testkonto mit Anfrage; Zugriff auf gegebenenfalls benötigte Testnachrichten; bestätigte Sollzustände je Kontoaktion.
- **Schritte:**
  1. Ein neues Konto gemäß dem festgelegten Registrierungsablauf erstellen, gegebenenfalls bestätigen und anschließend anmelden.
  2. Abmelden, die Passwortzurücksetzung starten und den bestätigten Ablauf vollständig durchführen.
  3. Prüfen, dass das neue Passwort die Anmeldung ermöglicht und das bisherige Passwort nicht mehr akzeptiert wird.
  4. Die Kontolöschung veranlassen und gegebenenfalls die vorgesehenen Bestätigungs-/Bearbeitungsschritte abschließen.
  5. Nach abgeschlossenem Löschablauf Anmeldung, Kontozugriff und Behandlung bestehender Anfragen mit den bestätigten Sollzuständen vergleichen.
- **Erwartetes Ergebnis:** Alle drei bestätigten Kontoaktionen sind durchführbar. Konto- und Anfragedaten werden beim Löschen entsprechend der festgelegten Regeln behandelt; es werden keine ungeklärten Löschfolgen vorausgesetzt.

### UAT-11 – Verwaltungsfunktionen gegen unberechtigten Zugriff prüfen

- **Anforderungen:** F-12.1, Q-04
- **Ziel:** Prüfen, dass nur Admin/Vertrieb die vorgesehenen Verwaltungsfunktionen ausführen kann.
- **Voraussetzungen:** Admin-/Vertriebskonto, Kundenkonto und Sitzung ohne Anmeldung; bekannte Verwaltungsseiten und zugehörige API-Endpunkte; rücksetzbare Testdaten in der Testumgebung.
- **Testdaten:** Testoption, Testpreis und Testanfrage; Liste der Funktionen zum Anlegen, Bearbeiten, Deaktivieren und Löschen von Optionen, Ändern von Preisen sowie Lesen und Bearbeiten von Anfragen.
- **Schritte:**
  1. Als Admin/Vertrieb die vorgesehenen Funktionen ausführen und ihre Wirksamkeit anhand der Testdaten prüfen. Für Anfrageänderungen ausschließlich den bereits vereinbarten Umfang aus UAT-06 verwenden.
  2. Mit dem Kundenkonto jede Verwaltungsseite direkt aufrufen und die zugehörigen lesenden sowie schreibenden API-Aufrufe mit den vorbereiteten Testdaten versuchen.
  3. Dieselben direkten Seiten- und API-Aufrufe ohne Anmeldung wiederholen.
  4. Nach jedem abgelehnten Schreibversuch den tatsächlichen Datenstand mit dem Ausgangszustand vergleichen.
- **Erwartetes Ergebnis:** Admin/Vertrieb kann die vorgesehenen Funktionen ausführen. Kunden und Gäste erhalten über Verwaltungsseiten und API weder fremde Anfragedaten noch Verwaltungszugriff; ihre Änderungsversuche verändern keine Daten. Das bloße Ausblenden von Schaltflächen gilt nicht als ausreichender Nachweis.

### UAT-12 – Verständlichkeit ohne Anleitung prüfen

- **Anforderungen:** Q-02
- **Ziel:** Prüfen, ob repräsentative Kunden die Kernabläufe ohne technische Anleitung verstehen und bewältigen.
- **Voraussetzungen:** Vereinbarte Anzahl repräsentativer Testpersonen; bestätigtes Erfolgskriterium und Beobachtungsbogen; keine vorherige Schulung an den zu prüfenden Abläufen.
- **Testdaten:** Neutrale Aufgabenbeschreibung mit gewünschter Ofenausführung und künstlichen Kontaktdaten; freigegebene Sollkonfiguration; gültige Testkonten.
- **Schritte:**
  1. Jeder Testperson dieselbe Aufgabe geben: Ofen zusammenstellen, Vorschau und Preis prüfen, eine Auswahl aus der Zusammenfassung korrigieren und eine Anfrage absenden.
  2. Die Testperson ohne Bedienanleitung arbeiten lassen. Rückfragen, Missverständnisse, Abbrüche und benötigte Hilfe protokollieren; eingegriffene Abläufe nicht als selbstständig abgeschlossen zählen.
  3. Eine vorbereitete fehlende Pflichtangabe und, sofern bestätigt, eine inkompatible Auswahl prüfen lassen. Festhalten, ob die Person die Rückmeldung versteht und die Ursache beheben kann.
  4. Aufgabenerfolg und Hilfebedarf je Person dokumentieren und gemeinsam mit den beobachteten Verständlichkeitsproblemen gegen das vereinbarte Erfolgskriterium auswerten.
- **Erwartetes Ergebnis:** Das bestätigte Erfolgskriterium wird erreicht. Ergebnisse belegen die Verständlichkeit durch Nutzerbeobachtung; fehlende Personenanzahl oder Kriterien machen die Bewertung nicht prüfbar. UAT-07 liefert zusätzlich den getrennten Geräte- und Browsernachweis.

### UAT-13 – Einstieg über die Firmenhomepage prüfen

- **Anforderungen:** F-13.1
- **Ziel:** Prüfen, ob Kunden den Konfigurator über den vereinbarten Homepage-Einstieg erreichen.
- **Voraussetzungen:** Vereinbarte Firmenhomepage bzw. entsprechende Testumgebung; festgelegter Link oder Navigationseintrag; eingebundener Konfigurator.
- **Testdaten:** Startadresse, Bezeichnung und Position des Einstiegspunkts; Beispielkonfiguration und Testkundenkonto.
- **Schritte:**
  1. Die Homepage in einer neuen Sitzung öffnen und den vereinbarten Einstieg anhand seiner Position und Bezeichnung suchen.
  2. Den Einstieg öffnen und prüfen, dass der vorgesehene Konfigurator erreichbar ist.
  3. Von diesem Einstieg aus eine Konfiguration erstellen, Vorschau und Preis prüfen, die Zusammenfassung öffnen und eine Testanfrage als angemeldeter Kunde absenden.
  4. Ergebnis in den vereinbarten Geräte-/Browserumgebungen aus UAT-07 protokollieren.
- **Erwartetes Ergebnis:** Der vereinbarte Einstieg ist vorhanden, führt zum Konfigurator und ermöglicht dessen Kernabläufe einschließlich Anfrageübermittlung.

### UAT-14 – Bearbeitungsaufwand vor und nach Einführung vergleichen

- **Grundlage:** Product Goal, Abschnitt 4 – Bearbeitungsaufwand bewerten.
- **Ziel:** Den Aufwand eines vergleichbaren Beratungs- und Übertragungsfalls vor und nach Einführung nachvollziehbar bewerten.
- **Voraussetzungen:** Vereinbarte Vergleichsfälle, gleiche Start-/Endpunkte der Messung, Messmethode, Anzahl von Durchläufen, Ausgangswert und angestrebte Verbesserung. Der manuelle ERP-Ablauf bleibt gemäß UAT-06 bestehen.
- **Testdaten:** Inhaltlich gleichwertige künstliche Kundenwünsche und Konfigurationen für bisherigen und neuen Ablauf; vorbereiteter Messbogen.
- **Schritte:**
  1. Messbedingungen, beteiligte Rollen und Umfang der Tätigkeiten dokumentieren.
  2. Vergleichsfälle nach dem bisherigen schriftlichen Ablauf bearbeiten und Zeit sowie erforderliche Nacharbeiten erfassen.
  3. Gleichwertige Fälle mit Konfigurator und PDF-Konfigurationsübersicht bearbeiten; dieselben Tätigkeitsgrenzen und Messbedingungen verwenden.
  4. Einzelwerte und vereinbarte zusammengefasste Kennzahl gegenüberstellen und mit der angestrebten Verbesserung vergleichen. Unterschiede der Bedingungen und mögliche Übungseffekte dokumentieren.
- **Erwartetes Ergebnis:** Der Aufwand beider Abläufe ist nachvollziehbar verglichen und erfüllt das bestätigte Verbesserungsziel. Ohne vereinbarten Ausgangswert bzw. Zielwert darf aus einer bloßen Zeitmessung keine bestandene Abnahme abgeleitet werden.

## Technische Abnahmenachweise

### TECH-01 – Passwortspeicherung nachweisen

- **Anforderungen:** Q-04
- **Ziel:** Die sichere Passwortspeicherung ergänzend zu den Zugriffstests nachweisen.
- **Voraussetzungen:** Berechtigte technische Prüfperson; Zugriff auf Authentifizierungskonfiguration, relevante Implementierung und ausschließlich künstliche Kontodatensätze; abgestimmte Sicherheitskriterien.
- **Testdaten:** Zwei Testkonten mit demselben bekannten Testpasswort; anonymisierbarer Nachweisbogen für Verfahren und Prüfergebnis.
- **Schritte:**
  1. Verwendetes Hashing-Verfahren und seine Konfiguration anhand der Implementierung und eingesetzten Authentifizierungsbibliothek prüfen und gegen die abgestimmten Sicherheitskriterien bewerten.
  2. Prüfen, dass die Testpasswörter nicht im Klartext oder reversibel gespeichert werden und die Konten individuelle Salts verwenden; unterschiedliche gespeicherte Hashwerte der beiden Konten als ergänzenden Nachweis prüfen.
  3. Nach Passwortänderung den geänderten Hash sowie erfolgreiche Anmeldung mit dem neuen und Ablehnung des alten Passworts prüfen.
  4. Verfahren, Konfiguration, Bewertung und Prüfergebnis ohne Passwörter oder vollständige Hashwerte im Abnahmeprotokoll dokumentieren.
- **Erwartetes Ergebnis:** Die Speicherung erfüllt die abgestimmten Sicherheitskriterien. Ein bloß vom Passwort abweichender Datenbankwert genügt nicht als Nachweis eines sicheren Hashing-Verfahrens.

### TECH-02 – Modularität und Architektur prüfen

- **Anforderungen:** Q-06; ergänzender Implementierungsnachweis zu F-01.3.
- **Ziel:** Den modularen Aufbau des .NET-Backends anhand bestätigter Architekturregeln bewerten.
- **Voraussetzungen:** Technische Festlegungen, Module und Abhängigkeitsregeln aus dem ausgefüllten Solution Design auf main; Quellcodezugriff und technische Prüfperson. Den für die Prüfung verwendeten Dokumentstand festhalten.
- **Testdaten:** Architekturregeln und repräsentative Abläufe für Konfiguration, Preisberechnung, Anfrage und PDF-Erzeugung.
- **Schritte:**
  1. Tatsächlich eingesetzte Backend-Technologie und Projekt-/Modulstruktur mit dem Solution Design vergleichen.
  2. Für die repräsentativen Abläufe Zuständigkeiten und Abhängigkeiten anhand des Codes verfolgen und gegen die bestätigten Regeln prüfen.
  3. Abweichungen mit konkreten Codeverweisen protokollieren; den Nachweis der Options-/Preispflege ohne Codeänderung aus UAT-05 zuordnen.
  4. Unabhängig vom noch offenen Architekturentwurf den internen booleschen Pflichtwert für verpflichtende Auswahlen gemäß F-01.3 im Datenmodell bzw. Code nachweisen und den Codeverweis dokumentieren.
- **Erwartetes Ergebnis:** Technologie, Zuständigkeiten und Abhängigkeiten entsprechen den technischen Festlegungen des dokumentierten Solution-Design-Stands. Erfolgreiche Admin-Pflege allein weist keine Modularität nach. Das .NET-Backend und der boolesche Pflichtwert aus F-01.3 werden ebenfalls nachgewiesen; ausdrücklich als Empfehlung oder offen gekennzeichnete Entscheidungen werden nicht als verbindliche Architekturregel behandelt.

### TECH-03 – Bestätigte Datenschutz- und Aufbewahrungsregeln prüfen

- **Anforderungen:** Q-08 (vorgeschlagen; Prüfung nach Bestätigung der Regeln)
- **Ziel:** Die Umsetzung der fachlich freigegebenen Daten-, Aufbewahrungs- und Löschregeln nachweisen.
- **Voraussetzungen:** Bestätigter Umfang von Q-08, Datenfeldliste, Rollen-/Zugriffsmatrix, Aufbewahrungsfristen, Löschabläufe und Nutzerhinweise. Keine Fristen oder rechtlichen Vorgaben aus diesem Test ableiten.
- **Testdaten:** Künstliche Konto- und Anfragedaten; Datensätze innerhalb und außerhalb der festgelegten Aufbewahrungsfrist; erwartete Behandlung einschließlich etwaiger Backup-Regeln.
- **Schritte:**
  1. Tatsächlich erfasste und gespeicherte Felder sowie angezeigte Nutzerhinweise mit den freigegebenen Listen vergleichen.
  2. Erlaubte und verweigerte Zugriffe gegen die bestätigte Matrix prüfen; Nachweise aus UAT-04 und UAT-11 zuordnen.
  3. Bestätigte Lösch-/Aufbewahrungsabläufe in der Testumgebung ausführen und Daten innerhalb bzw. außerhalb der Frist sowie die Behandlung zugehöriger PDFs kontrollieren.
  4. Falls festgelegt, den Umgang mit verbleibenden Backup-Daten gegen die bestätigte Regel prüfen. Ergebnisse und Abweichungen dokumentieren.
- **Erwartetes Ergebnis:** Datenfelder, Hinweise, Zugriffe und Lösch-/Aufbewahrungsverhalten entsprechen den bestätigten Regeln. Solange diese fehlen, bleibt die Prüfung „Nicht prüfbar“; ein nicht bestätigter Vorschlag wird nicht als feste Abnahmebedingung behandelt.

### TECH-04 – Backup und Wiederherstellung nachweisen

- **Anforderungen:** Q-07
- **Ziel:** Prüfen, ob zuvor gespeicherte Testanfragen nach dem dokumentierten Wiederherstellungsverfahren wieder verfügbar sind.
- **Voraussetzungen:** Genehmigte Testumgebung; dokumentiertes Backup- und Wiederherstellungsverfahren; festgelegtes Testfenster; berechtigte Person; Wiederherstellung ohne Beeinträchtigung produktiver Daten; bestätigtes Backup-Intervall, Aufbewahrung, maximale Wiederherstellungszeit und zulässiger Datenverlust; Zugriff auf Zeitplan, Backup-Bestand und Ausführungsnachweise.
- **Testdaten:** Mindestens zwei gespeicherte Testanfragen mit bekannten Kennungen, Kontaktdaten, Konfigurationen und Preisständen vor dem Backup; eindeutig protokollierte Testanfragen und Zeitstände vor bzw. nach dem Sicherungszeitpunkt zur Bewertung des möglichen Datenverlusts.
- **Schritte:**
  1. Testanfragen öffnen und die zu prüfenden Werte sowie Kennungen protokollieren.
  2. Die automatische Backup-Ausführung im vereinbarten Testfenster abwarten. Zeitplan, tatsächlichen Ausführungszeitpunkt, Ergebnisprotokoll und erzeugtes Backup prüfen. Ein manuell gestartetes Backup allein erfüllt den Nachweis der Automatisierung nicht.
  3. Backup in der vorgesehenen Testumgebung nach dem dokumentierten Wiederherstellungsverfahren einspielen.
  4. Nach Abschluss jede zuvor notierte Anfrage anhand ihrer Kennung suchen und öffnen.
  5. Kontaktdaten, Konfiguration, Preisstand und PDF-Verfügbarkeit mit dem protokollierten Ausgangsstand vergleichen.
  6. Dauer, Fehlermeldungen und Abweichungen dokumentieren.
  7. Tatsächliches Backup-Intervall und vorhandene Aufbewahrung anhand der Konfiguration und Ausführungsnachweise prüfen. Wiederherstellungsdauer mit dem bestätigten Zeitlimit vergleichen; anhand gesicherter Zeitstände und dokumentierter Testanfragen den möglichen Datenverlust gegenüber dem bestätigten Grenzwert bewerten.
- **Erwartetes Ergebnis:** Das Backup wird automatisch im bestätigten Intervall erstellt und entsprechend der festgelegten Aufbewahrung vorgehalten. Alle geprüften Anfragen aus dem gesicherten Stand sind nach der Wiederherstellung auffindbar; Kontaktdaten, Konfiguration, Preisstand und PDF-Verfügbarkeit entsprechen dem protokollierten Ausgangsstand. Ergebnis, Wiederherstellungsdauer und möglicher Datenverlust sind dokumentiert und liegen innerhalb der bestätigten Grenzen. Fehlende Zielwerte oder Nachweise werden für die betroffenen Teilprüfungen als „Nicht prüfbar“ ausgewiesen.

## Offene Festlegungen und Fragen zur Abnahme

Für die folgenden Punkte liegen noch keine vollständig bestätigten Testdaten, Abläufe oder Abnahmewerte vor. Es werden keine eigenen Werte eingesetzt. Betroffene Testteile bleiben bis zur jeweiligen Festlegung „Nicht prüfbar“; unabhängig davon ausführbare Teile werden getrennt protokolliert. Die Auflistung hebt bereits festgelegte Anforderungen nicht auf.

- **UAT-01 / F-01 bis F-03:** Welche konkreten Optionen und Pflichtauswahlen gelten, welche transparenten Bauteilbilder und Referenzansichten stehen für die 2D-Vorschau bereit, und welche erlaubten und verbotenen Beispiele werden je bestätigter Kombinationsregel geprüft?
- **UAT-02 / F-04:** Welche Währung, Länder-, Steuer-, Rundungs- und Lieferkostenregeln gelten für Privatkunden in Deutschland, Österreich und der Schweiz? Welche unabhängig berechneten Sollpreise gelten für die konkreten Testkonfigurationen?
- **UAT-03 / F-06, F-07:** Welche Kontaktfelder sind verpflichtend, welche Angaben müssen ins PDF, und reicht die Erfolgsbestätigung auf der Webseite oder ist zusätzlich eine E-Mail vorgesehen? Wie wird ein Speicher-/Übermittlungsfehler für den Test von F-06.4 reproduzierbar ausgelöst?
- **UAT-10 / F-09.4:** Welche Abläufe einschließlich erforderlicher Bestätigungen gelten für Registrierung, Passwortzurücksetzung und Kontolöschung? Was geschieht nach einer Kontolöschung mit bestehenden Anfragen und PDFs?
- **UAT-05 / F-08, F-10:** Welche zusätzlichen Detailfelder über den vorhandenen Datenmodellentwurf hinaus werden benötigt? Wie wird das Löschen einer bereits in einer Anfrage verwendeten Option behandelt, damit die historische Auswahl und der Preisstand erhalten bleiben?
- **UAT-06 / F-11:** Welche Felder dürfen Admin/Vertrieb ändern, wie wirken sich Änderungen auf die ursprüngliche Anfrage und ihr PDF aus, und welche Angaben werden manuell nach AMS-ERP übernommen? Soll die ERP-Übernahme in der Webapp markiert werden können? Welches Prüfverfahren bzw. welche ERP-Testumgebung steht bereit?
- **UAT-07, UAT-12 / Q-01 bis Q-03:** Welche Geräte, Ansichtsgrößen und Browser-/Betriebssystemkombinationen werden getestet? Wie viele repräsentative Nutzer führen die Kernabläufe ohne Anleitung durch, und welches Erfolgskriterium gilt für die Verständlichkeit?
- **TECH-04 / Q-07:** Welches automatische Backup-Intervall, welche Aufbewahrung, welche maximale Wiederherstellungszeit und welcher zulässige Datenverlust gelten? Welches konkrete Backup- und Wiederherstellungsverfahren wird in der Testumgebung eingesetzt?
- **UAT-09 / Q-05:** Welcher Zeitgrenzwert gilt für Vorschau und Preis, unter welchen Geräte-, Netzwerk- und Datenbedingungen wird gemessen, und welche Anzahl von Messläufen und Auswertungsmethode werden vereinbart?
- **TECH-03 / Q-08:** Welche der vorgeschlagenen Datenschutz-, Aufbewahrungs- und Löschregeln einschließlich des Umgangs mit Backup-Daten werden bestätigt und anschließend geprüft?
- **UAT-13 / F-13.1:** Über welchen konkreten Link oder Navigationseintrag wird der Konfigurator geöffnet? Welche konkrete URL dient zur Prüfung des Homepage-Einstiegs? Railway ist als gemeinsame Testplattform bereits festgelegt; die Test-URL ist noch nicht eingerichtet.
- **UAT-14 / Product Goal, Abschnitt 4:** Welche vergleichbaren Beratungsfälle, Messgrenzen, Anzahl von Durchläufen, Ausgangsaufwände und Zielwerte werden für die Bewertung des Bearbeitungsaufwands verwendet? Welcher Abnahmetermin gilt?

### Noch abzugleichende Grundlagen

- **ERP-Umfang:** UAT-06 bleibt inhaltlich unverändert. Erlaubte Anfrageänderungen nach F-11.3 und die mögliche ERP-Markierung nach F-11.5 sind weiterhin offen. Die Markierung ist in diesem Testplan nicht als bereits bestätigtes Bestehenskriterium enthalten.
- **Technische Grundlage:** Maßgeblich sind die ausgefüllten Architektur- und Infrastrukturfestlegungen des bei der Prüfung dokumentierten Solution-Design-Stands. Die eingebetteten Diagramme und der visuelle Entwurf sind keine eigenständige Bestätigung zusätzlicher Funktionen; maßgeblich bleiben die schriftlichen Anforderungen. Ein visueller Abgleich der eingebetteten Bilder ist durch diese Textprüfung nicht nachgewiesen.
