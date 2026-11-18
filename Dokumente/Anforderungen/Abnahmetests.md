# Geplante Nutzerabnahmetests

**Zugehöriger Arbeitsauftrag:** [#4 – Abnahmetests planen](../Anforderungsdokument.md#arbeitsauftrag-4--abnahmetests-planen)

Alle folgenden Tests sind **geplant und noch nicht ausgeführt**. Tests mit ungeklärten Geschäftsregeln sind bis zur Klärung nur teilweise ausführbar. Testdaten sind Beispieldaten und dürfen keine echten Kundendaten enthalten.

## UAT-01 – Ofen konfigurieren und Vorschau prüfen

- **Anforderungen:** F-01, F-02, F-03, Q-01, Q-02
- **Voraussetzungen:** Optionskatalog, Vorschau-Assets und gültige Kombinationen sind festgelegt.
- **Testdaten:** Mindestens eine freigegebene Konfiguration sowie eine ungültige Kombination, falls solche Regeln existieren.
- **Schritte:** Konfigurator öffnen; Grundkorpus, Seitenwände, Dach und Zubehör auswählen; Vorschau prüfen; eine Auswahl ändern; eine ungültige Kombination versuchen, falls definiert.
- **Erwartetes Ergebnis:** Verfügbare Optionen werden korrekt angezeigt; Vorschau entspricht der Auswahl und aktualisiert sich; ungültige Kombinationen werden gemäß festgelegter Regel verhindert oder gekennzeichnet.
- **Status:** Geplant; wartet teilweise auf Optionskatalog und Kombinationsregeln.

## UAT-02 – Preis und Zusammenfassung kontrollieren

- **Anforderungen:** F-04, F-05, F-08
- **Voraussetzungen:** Preisregeln, Währung, Rundung und etwaige Lieferkosten sind festgelegt.
- **Testdaten:** Konfiguration mit bekannten Preisen sowie eine Beispielkonfiguration mit mehreren Bestandteilen.
- **Schritte:** Konfiguration auswählen; angezeigten Preis mit der erwarteten Berechnung vergleichen; eine Auswahl ändern; Zusammenfassung prüfen.
- **Erwartetes Ergebnis:** Der Preis entspricht den bestätigten Regeln und aktualisiert sich bei Auswahländerungen; Zusammenfassung zeigt die gewählten Bestandteile und denselben Gesamtpreis.
- **Status:** Geplant; wartet auf Preisregeln.

## UAT-03 – Anfrage absenden und PDF prüfen

- **Anforderungen:** F-06, F-07, F-08
- **Voraussetzungen:** Pflichtfelder, Konto-/Gastregel und PDF-Inhalt sind festgelegt; Testzugang vorhanden.
- **Testdaten:** Beispielkunde, gültige Konfiguration und Kontaktdaten.
- **Schritte:** Konfiguration abschließen; Anfrageformular ausfüllen; Anfrage absenden; gespeicherte Anfrage und erzeugtes PDF öffnen.
- **Erwartetes Ergebnis:** Anfrage wird einmal gespeichert; Pflichtfeldfehler werden verständlich angezeigt; gespeicherte Anfrage und PDF stimmen mit der beim Absenden gewählten Konfiguration und dem Preisstand überein. Das Dokument ist als Konfigurationsübersicht erkennbar und nicht als offizielles AMS-ERP-Angebot.
- **Status:** Geplant; wartet auf Pflichtfelder, Konto-/Gastregel und PDF-Inhalt.

## UAT-04 – Kunde sieht nur eigene Anfragen

- **Anforderungen:** F-09, F-12, Q-04
- **Voraussetzungen:** Zwei Kundenkonten und je mindestens eine Testanfrage.
- **Testdaten:** Kunde A und Kunde B mit getrennten Anfragen.
- **Schritte:** Als Kunde A anmelden; eigene Anfrage öffnen; versuchen, Anfrage von Kunde B aufzurufen; anschließend als Kunde B wiederholen.
- **Erwartetes Ergebnis:** Jeder Kunde kann eigene Anfragen ansehen; Zugriffe auf Anfragen anderer Kunden werden verweigert.
- **Status:** Geplant.

## UAT-05 – Admin ändert Option und Preis

- **Anforderungen:** F-08, F-10, Q-06
- **Voraussetzungen:** Admin-Zugang und Preis-/Optionstestdaten vorhanden.
- **Testdaten:** Eine Option mit bekanntem Ausgangspreis sowie eine zuvor gespeicherte Anfrage.
- **Schritte:** Als Admin Preis oder verfügbare Option ändern und speichern; Konfigurator neu laden; neue Beispielanfrage erstellen; alte Anfrage prüfen.
- **Erwartetes Ergebnis:** Der Konfigurator verwendet die gespeicherte Änderung; die alte Anfrage behält den bisherigen gespeicherten Preis- und Konfigurationsstand.
- **Status:** Geplant; F-08 ist noch fachlich zu bestätigen.

## UAT-06 – Admin bearbeitet Anfrage und ERP-Übergabe

- **Anforderungen:** F-06, F-07, F-11
- **Voraussetzungen:** Admin-Zugang und Anfrage mit PDF vorhanden; vereinbarter Bearbeitungsumfang bekannt.
- **Testdaten:** Abgesendete Beispielanfrage und zugehörige PDF-Konfigurationsübersicht.
- **Schritte:** Als Admin anmelden; Anfrage finden und im vereinbarten Umfang bearbeiten; PDF öffnen; die für AMS-ERP benötigten Angaben mit der Anfrage vergleichen.
- **Erwartetes Ergebnis:** Anfrage ist im Admin-Bereich vollständig sichtbar und bearbeitbar. Die Übersicht bietet die vereinbarten Angaben für die manuelle Übernahme; die offizielle Angebotserstellung findet weiterhin in AMS-ERP statt.
- **Status:** Geplant; wartet auf Bearbeitungsumfang und PDF-Felder.

## UAT-07 – Kernabläufe auf Geräten und Browsern

- **Anforderungen:** Q-01, Q-02, Q-03
- **Voraussetzungen:** Vereinbarte Testgeräte und unterstützte Browserversionen verfügbar.
- **Testdaten:** Standardkonfiguration und Testkonto.
- **Schritte:** UAT-01 bis UAT-03 auf vereinbarten Desktop-, Tablet- und Smartphone-Ansichten sowie in Chrome, Safari, Firefox und Edge durchführen.
- **Erwartetes Ergebnis:** Kernabläufe sind bedienbar; Darstellung, Vorschau und Formulare sind nutzbar. Browser, Versionen, Ansichtsgrößen und Abweichungen werden dokumentiert.
- **Status:** Geplant; Testmatrix noch festzulegen.

## UAT-08 – Backup und Wiederherstellung prüfen

- **Anforderungen:** Q-07
- **Voraussetzungen:** Backup- und Wiederherstellungsverfahren sowie Testumgebung verfügbar.
- **Testdaten:** Gespeicherte Beispielanfragen vor einem geplanten Wiederherstellungstest.
- **Schritte:** Backup gemäß dokumentiertem Verfahren erstellen; Wiederherstellung in der vorgesehenen Umgebung durchführen; Beispielanfragen prüfen.
- **Erwartetes Ergebnis:** Wiederhergestellte Anfragen sind lesbar und vollständig; Ergebnis, Dauer und Abweichungen werden dokumentiert.
- **Status:** Geplant; Verfahren und Zielwerte offen.

## UAT-09 – Preisreaktion messen

- **Anforderungen:** Q-05
- **Voraussetzungen:** Messbedingungen und angestrebte Reaktionszeit sind vom Team vereinbart.
- **Testdaten:** Repräsentative Optionen und dokumentierte Gerätekonfiguration.
- **Schritte:** Zeit zwischen einer Auswahländerung und der aktualisierten Vorschau/Preisanzeige unter den festgelegten Bedingungen messen und mehrfach dokumentieren.
- **Erwartetes Ergebnis:** Messwerte erfüllen den vereinbarten Zielwert; Abweichungen sind reproduzierbar dokumentiert.
- **Status:** Geplant; Zielwert und Bedingungen offen.
