# Geplante Nutzerabnahmetests

**Zugehöriger Arbeitsauftrag:** [#4 – Abnahmetests planen](../Anforderungsdokument.md#arbeitsauftrag-4--abnahmetests-planen)

Alle folgenden Tests sind **geplant und noch nicht ausgeführt**. Sie beschreiben, wie die Abnahme durchgeführt und woran das Ergebnis erkannt wird. Vor dem Test müssen die jeweils genannten fachlichen Regeln und Testdaten bereitgestellt sein. Wo Entscheidungen noch offen sind, ist der betreffende Test bis zu ihrer Klärung nur teilweise oder nicht ausführbar. Ausschließlich künstliche Beispieldaten verwenden.

## Allgemeine Durchführung und Protokollierung

1. Tests in einer vereinbarten Testumgebung mit den unten genannten Rollen und vorbereiteten Beispieldaten durchführen.
2. Vor jedem Test Test-ID, Datum, Testperson, Umgebung (Browser und Version, Gerät/Ansichtsgröße) und verwendete Testdaten notieren.
3. Jeden Schritt der Reihe nach ausführen und für jeden erwarteten Punkt **Bestanden**, **Nicht bestanden** oder **Nicht prüfbar** eintragen. Bei Abweichung den tatsächlich beobachteten Zustand, die Testdaten und einen Screenshot oder eine eindeutige Anfragekennung dokumentieren.
4. Einen Test nur dann als bestanden werten, wenn alle erwarteten Ergebnisse dieses Tests erfüllt sind. „Nicht prüfbar“ ist kein bestandenes Ergebnis; Grund und benötigte Klärung festhalten.

## UAT-01 – Konfiguration auswählen und Vorschau abgleichen

- **Anforderungen:** F-01, F-02, F-03, Q-01, Q-02
- **Ziel:** Prüfen, ob die vier Auswahlkategorien bedienbar sind und die Vorschau den aktuellen Auswahlstand zeigt.
- **Voraussetzungen:** Freigegebener Optionskatalog für Grundkorpus, Seitenwände, Dach und Zubehör; Vorschau-Assets; dokumentierte Pflichtauswahlen und Kombinationsregeln; mindestens eine gültige Beispielkonfiguration. Für den Negativtest zusätzlich eine vom Fachbereich als unzulässig bestätigte Kombination.
- **Testdaten:** Options-IDs und Bezeichnungen der gültigen Beispielkonfiguration; eine Alternative zum Wechseln; falls vorhanden, die konkrete unzulässige Kombination samt Regel.
- **Schritte:**
  1. Konfigurator als nicht angemeldeter Besucher öffnen.
  2. Prüfen, dass die Kategorien Grundkorpus, Seitenwände, Dach und Zubehör erkennbar sind.
  3. In jeder Kategorie die vorgegebenen Optionen suchen und die Beispieloptionen auswählen.
  4. Prüfen, dass jede gewählte Option in der Oberfläche eindeutig als ausgewählt erkennbar ist.
  5. Die Vorschau mit der freigegebenen Referenz der Beispielkonfiguration vergleichen; jede vereinbarte sichtbare Komponente einzeln abhaken.
  6. Eine ausgewählte Option durch die angegebene Alternative ersetzen und erneut Vorschau sowie Auswahlmarkierung prüfen.
  7. Falls eine verbotene Kombination vorbereitet ist, diese herstellen und anschließend versuchen, mit dieser Konfiguration fortzufahren oder eine Anfrage zu senden.
- **Erwartetes Ergebnis:** Alle vorgesehenen Kategorien und aktiven Optionen werden angezeigt; nicht verfügbare oder deaktivierte Optionen können nicht neu gewählt werden. Die Auswahl ist eindeutig erkennbar. Die Vorschau zeigt nach jeder Änderung die neue Auswahl und keine abgewählte Komponente. Bei einer bestätigten verbotenen Kombination wird die Auswahl gemäß Regel verhindert oder klar als ungültig erklärt; eine ungültige Anfrage kann nicht abgesendet werden. Die Rückmeldung benennt die betroffene Komponente verständlich.

## UAT-02 – Preisberechnung und Konfigurationszusammenfassung prüfen

- **Anforderungen:** F-04, F-05
- **Ziel:** Prüfen, ob Optionen, angezeigter Preis und Zusammenfassung denselben Konfigurationsstand wiedergeben.
- **Voraussetzungen:** Bestätigte Währung, Preis-, Steuer-, Rundungs- und Lieferkostenregeln; Testoptionen mit gepflegten Preisen; unabhängig vorberechnete Sollwerte.
- **Testdaten:** Mindestens zwei gültige Konfigurationen, darunter eine mit mehreren preiswirksamen Bestandteilen; Sollpreis je Konfiguration und dokumentierte Berechnung.
- **Schritte:**
  1. Eine gültige Testkonfiguration im Konfigurator auswählen.
  2. Den Preis je Bestandteil und den angezeigten Gesamtpreis notieren und mit der vorbereiteten Sollberechnung vergleichen.
  3. Die Zusammenfassung öffnen und jede ausgewählte Komponente sowie den Gesamtpreis mit dem Konfigurator vergleichen.
  4. Eine preiswirksame Option hinzufügen, wechseln oder entfernen.
  5. Nach der Aktualisierung den neuen Gesamtpreis erneut mit dem Sollwert vergleichen.
  6. Prüfen, dass Preis und Zusammenfassung weiterhin denselben Auswahlstand und Gesamtpreis zeigen.
  7. Prüfen, dass der Preis an der vorgesehenen Stelle als unverbindlich gekennzeichnet ist und kein offizielles Angebot darstellt.
- **Erwartetes Ergebnis:** Der Gesamtpreis entspricht für beide Konfigurationen der unabhängig berechneten Summe nach den bestätigten Regeln. Eine preiswirksame Änderung wird in Preis und Zusammenfassung konsistent übernommen. Die Preisangabe ist erkennbar unverbindlich; für ein offizielles Angebot wird auf die Erstellung in AMS-ERP verwiesen.

## UAT-03 – Pflichtfelder, Anfrageübermittlung und PDF prüfen

- **Anforderungen:** F-06, F-07, F-09.3
- **Ziel:** Prüfen, ob nur vollständige Anfragen gespeichert werden und Anfrage sowie PDF dieselben Kundeneingaben und Konfigurationswerte enthalten.
- **Voraussetzungen:** Testkundenkonto; festgelegte Pflichtfelder; gültige Testkonfiguration mit Sollpreis; vereinbarter PDF-Feldumfang; Zugriff auf die gespeicherte Anfrage und ihr PDF.
- **Testdaten:** Künstliche Kontaktdaten; gültige Konfiguration; ein Formularsatz mit einem absichtlich fehlenden Pflichtfeld; erwartete Werte für Anfrage und PDF.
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
  10. Prüfen, dass das PDF deutlich als Konfigurationsübersicht und nicht als offizielles Angebot gekennzeichnet ist.
- **Erwartetes Ergebnis:** Ein nicht angemeldeter Besucher kann keine Anfrage absenden; es wird keine Anfrage für diesen Absendeversuch gespeichert. Der unvollständige Formularsatz eines angemeldeten Kunden wird ebenfalls nicht gespeichert; die Rückmeldung benennt das fehlende Feld verständlich. Bei vollständigen Angaben wird genau eine Anfrage mit eindeutiger Kennung gespeichert und der Erfolg angezeigt. Anfrage und PDF enthalten die vereinbarten Werte ohne Abweichung. Das PDF ist als Konfigurationsübersicht gekennzeichnet und weist AMS-ERP als Ort der offiziellen Angebotserstellung aus.

## UAT-04 – Zugriff auf eigene und fremde Anfragen prüfen

- **Anforderungen:** F-09, F-12, Q-04
- **Ziel:** Prüfen, dass Kunden ihre eigenen Anfragen einsehen können, aber keine Daten anderer Kunden abrufen.
- **Voraussetzungen:** Zwei getrennte Kundenkonten A und B; je Konto mindestens eine gespeicherte Anfrage; Anfragekennungen bekannt; direkter Aufruf einer Anfrage über die Anwendung möglich.
- **Testdaten:** Konto A mit Anfrage A1; Konto B mit Anfrage B1.
- **Schritte:**
  1. Als Kunde A anmelden und die Übersicht der eigenen Anfragen öffnen.
  2. Prüfen, ob A1 angezeigt wird und B1 nicht in der Liste erscheint.
  3. A1 öffnen und prüfen, ob Konfiguration, gespeicherter Preisstand und zugehöriges PDF verfügbar sind.
  4. Abmelden, als Kunde B anmelden und die gleichen Prüfungen für B1 durchführen.
  5. Während Kunde A angemeldet ist, den direkten Zugriff auf B1 über dessen bekannte Kennung versuchen; danach den umgekehrten Versuch für A1 als Kunde B durchführen.
- **Erwartetes Ergebnis:** A sieht und öffnet A1; B sieht und öffnet B1. In den Übersichten erscheint jeweils keine fremde Anfrage. Direkte Zugriffe auf fremde Anfragen werden verweigert, ohne deren Kontaktdaten, Konfiguration oder PDF offenzulegen.

## UAT-05 – Adminänderungen an Optionen und Preisen prüfen

- **Anforderungen:** F-08, F-10, Q-06
- **Ziel:** Prüfen, ob Adminänderungen für neue Konfigurationen gelten und historische Anfragewerte erhalten bleiben.
- **Voraussetzungen:** Admin-Konto; freigegebene Testoption; vorhandene gespeicherte Anfrage mit dieser Option; Berechtigung, Preis und Verfügbarkeit zu bearbeiten.
- **Testdaten:** Option X mit dokumentiertem Ausgangspreis P1; gespeicherte Anfrage H mit Option X und Preisstand P1; neuer Testpreis P2 gemäß Testvorgabe.
- **Schritte:**
  1. Als Admin anmelden und Option X in der Optionsverwaltung öffnen.
  2. Den aktuellen Preis P1 und Verfügbarkeitsstatus notieren.
  3. Preis auf P2 ändern und speichern.
  4. Eine neue Konfiguration starten, Option X auswählen und den verwendeten Preis prüfen.
  5. Die historische Anfrage H erneut öffnen und deren gespeicherten Komponenten- und Preisstand prüfen.
  6. Falls im Abnahmescope, eine separate Testoption deaktivieren und prüfen, ob sie für eine neue Konfiguration auswählbar ist.
- **Erwartetes Ergebnis:** Die gespeicherte Änderung wird in einer neu gestarteten Konfiguration verwendet. Anfrage H behält den gespeicherten Preisstand P1 und die ursprüngliche Auswahl. Eine deaktivierte Option ist für neue Konfigurationen nicht auswählbar. Änderungen können über die Admin-Maske ohne Codeänderung vorgenommen werden.

## UAT-06 – Anfragebearbeitung und manuelle Übernahme nach AMS-ERP prüfen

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

## UAT-07 – Kernabläufe auf Geräten und Browsern prüfen

- **Anforderungen:** Q-01, Q-02, Q-03
- **Ziel:** Prüfen, ob Konfiguration, Vorschau, Zusammenfassung und Anfrageformular in der vereinbarten Geräte- und Browsermatrix nutzbar sind.
- **Voraussetzungen:** Vereinbarte Mindestansichtsgrößen und Testgeräte; aktuelle Versionen der unterstützten Browser; gültiges Testkonto und vorbereitete Beispielkonfiguration.
- **Testdaten:** Dieselbe gültige Beispielkonfiguration und derselbe Formularsatz für jede Umgebung; dokumentierte Browser-Versionen und Ansichtsgrößen.
- **Schritte:**
  1. Für jede vereinbarte Kombination aus Gerät/Ansichtsgröße und Browser eine neue Sitzung öffnen.
  2. Konfigurator öffnen und Grundkorpus, Seitenwände, Dach und Zubehör auswählen.
  3. Prüfen, dass Auswahlfelder, Vorschau und Preis ohne abgeschnittene Inhalte bedienbar und erkennbar sind.
  4. Zusammenfassung öffnen, zum Konfigurator zurückkehren und eine Auswahl ändern.
  5. Anfrageformular öffnen und prüfen, dass alle vorgesehenen Felder erreichbar und bedienbar sind.
  6. Ergebnis und Abweichungen für jede Umgebung getrennt protokollieren.
- **Erwartetes Ergebnis:** Die in der Testmatrix aufgeführten Kernschritte sind in jeder vereinbarten Umgebung bedienbar. Inhalte und Steuerelemente sind sichtbar und verwendbar; Vorschau und Preis lassen sich prüfen. Abweichungen sind mit Browser-Version und Ansichtsgröße reproduzierbar dokumentiert.

## UAT-08 – Backup und Wiederherstellung nachweisen

- **Anforderungen:** Q-07
- **Ziel:** Prüfen, ob zuvor gespeicherte Testanfragen nach dem dokumentierten Wiederherstellungsverfahren wieder verfügbar sind.
- **Voraussetzungen:** Genehmigte Testumgebung; dokumentiertes Backup- und Wiederherstellungsverfahren; festgelegtes Testfenster; berechtigte Person; Wiederherstellung ohne Beeinträchtigung produktiver Daten.
- **Testdaten:** Mindestens zwei gespeicherte Testanfragen mit bekannten Kennungen, Kontaktdaten, Konfigurationen und Preisständen vor dem Backup.
- **Schritte:**
  1. Testanfragen öffnen und die zu prüfenden Werte sowie Kennungen protokollieren.
  2. Backup gemäß dem dokumentierten Verfahren erstellen und Zeitpunkt sowie Ergebnis notieren.
  3. Backup in der vorgesehenen Testumgebung nach dem dokumentierten Wiederherstellungsverfahren einspielen.
  4. Nach Abschluss jede zuvor notierte Anfrage anhand ihrer Kennung suchen und öffnen.
  5. Kontaktdaten, Konfiguration, Preisstand und PDF-Verfügbarkeit mit dem protokollierten Ausgangsstand vergleichen.
  6. Dauer, Fehlermeldungen und Abweichungen dokumentieren.
- **Erwartetes Ergebnis:** Alle geprüften Anfragen sind nach der Wiederherstellung auffindbar und die verglichenen Werte entsprechen dem protokollierten Ausgangsstand. Das Ergebnis und die benötigte Zeit sind dokumentiert und mit den vereinbarten Zielwerten vergleichbar.

## UAT-09 – Reaktionszeit von Vorschau und Preis messen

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
