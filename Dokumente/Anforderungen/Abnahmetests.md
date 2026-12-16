# Geplante Nutzerabnahmetests und technische Abnahmenachweise

[Dokumentübersicht und Kennzeichnung der Anforderungen](../Anforderungsdokument.md#dokumente-und-kennzeichnung)

Alle folgenden Tests sind **geplant und noch nicht ausgeführt**. Sie beschreiben, wie die Abnahme durchgeführt und woran das Ergebnis erkannt wird. Vor dem Test müssen die jeweils genannten fachlichen Regeln und Testdaten bereitgestellt sein. Wo Entscheidungen noch offen sind, ist der betreffende Test bis zu ihrer Klärung nur teilweise oder nicht ausführbar. Ausschließlich künstliche Beispieldaten verwenden.

## Grundlagen und Abgrenzung

- [Product Goal](../Product-Goal.md): Produktumfang, manueller AMS-ERP-Ablauf und Ziele der Abnahme.
- [Funktionale Anforderungen](Funktionale-Anforderungen.md): zu prüfendes Verhalten und Akzeptanzkriterien nach F-ID.
- [Qualitätsanforderungen](Qualitaetsanforderungen.md): Prüfmethoden nach Q-ID sowie noch offene Messwerte und Bedingungen.
- [Anforderungsdokument](../Anforderungsdokument.md): Arbeitsauftrag und Dokumentstruktur.
- [Solution Design](../Solution-Design.md): technische Grundlage für den geprüften Softwarestand.

Das Product Goal legt die Qualitätsmerkmale Q-01 bis Q-07 fest. Die vorgeschlagenen Prioritäten und ausstehenden Messwerte betreffen nur die Gewichtung und die jeweils genannten Prüfkriterien. Eine geplante Prüfung macht einen Vorschlag nicht verbindlich. Kunden sind gemäß Product Goal Privatpersonen; länderspezifische Preisfälle für Deutschland, Österreich und die Schweiz werden erst nach Bestätigung der jeweiligen Regeln mit Sollwerten belegt. Herstellung, Lagerverwaltung, Lieferung, Rechnungslegung, Onlinezahlung und eine automatische ERP-Anbindung werden nicht als neue Webapp-Funktionen getestet. Falls Lieferkosten in die Preisberechnung einfließen sollen, werden ausschließlich die bestätigten Berechnungsregeln geprüft.

UAT-Tests beschreiben die Nutzerabnahme. TECH-01 bis TECH-06 enthalten die technischen Abnahmenachweise und werden von entsprechend berechtigten technischen Personen durchgeführt. Backup und Wiederherstellung werden unter TECH-04 geführt (früher UAT-08). Am Dokumentende ist die zentrale Fragensammlung verlinkt.

## Allgemeine Durchführung und Protokollierung

1. Für den Auftrag die betroffenen F- und Q-IDs mit den passenden Testschritten abgleichen. Dieser Plan allein beauftragt keine Abnahme. Berechtigte Personen führen technische Nachweise durch. Für UAT-12 müssen repräsentative Nutzer die Aufgaben selbst bearbeiten.
2. Vor dem Test Datum, Testperson, Commit oder Build, Stand des Solution Designs, Testumgebung, Browser mit Version, Gerät, Ansichtsgröße, Rolle und Testdaten festhalten. Sollwerte unabhängig von der geprüften Anwendung ermitteln.
3. Schritte in der angegebenen Reihenfolge prüfen. Fehlen bestätigte Regeln oder Voraussetzungen, die betroffenen Schritte mit Grund und Verweis auf [Fragen.md](Fragen.md) als **Nicht prüfbar** kennzeichnen. Unabhängige Schritte fortsetzen.
4. Je ausgeführtem Schritt **Bestanden** oder **Nicht bestanden** mit Nachweis festhalten. Bei Abweichungen Screenshot oder eindeutige Testkennung ergänzen. Sensible Inhalte entfernen. Geplante und nicht ausgeführte Schritte getrennt ausweisen. Der Gesamttest ist erst bestanden, wenn alle erwarteten Ergebnisse belegt sind.

| Test-ID und Schritt | Soll | Beobachtung | Bewertung | Nachweis oder fehlende Voraussetzung |
|---|---|---|---|---|
| | | | | |

## Teilprüfung für Sprint 2

Für F-01 und F-02 den [Sprint-2-Ablauf mit Beispieldaten](../Sprint-2.md) verwenden. Den Demokatalog gemäß [Sprint-2-API](../Solution-Design.md#sprint-2-api) explizit aktivieren. Vor der Aktivierung prüfen, dass keine Demodaten ausgeliefert werden. Die Ergebnisse pro Teilprüfung protokollieren.

- **Auswahl** umfasst die Auswahlanteile aus UAT-01, Schritte 1–4 und 6–8. Den booleschen Pflichtwert zusätzlich gemäß TECH-02, Schritt 4 im Code nachweisen.
- **Kombinationsprüfung** umfasst aus UAT-01, Schritte 9–10 nur die Regelbewertung, Rückmeldung und Korrektur. Das Ergebnis der API und die sichtbaren Markierungen für denselben Auswahlstand vergleichen.
- **Grenze der Teilprüfung** ist die Korrektur der Auswahl. Die Vorschau aus F-03 und die tatsächliche Ablehnung einer Anfrage nach F-02.5 im Ablauf von F-06 bleiben separat nachzuweisen. Testregeln belegen keine Freigabe durch Faschang. UAT-01 bleibt bis zum vollständigen Nachweis offen.

## Nutzerabnahmetests

### UAT-01 – Konfiguration auswählen und Vorschau abgleichen

- **Anforderungen:** F-01.1 bis F-01.3, F-02.1 bis F-02.5, F-03.1 und F-03.2. Gerätebedienbarkeit und Verständlichkeit werden ergänzend in UAT-07 und UAT-12 geprüft; der interne Pflichtwert aus F-01.3 in TECH-02.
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
  9. Für F-02.1 bis F-02.4 zwei gleichzeitige Konflikte mit den Testregeln aus Sprint 2 separat nachweisen. Eine verspätete Antwort nach schnellem Wechsel und einen Verbindungsfehler mit erneutem Prüfversuch testen. Nur aktuelle Ergebnisse dürfen angezeigt werden. Für jede bestätigte Kombinationsregel ein erlaubtes und, soweit vorhanden, ein verbotenes Beispiel prüfen. Beim verbotenen Beispiel die Meldung und die markierten Komponenten mit der verletzten Regel vergleichen. Für F-02.5 mit F-06 als angemeldeter Testkunde die Ablehnung beim Absenden vor PDF-Erstellung, Speicherung und Übermittlung prüfen. Die Ablehnung jeder verbotenen Kombination zusätzlich durch direkten Aufruf der Test-API prüfen und als technischen Nachweis beilegen.
  10. Die Auswahl korrigieren. Bei einer gültigen Kombination prüfen, dass die Meldung und alle Konfliktmarkierungen verschwinden.
- **Erwartetes Ergebnis:** Alle vorgesehenen Kategorien und aktiven Optionen werden in der richtigen Kategorie angezeigt. Eine Kategorie ohne aktive Optionen ist erkennbar, aber nicht auswählbar; archivierte oder deaktivierte Optionen können nicht neu gewählt werden. Die Auswahl ist eindeutig erkennbar. Die Vorschau zeigt nach Auswahl, Wechsel und zulässiger Abwahl den neuen Stand und keine abgewählte Komponente. Bei einer verbotenen Kombination erscheint „Komponente inkompatibel“. Genau die am Konflikt beteiligten Komponenten sind in der Auswahl markiert. Die ungültige Anfrage kann nicht abgesendet werden. Nach der Korrektur entsprechen Meldung und Markierungen dem neuen Auswahlstand.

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
- **Voraussetzungen:** Testkundenkonto; festgelegte Pflichtfelder; gültige Testkonfiguration mit Sollpreis; vereinbarte zusätzliche PDF-Felder für die vollständige Feldprüfung; Zugriff auf die gespeicherte Anfrage und ihr PDF; abgestimmtes Fehlerverfahren ausschließlich in der Testumgebung, etwa gezieltes Ablehnen des Speichervorgangs vor dem Datenbank-Commit. Der Fehler darf nicht nur durch ein fehlendes Pflichtfeld entstehen.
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
  9. Das zugehörige PDF öffnen. Alle gewählten Komponenten und den Preisstand zum Anfragezeitpunkt mit der gespeicherten Anfrage vergleichen. Die zusätzlich vereinbarten Pflichtfelder einzeln abgleichen. Nur den Zusatzabgleich zurückstellen, wenn die Feldliste fehlt.
  10. Prüfen, dass das PDF für den Kunden deutlich als unverbindliche Konfigurationsübersicht erkennbar ist.
  11. Die Pflichtfeldprüfung für jedes weitere Pflichtfeld mit ansonsten vollständigen Angaben wiederholen; jeweils sicherstellen, dass keine Anfrage gespeichert wurde.
  12. Mit einem separaten vollständigen Formularsatz das Absenden rasch zweimal auslösen. Nach Abschluss die gespeicherten Anfragen prüfen; für diesen Absendevorgang darf nur eine Anfrage mit einer Kennung vorhanden sein.
  13. Für einen weiteren Testfall einen Speicher-/Übermittlungsfehler vor erfolgreicher Speicherung gemäß vorbereitetem Fehlerverfahren auslösen. Fehlermeldung, angebotene nächste Schritte und Speicherbestand protokollieren. Nach Behebung den vorgesehenen Wiederholungsweg nutzen und Anfrage sowie PDF prüfen.
  14. Mit einer neuen gültigen Testkonfiguration die Auswahl und Formulareingaben festhalten. In der Testumgebung beim Absenden gezielt einen reproduzierbaren PDF-Erstellungsfehler mit bekannter Ursache auslösen. Prüfen, dass die Website die fehlgeschlagene Übermittlung und den vorbereiteten PDF-Fehlergrund verständlich meldet. Auswahl und Eingaben mit dem Ausgangsstand vergleichen. Im Speicherbestand, im Kundenkonto und in der Vertriebsansicht darf für diesen Versuch keine Anfrage vorhanden sein.
  15. Die Fehlerursache beheben und im selben Formular erneut absenden. Ohne erneute Eingabe muss genau eine Anfrage mit derselben Auswahl und einem abrufbaren PDF entstehen. Erst jetzt erscheint die Erfolgsbestätigung.
  16. In einem separaten Durchlauf nach Anzeige der Zusammenfassung den Preis einer ausgewählten Option über die Verwaltung ändern. Das Absenden mit dem alten Preisstand auslösen. Vor der endgültigen Bestätigung muss der serverseitig neu ermittelte Preis sichtbar sein. Nach Bestätigung die gespeicherte Anfrage und das PDF mit diesem Preis abgleichen.
- **Erwartetes Ergebnis:** Ein nicht angemeldeter Besucher kann keine Anfrage absenden; es wird keine Anfrage für diesen Absendeversuch gespeichert. Jedes fehlende Pflichtfeld verhindert ebenfalls die Speicherung und wird verständlich benannt. Nach erfolgreicher PDF-Erstellung und Speicherung wird genau eine Anfrage mit eindeutiger Kennung bestätigt, auch bei Doppelabsenden. In beiden vorbereiteten Fehlerfällen bleibt der Speicherbestand unverändert. Beim PDF-Fehler bleiben Auswahl und Eingaben sichtbar, und die Meldung erklärt, warum das PDF nicht erstellt werden konnte. Nach erfolgreicher Wiederholung existiert genau eine gespeicherte Anfrage dieses Vorgangs mit zugehörigem PDF. Anfrage und PDF zeigen dieselbe vollständige Auswahl und denselben historischen Preisstand. Zusätzliche bestätigte Angaben stimmen überein. Das PDF ist für den Kunden eindeutig als unverbindliche Konfigurationsübersicht erkennbar und behauptet nicht, ein verbindliches Angebot zu sein. Eine Nennung des internen Systems AMS-ERP im PDF wird nicht vorausgesetzt. F-06.2 verlangt keine zusätzlichen projektspezifischen Formatregeln; solche Regeln werden durch diesen Test nicht eingeführt. Den verbindlichen Bestätigungsversand nach F-06.5 separat gemäß UAT-15 prüfen.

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

- **Anforderungen:** F-10.1 und F-10.4 (Anlegen und Bearbeiten, Schritte 6–7), F-10.2 (Preisänderung, Schritte 1–5), F-10.5 (Deaktivieren und Löschen, Schritte 8–10). Für alle Teilprüfungen gelten F-10.3, F-08 und Q-06.
- **Ziel:** Prüfen, ob Adminänderungen für neue Konfigurationen gelten und historische Anfragewerte erhalten bleiben.
- **Voraussetzungen:** Admin-Konto für die Options- und Preispflege, Testkundenkonto, festgelegte Detailfelder und Kategorien sowie gespeicherte Testanfragen. Das bestätigte Löschverhalten für bereits verwendete Optionen wird für Schritt 10 benötigt. Alle Verwaltungsänderungen über die Admin-Maske ausführen.
- **Testdaten:** Option X mit dokumentiertem Ausgangspreis P1; gespeicherte Anfrage H mit Option X und Preisstand P1; neuer Testpreis P2 gemäß Testvorgabe; Kategorie und Angaben einer neu anzulegenden Testoption; Option Y mit Anfrage J; historische Ausgangswerte und PDF-Inhalte für H und J. Bei separater Abnahme von F-10.5 für Schritt 9 eine ungenutzte Option vorbereiten.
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
  4. Das zugehörige dauerhaft gespeicherte PDF anhand seiner Dokument-ID in der Adminansicht öffnen und die für die Übergabe festgelegten Angaben einzeln abhaken. Nach Neustart oder erneutem Deployment dieselbe Dokument-ID öffnen und den unveränderten PDF-Inhalt nachweisen (F-07.4).
  5. Die Anfrage nur in dem zuvor vereinbarten Umfang bearbeiten und speichern; anschließend den gespeicherten Stand erneut öffnen.
  6. Die vereinbarten Angaben manuell in der AMS-ERP-Testumgebung erfassen oder die Übertragbarkeit anhand des abgestimmten Prüfverfahrens nachweisen.
  7. Die erfolgte Übernahme als Admin/Vertrieb in der Webapp manuell markieren. Die Anfrage erneut öffnen und die gespeicherte Markierung prüfen (F-11.5).
  8. Prüfen, dass die Webapp kein offizielles Angebot erstellt und keine automatische ERP-Übertragung oder Statussynchronisation ausführt.
- **Erwartetes Ergebnis:** Die Anfrage ist für Admin/Vertrieb auffindbar und enthält die gespeicherten Angaben. PDF und Detailansicht stellen die vereinbarten Übergabedaten vollständig und gleich dar. Vereinbarte Änderungen bleiben nach dem Speichern sichtbar. Die manuelle Übernahme ist möglich und ihr Vermerk bleibt nach erneutem Öffnen sichtbar; das offizielle Angebot wird in AMS-ERP erstellt.

### UAT-07 – Kernabläufe auf Geräten und Browsern prüfen

- **Anforderungen:** Q-01, Q-03; Verständlichkeit wird separat in UAT-12 geprüft.
- **Ziel:** Prüfen, ob Konfiguration, Vorschau, Zusammenfassung und Anfrageformular in der vereinbarten Geräte- und Browsermatrix nutzbar sind.
- **Voraussetzungen:** Verfügbare Geräte oder Browseransichten für Desktop, Tablet und Smartphone; zum Testzeitpunkt aktuelle Versionen von Chrome, Safari, Firefox und Edge; gültiges Testkonto und vorbereitete Beispielkonfiguration. Gerätemodelle, Mindestbreiten und eine feste Betriebssystemmatrix sind nicht vorgegeben. Die tatsächlich verwendeten Umgebungen protokollieren.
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
- **Voraussetzungen:** Festgelegte Grenze von jeweils maximal 3 Sekunden für Preis und Vorschau; dokumentiertes Gerät, Browser, Ansichtsgröße und Netzwerk; repräsentative Testkonfiguration; messbare Anzeige oder vereinbartes Messverfahren.
- **Testdaten:** Dieselbe Ausgangskonfiguration und dieselbe Folge von preis- und vorschauwirksamen Änderungen für jeden Messlauf.
- **Schritte:**
  1. Gerät, Browser-Version, Ansichtsgröße, Netzwerkbedingung, Testkonfiguration und Messverfahren protokollieren.
  2. Ausgangskonfiguration laden und sicherstellen, dass Vorschau und Preis stabil angezeigt werden.
  3. Eine festgelegte Option ändern und die Zeit vom Auslösen der Änderung bis zur sichtbaren Aktualisierung des Preises und separat bis zur sichtbaren Aktualisierung der Vorschau messen. Beide müssen den neuen Auswahlstand zeigen. Eine Ladeanzeige zählt nicht als Aktualisierung.
  4. Für jede weitere festgelegte Änderung wiederholen; Anzahl der Messläufe und Pausen gemäß vereinbartem Messplan einhalten.
  5. Einzelmesswerte für Preis und Vorschau dokumentieren und jeweils mit der Grenze von 3 Sekunden vergleichen. Durchschnittswerte ersetzen die Prüfung der Einzelwerte nicht.
- **Erwartetes Ergebnis:** Jeder dokumentierte Einzelmesswert für Preis und Vorschau beträgt höchstens 3 Sekunden. Testbedingungen und Messmethode erlauben eine Wiederholung; Abweichungen sind einer konkreten Auswahländerung zuordenbar.

### UAT-10 – Kontoabläufe nach bestätigter Festlegung prüfen

- **Anforderungen:** F-09.4 (Registrierung), F-09.5 (Passwort zurücksetzen), F-09.6 (Kontolöschung). Jeden Teilfall einzeln bewerten.
- **Ziel:** Registrierung, Passwortzurücksetzung und Kontolöschung anhand der freigegebenen Abläufe prüfen.
- **Voraussetzungen:** Bestätigte Abläufe einschließlich etwaiger Bestätigungsnachrichten sowie festgelegte Auswirkungen der Kontolöschung auf bestehende Anfragen. Ohne diese Festlegungen ist der betreffende Teil nicht prüfbar.
- **Testdaten:** Ungenutzte Registrierungsdaten für F-09.4, bestehendes Testkonto für F-09.5 sowie separates Testkonto mit Anfrage und PDF für F-09.6. Je Teilfall die vereinbarten Bestätigungen und Sollzustände bereithalten.
- **Schritte:**
  1. **F-09.4:** Mit ungenutzten Registrierungsdaten ein Konto erstellen, die vereinbarten Bestätigungen durchführen und den eigenen Kundenbereich über die Anmeldung öffnen.
  2. **F-09.5:** Für das bestehende Testkonto das Passwort nach dem vereinbarten Ablauf zurücksetzen. In getrennten Anmeldeversuchen das alte und das neue Passwort prüfen.
  3. **F-09.6:** Beim separaten Testkonto die Kennungen von Anfrage und PDF protokollieren und den vereinbarten Löschablauf abschließen. Anschließend eine neue Anmeldung versuchen und den Zustand der zuvor erfassten Datensätze prüfen.
- **Erwartetes Ergebnis je Teilfall:** Bei F-09.4 ist der eigene Kundenbereich erreichbar. Bei F-09.5 öffnet nur das neue Passwort dasselbe Konto. Bei F-09.6 wird die Anmeldung abgelehnt und Anfrage sowie PDF entsprechen den bestätigten Löschfolgen.

### UAT-11 – Verwaltungsfunktionen gegen unberechtigten Zugriff prüfen

- **Anforderungen:** F-12.1, Q-04
- **Ziel:** Prüfen, dass nur Admin/Vertrieb die vorgesehenen Verwaltungsfunktionen ausführen kann.
- **Voraussetzungen:** Admin-/Vertriebskonto, Kundenkonto und Sitzung ohne Anmeldung; bekannte Verwaltungsseiten und zugehörige API-Endpunkte; rücksetzbare Testdaten in der Testumgebung.
- **Testdaten:** Testoption, Testpreis und Testanfrage; Liste der Funktionen zum Anlegen, Bearbeiten, Deaktivieren und Löschen von Optionen, Ändern von Preisen sowie Lesen und Bearbeiten von Anfragen; Dokument-ID und Adminlink aus einer Benachrichtigung gemäß F-06.7.
- **Schritte:**
  1. Als Admin/Vertrieb die vorgesehenen Funktionen ausführen und ihre Wirksamkeit anhand der Testdaten prüfen. Für Anfrageänderungen ausschließlich den bereits vereinbarten Umfang aus UAT-06 verwenden.
  2. Mit dem Kundenkonto jede Verwaltungsseite direkt aufrufen und die zugehörigen lesenden sowie schreibenden API-Aufrufe mit den vorbereiteten Testdaten versuchen.
  3. Dieselben direkten Seiten- und API-Aufrufe ohne Anmeldung wiederholen.
  4. Nach jedem abgelehnten Schreibversuch den tatsächlichen Datenstand mit dem Ausgangszustand vergleichen.
  5. Den Adminlink aus einer PDF-Benachrichtigung als Admin, Kunde und Gast sowie den zugehörigen direkten PDF-API-Aufruf prüfen. Nur die Adminrolle darf die Adminansicht öffnen. Fremde Kunden-PDFs und öffentliche Abrufe ohne Anmeldung bleiben gesperrt. Die zulässige eigene Kundenansicht wird getrennt nach UAT-04 geprüft.
- **Erwartetes Ergebnis:** Admin/Vertrieb kann die vorgesehenen Funktionen ausführen. Kunden und Gäste erhalten über Verwaltungsseiten und API weder fremde Anfragedaten noch Verwaltungszugriff; ihre Änderungsversuche verändern keine Daten. Das bloße Ausblenden von Schaltflächen gilt nicht als ausreichender Nachweis.

### UAT-12 – Verständlichkeit ohne Anleitung prüfen

- **Anforderungen:** Q-02
- **Ziel:** Prüfen, ob repräsentative Kunden die Kernabläufe ohne technische Anleitung verstehen und bewältigen.
- **Voraussetzungen:** Verfügbare Testpersonen ohne technische Vorkenntnisse; Beobachtungsprotokoll; keine vorherige Schulung an den zu prüfenden Abläufen.
- **Testdaten:** Neutrale Aufgabenbeschreibung mit gewünschter Ofenausführung und künstlichen Kontaktdaten; freigegebene Sollkonfiguration; gültige Testkonten.
- **Schritte:**
  1. Jeder Testperson dieselbe Aufgabe geben: Ofen zusammenstellen, Vorschau und Preis prüfen, eine Auswahl aus der Zusammenfassung korrigieren und eine Anfrage absenden.
  2. Die Testperson ohne Bedienanleitung arbeiten lassen. Rückfragen, Missverständnisse, Abbrüche und benötigte Hilfe protokollieren; eingegriffene Abläufe nicht als selbstständig abgeschlossen zählen.
  3. Eine vorbereitete fehlende Pflichtangabe und, sofern bestätigt, eine inkompatible Auswahl prüfen lassen. Festhalten, ob die Person die Rückmeldung versteht und die Ursache beheben kann.
  4. Aufgabenerfolg und Hilfebedarf je Person dokumentieren und gemeinsam mit den beobachteten Verständlichkeitsproblemen anhand der Kernabläufe auswerten. Es gibt keine vorgegebene Personenzahl oder quantitative Erfolgsquote.
- **Erwartetes Ergebnis:** Die Beobachtungen zeigen, ob die Kernabläufe ohne technische Anleitung verstanden werden. Hilfebedarf und Verständlichkeitsprobleme werden dokumentiert. Eine feste Personenzahl oder quantitative Erfolgsquote ist keine Voraussetzung für diese Bewertung. UAT-07 liefert zusätzlich den getrennten Geräte- und Browsernachweis.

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

### UAT-15 – Bestätigungs-E-Mail nach einer Anfrage prüfen

- **Anforderungen:** F-06.5; Einrichtung nach F-06.6 und TECH-06.
- **Ziel:** Die Bestätigung einer gespeicherten Anfrage per Brevo von faschang@backöfen.at nachweisen.
- **Voraussetzungen:** Eingerichteter Versand gemäß TECH-06; kontrolliertes Empfängerpostfach; gültige Testkonfiguration und Testkonto; kontrollierte Fehlersimulation für PDF, Speicherung und Brevo-Aufruf ausschließlich in der Testumgebung. Die Empfängeradresse stammt aus dem Konto des angemeldeten Kunden und wird am Versandauftrag festgehalten. Für Neustart-, Parallelitäts- und Übergabefehler die nachgebildete Brevo-Schnittstelle aus dem README verwenden. Die Freigabe des Nachrichtentextes und die Entscheidung über einen PDF-Anhang sind separat zu dokumentieren.
- **Testdaten:** Künstliche Anfrage- und Kontaktdaten; eigener vollständiger Datensatz je Fehlerfall; erwartete Anfragekennung und kontrollierte Empfängeradresse.
- **Schritte:**
  1. Gültige Anfrage gemäß UAT-03 absenden. Die gemeinsam gespeicherte Anfrage, das PDF und genau einen Kunden-Versandauftrag mit der festgehaltenen Konto-Adresse prüfen. Erst nach erfolgreichem Commit darf ein Brevo-Aufruf erfolgen. Die Anfragekennung in der Webbestätigung ist unabhängig vom noch ausstehenden Versand sichtbar.
  2. Eingang im Empfängerpostfach prüfen. Absenderadresse faschang@backöfen.at und Zuordnung zur gespeicherten Anfrage abgleichen. Eine angenommene Brevo-API-Anfrage allein belegt den Postfacheingang nicht.
  3. Die Bestätigung mit dem freigegebenen Nachrichtentext vergleichen. Einen PDF-Anhang nur prüfen, falls dieser ausdrücklich vereinbart wurde. Fehlende Inhaltsfreigabe als noch nicht prüfbaren Teil festhalten.
  4. In getrennten Versuchen einen PDF-Erstellungsfehler und einen Speicherfehler vor erfolgreicher Speicherung auslösen. Nachweisen, dass für beide Versuche weder Anfrage, PDF noch Versandauftrag gespeichert wurden und kein Bestätigungsversand angestoßen wurde.
  5. Für eine erfolgreich gespeicherte Anfrage den Brevo-Aufruf kontrolliert scheitern lassen. Nachweisen, dass die Anfrage samt PDF erhalten bleibt und der Versandfehler von einem Speicherfehler unterscheidbar ist. Eine fehlgeschlagene E-Mail darf keinen erneuten Absendevorgang mit doppelter Anfrage erzeugen.
- **Erwartetes Ergebnis:** Der Versand erfolgt erst nach erfolgreicher Speicherung und verwendet den festgelegten Absender. Empfang und API-Annahme sind getrennt nachgewiesen. Fehlgeschlagene PDF-Erstellung oder Speicherung lösen keine Bestätigungs-E-Mail aus. Ein Versandfehler löscht oder dupliziert keine gespeicherte Anfrage. Offene Text- oder Anhangentscheidungen werden nicht eigenständig ergänzt.

### UAT-16 – Adminbenachrichtigung zu einem gespeicherten PDF prüfen

- **Anforderungen:** F-06.7, F-07.4, F-12.1; Einrichtung nach F-06.6 und TECH-06.
- **Ziel:** Die eindeutigen Versandaufträge je Dokument-ID und Admin-Konto sowie deren kontrollierte Übergabe an Brevo nachweisen.
- **Voraussetzungen:** Eingerichteter Brevo-Versand; mindestens zwei Konten mit Adminrolle und kontrollierten Postfächern; Kundenkonto; kontrollierte Fehlersimulation und Testumgebung. Empfängerkonten mit Adminrolle beim Speichern ermitteln und am Auftrag festhalten. Vor der Übergabe die Rolle erneut prüfen.
- **Testdaten:** Neue PDF-Dokument-IDs, zugehörige Anfragekennungen, kontrollierte Adminadressen und ein separat vorbereiteter fehlerhafter Empfänger.
- **Schritte:**
  1. Ein neues PDF erfolgreich erstellen und gemeinsam mit den Versandaufträgen dauerhaft speichern. Je Dokument-ID und damals vorhandenem Admin-Konto genau einen Auftrag einschließlich Empfängeradresse nachweisen. Erfolgreiche Übergaben von faschang@backöfen.at und den Empfang in den kontrollierten Postfächern prüfen. API-Annahme und tatsächlichen Postfacheingang getrennt nachweisen.
  2. Den Link aus der E-Mail als Admin öffnen. Er muss zur zugehörigen Adminansicht mit dem gespeicherten PDF führen. Ohne Anmeldung und als Kunde prüfen, dass der Adminlink keinen Zugriff auf die Adminansicht oder fremde PDFs ermöglicht. Ein öffentlicher PDF-Link ist unzulässig.
  3. Dasselbe PDF mehrfach öffnen und den Auslöser für dieselbe Dokument-ID erneut verarbeiten. Es dürfen weder neue Versandaufträge noch weitere Übergaben bereits von Brevo angenommener Aufträge entstehen. Zwei parallele Verarbeiter dürfen denselben Auftrag nicht gleichzeitig übernehmen.
  4. Ein weiteres PDF mit neuer Dokument-ID erstellen und erfolgreich speichern. Für diese neue Dokument-ID müssen je aktuell vorhandenem Admin-Konto neue eindeutige Versandaufträge entstehen. Zwei Konten mit derselben Adresse gelten als getrennte Empfängerkonten.
  5. PDF-Erstellung und PDF-Speicherung in getrennten Versuchen kontrolliert scheitern lassen. Für diese Versuche dürfen weder gespeicherte PDFs noch Versandaufträge oder Adminbenachrichtigungen entstehen.
  6. Für ein neues gespeichertes PDF den Versand an einen vorbereiteten Empfänger scheitern lassen. Nachweisen, dass die übrigen Admins benachrichtigt werden und das PDF erhalten bleibt. Fehler und Versandstatus je Empfänger nachvollziehen, ohne vollständige Kundendaten in Logs auszugeben.
  7. Die Verarbeitung nach dem Speichern anhalten. Einen Adminzugriff entziehen und ein weiteres Konto erst jetzt zur Adminrolle hinzufügen. Nach Fortsetzung wird der Auftrag des ehemaligen Admins als Übersprungen mit Grund geführt. Für den nachträglich hinzugefügten Admin entsteht zu diesem Dokument kein Auftrag; für ein danach neu gespeichertes PDF gehört er zur Empfängermenge.
- **Erwartetes Ergebnis:** Jede neue erfolgreich gespeicherte Dokument-ID erzeugt je beim Speichern vorhandenem Admin-Konto einen eindeutigen Versandauftrag. Vor der Übergabe wird die Rolle erneut geprüft. Reines Öffnen löst keinen Versand aus. Eine exakt einmalige externe Zustellung wird nicht behauptet. Bei unklarer Übergabe gilt die Prüfung nach TECH-06. Fehler eines Empfängers verhindern den Versand an andere nicht. Die Links erfordern Anmeldung und Adminberechtigung. Gespeicherte PDFs bleiben unabhängig vom Versandergebnis unverändert abrufbar.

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
  4. Den internen booleschen Pflichtwert für verpflichtende Auswahlen gemäß F-01.3 im Datenmodell bzw. Code nachweisen und den Codeverweis dokumentieren.
- **Erwartetes Ergebnis:** Technologie, Zuständigkeiten und Abhängigkeiten entsprechen den technischen Festlegungen des dokumentierten Solution-Design-Stands. Erfolgreiche Admin-Pflege allein weist keine Modularität nach. Das .NET-Backend und der boolesche Pflichtwert aus F-01.3 werden ebenfalls nachgewiesen; ausdrücklich als Empfehlung oder offen gekennzeichnete Entscheidungen werden nicht als verbindliche Architekturregel behandelt.

### TECH-03 – Bestätigte Datenschutz- und Aufbewahrungsregeln prüfen

- **Anforderungen:** Q-08 (ergänzende Regeln nach Bestätigung prüfen). Die bereits festgelegten Schutzmaßnahmen aus Q-04 werden unabhängig davon gemäß TECH-05, UAT-04 und UAT-11 geprüft.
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

- **Anforderungen:** Q-07, F-07.4
- **Ziel:** Prüfen, ob zuvor gespeicherte Testanfragen nach dem dokumentierten Wiederherstellungsverfahren wieder verfügbar sind.
- **Voraussetzungen:** Genehmigte Testumgebung; dokumentiertes Backup- und Wiederherstellungsverfahren; festgelegtes Testfenster; berechtigte Person; Wiederherstellung ohne Beeinträchtigung produktiver Daten; bestätigtes Backup-Intervall, Aufbewahrung, maximale Wiederherstellungszeit und zulässiger Datenverlust; Zugriff auf Zeitplan, Backup-Bestand und Ausführungsnachweise.
- **Testdaten:** Mindestens zwei gespeicherte Testanfragen mit bekannten Kennungen, Kontaktdaten, Konfigurationen und Preisständen vor dem Backup; eindeutig protokollierte Testanfragen und Zeitstände vor bzw. nach dem Sicherungszeitpunkt zur Bewertung des möglichen Datenverlusts.
- **Schritte:**
  1. Testanfragen öffnen und die zu prüfenden Werte sowie Kennungen protokollieren.
  2. Die automatische Backup-Ausführung im vereinbarten Testfenster abwarten. Zeitplan, tatsächlichen Ausführungszeitpunkt, Ergebnisprotokoll und erzeugtes Backup prüfen. Ein manuell gestartetes Backup allein erfüllt den Nachweis der Automatisierung nicht.
  3. Den Versand vor der Wiederherstellung pausieren. Backup in der vorgesehenen Testumgebung nach dem dokumentierten Wiederherstellungsverfahren einspielen. Prüfen, dass mit den PDF-Binärdaten und Metadaten auch die Versandaufträge einschließlich ihres Zustands wiederhergestellt wurden. Vor Wiederaufnahme bereits vor oder nach dem Backup erfolgte Übergaben mit Brevo-Nachweisen abgleichen. Bereits angenommene und ungeklärte Aufträge dürfen nicht ungeprüft erneut übergeben werden.
  4. Nach Abschluss jede zuvor notierte Anfrage anhand ihrer Kennung suchen und öffnen.
  5. Kontaktdaten, Konfiguration, Preisstand und gespeicherte PDFs mit dem protokollierten Ausgangsstand vergleichen. Für jede vorbereitete Dokument-ID nachweisen, dass die PDF-Bytes aus PostgreSQL nach Wiederherstellung unverändert vorhanden sind und das Dokument in der Adminansicht geöffnet werden kann. Ein bloß erneut erzeugbares Dokument genügt für F-07.4 nicht.
  6. Dauer, Fehlermeldungen und Abweichungen dokumentieren.
  7. Tatsächliches Backup-Intervall und vorhandene Aufbewahrung anhand der Konfiguration und Ausführungsnachweise prüfen. Wiederherstellungsdauer mit dem bestätigten Zeitlimit vergleichen; anhand gesicherter Zeitstände und dokumentierter Testanfragen den möglichen Datenverlust gegenüber dem bestätigten Grenzwert bewerten.
- **Erwartetes Ergebnis:** Das Backup wird automatisch im bestätigten Intervall erstellt und entsprechend der festgelegten Aufbewahrung vorgehalten. Alle geprüften Anfragen aus dem gesicherten Stand sind nach der Wiederherstellung auffindbar; Kontaktdaten, Konfiguration, Preisstand und PDF-Verfügbarkeit entsprechen dem protokollierten Ausgangsstand. Ergebnis, Wiederherstellungsdauer und möglicher Datenverlust sind dokumentiert und liegen innerhalb der bestätigten Grenzen. Fehlende Zielwerte oder Nachweise werden für die betroffenen Teilprüfungen als „Nicht prüfbar“ ausgewiesen.

### TECH-05 – Technische Sicherheitsfestlegungen nachweisen

- **Anforderungen:** Q-04; technische Festlegungen aus Solution Design, Abschnitte 1.1 und 5.
- **Ziel:** Die bereits beschriebenen Maßnahmen für Transport, Secrets und Logging sowie bei Cookie-Anmeldung HttpOnly und CSRF-Schutz anhand der Konfiguration und vorgesehener Nachweise prüfen.
- **Voraussetzungen:** Berechtigter lesender Zugriff auf die Konfiguration der vereinbarten Testumgebung und relevante Implementierung; dokumentierter Solution-Design- und Softwarestand. Keine Secret-Werte in das Abnahmeprotokoll übernehmen.
- **Testdaten:** Künstliches Testkonto und Testanfrage; bereinigte Konfigurationsnachweise, Verbindungsinformationen und Logauszüge aus den vorgesehenen Testabläufen.
- **Schritte:**
  1. HTTPS-Konfiguration und die bei regulärer Anmeldung und API-Nutzung tatsächlich verwendeten Verbindungen anhand der Browser-Verbindungsinformationen prüfen.
  2. Nachweisen, dass Datenbankzugang und andere Secrets im Backend über die vorgesehene Secret-Verwaltung bzw. lokale User Secrets bereitgestellt werden. Konfiguration und Repository-Inhalte prüfen, ohne Secret-Werte auszugeben.
  3. Logging-Konfiguration und Logauszüge der vorgesehenen Anfrage- und Dokumentabläufe einschließlich vorbereiteter Fehlerfälle auswerten: technische Fehler sind nachvollziehbar, Passwörter und vollständige Kundendaten werden nicht protokolliert.
  4. Bei Cookie-Anmeldung das HttpOnly-Attribut des Anmeldecookies anhand der Konfiguration und Browserinformationen nachweisen. Die abgestimmten CSRF-Token-Cookie-/Headernamen und die serverseitige Tokenprüfung anhand von Konfiguration und Implementierung abgleichen; den vorgesehenen Token-/Headerfluss einer regulären schreibenden Testanfrage nachvollziehen. Ohne Cookie-Anmeldung diesen bedingten Teil als nicht zutreffend begründen.
  5. Für jede Maßnahme Fundstelle, verwendeten Nachweis und Bewertung dokumentieren; sensible Inhalte in beigefügten Auszügen entfernen. Fehlender Zugriff oder fehlende Nachweise ergeben für den betroffenen Teil „Nicht prüfbar“.
- **Erwartetes Ergebnis:** Die Nachweise entsprechen den genannten Sicherheitsfestlegungen des dokumentierten Solution-Design-Stands. HTTPS, externe Secret-Verwaltung und datensparsames technisches Logging sind belegt; bei Cookie-Anmeldung zusätzlich HttpOnly und der vorgesehene CSRF-Schutz. Dieser Nachweis ergänzt die Passwort- und Berechtigungsprüfungen, ohne sie zu ersetzen; eine Durchführung oder bestandene Prüfung wird durch die Planung nicht behauptet.

### TECH-06 – Brevo-Versand einrichten und nachweisen

- **Anforderungen:** F-06.6, Q-04; Brevo-Anbindung gemäß Solution Design.
- **Ziel:** Versandkonto, Absenderfreigabe und sichere Backend-Konfiguration für den Bestätigungsversand nachweisen.
- **Voraussetzungen:** Brevo-Konto; berechtigter Zugriff für die Einrichtung und Verifizierung von faschang@backöfen.at sowie die benötigten Domain-Einstellungen; Zugriff auf lokale Konfiguration und Railway-Variablen. Ausschließlich kontrollierte Testempfänger verwenden.
- **Testdaten:** Bereinigte Konfigurationsnachweise, Versandkonfiguration und kontrollierter Testaufruf. API-Schlüssel weder ausgeben noch im Testprotokoll speichern.
- **Schritte:**
  1. Brevo-Konto und Freigabe des festgelegten Absenders anhand der Anbieteroberfläche prüfen. Ausstehende Verifizierungen dokumentieren.
  2. Backend-Konfiguration des Brevo-HTTP-API-Zugriffs prüfen. Lokal liegt der API-Schlüssel in .NET User Secrets, auf Railway in der Secret-/Variablenverwaltung. Nachweisen, dass er weder Repository noch Frontend-Build oder Browserantworten erreicht.
  3. Testversand über das Backend an den kontrollierten Empfänger auslösen und Absender sowie Empfang prüfen. Den API-Annahmenachweis getrennt vom tatsächlichen Postfacheingang protokollieren.
  4. Fehlenden oder ungültigen API-Schlüssel in der Testumgebung prüfen. Der Fehler muss technisch nachvollziehbar sein, ohne Schlüssel oder vollständige Kundendaten in Antworten oder Logs auszugeben.
  5. Mit angehaltenem BackgroundService eine neue Anfrage speichern. Nach einem Neustart vor der ersten Übergabe müssen Anfrage, gespeicherte PDF-Bytes und ausstehende Kunden- sowie Adminaufträge unverändert vorhanden sein. Erst nach Fortsetzung werden sie verarbeitet.
  6. Mehrere Verarbeiter gleichzeitig auf denselben Auftrag zugreifen lassen. Die exklusive Übernahme und die datenbankseitige Eindeutigkeit der Aufträge je Anfrage/Kundenkonto bzw. Dokument/Adminkonto prüfen. Nur eine Übergabe darf gleichzeitig stattfinden.
  7. Die Brevo-Nachbildung einen Timeout nach möglicher Annahme auslösen lassen. Auch einen Neustart während eines nicht abschließend protokollierten Aufrufs prüfen. Der Auftrag bleibt Unklar, ohne automatischen erneuten Versand. Nach Abgleich mit den Anbieter-Nachweisen entweder die Annahme samt Nachrichtenkennung festhalten oder eine begründete erneute Freigabe dokumentieren.
  8. Eine eindeutige Ablehnung und eine fehlende Konfiguration prüfen. Der Auftrag wird Fehlgeschlagen mit bereinigtem Grund geführt. Nach Behebung denselben Auftrag kontrolliert freigeben. Keinen neuen Anfrage- oder PDF-Datensatz anlegen. Ein bereits Angenommener Auftrag wird nicht erneut versendet.
- **Erwartetes Ergebnis:** Die eingerichtete Brevo-Anbindung kann vom Backend mit dem freigegebenen Absender versenden. Versandaufträge überstehen Neustarts, werden exklusiv verarbeitet und behalten ihren nachvollziehbaren Zustand. Unklare Übergaben lösen keine automatische Wiederholung aus. Secrets bleiben serverseitig. Noch nicht eingerichtete Konten, fehlende Berechtigungen oder Verifizierungen werden als ausstehende Voraussetzungen ausgewiesen.

## Offene Festlegungen

Die Fragen zur Abnahme stehen nach Test-ID in der [zentralen Fragensammlung](Fragen.md). Fehlende fachliche Regeln, Testdaten und Messwerte bleiben bis zur Bestätigung offen; betroffene Testteile werden als Nicht prüfbar dokumentiert.

### Noch abzugleichende Grundlagen

- **ERP-Umfang:** Die manuelle Markierung in UAT-06 folgt Abschnitt 4.3 des Solution Designs. Offen sind die erlaubten Änderungen nach F-11.3 sowie Statuswerte und Übergänge. Diese Punkte blockieren die Prüfung der Markierung nicht.
- **Technische Grundlage:** Maßgeblich sind die ausgefüllten Architektur- und Infrastrukturfestlegungen des bei der Prüfung dokumentierten Solution-Design-Stands. Die eingebetteten Diagramme und der visuelle Entwurf sind keine eigenständige Bestätigung zusätzlicher Funktionen; maßgeblich bleiben die schriftlichen Anforderungen. Ein visueller Abgleich der eingebetteten Bilder ist durch diese Textprüfung nicht nachgewiesen.
