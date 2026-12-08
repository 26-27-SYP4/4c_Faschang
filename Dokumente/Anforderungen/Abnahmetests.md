# Geplante Nutzerabnahmetests

**Zugehöriger Arbeitsauftrag:** [#4 – Abnahmetests planen](../Anforderungsdokument.md#arbeitsauftrag-4--abnahmetests-planen)

Alle folgenden Tests sind **geplant und noch nicht ausgeführt**. Tests mit ungeklärten Geschäftsregeln sind bis zur Klärung nur teilweise ausführbar. Testdaten sind Beispieldaten und dürfen keine echten Kundendaten enthalten.

## UAT-01 – Ofen konfigurieren und Vorschau prüfen

- **Anforderungen:** F-01, F-02, F-03, Q-01, Q-02
- **Voraussetzungen:** Optionskatalog, Vorschau-Assets und gültige Kombinationen sind festgelegt.
- **Testdaten:** Mindestens eine freigegebene Konfiguration sowie eine ungültige Kombination, falls solche Regeln existieren.
- **Schritte:** Konfigurator öffnen; Grundkorpus, Seitenwände, Dach und Zubehör auswählen; Vorschau prüfen; eine Auswahl ändern; eine ungültige Kombination versuchen, falls definiert.
- **Erwartetes Ergebnis:** Verfügbare Optionen werden korrekt angezeigt; Vorschau entspricht der Auswahl und aktualisiert sich; ungültige Kombinationen werden gemäß festgelegter Regel verhindert oder gekennzeichnet.

## UAT-02 – Preis und Zusammenfassung kontrollieren

- **Anforderungen:** F-04, F-05, F-08
- **Voraussetzungen:** Preisregeln, Währung, Rundung und etwaige Lieferkosten sind festgelegt.
- **Testdaten:** Konfiguration mit bekannten Preisen sowie eine Beispielkonfiguration mit mehreren Bestandteilen.
- **Schritte:** Konfiguration auswählen; angezeigten Preis mit der erwarteten Berechnung vergleichen; eine Auswahl ändern; Zusammenfassung prüfen.
- **Erwartetes Ergebnis:** Der Preis entspricht den bestätigten Regeln und aktualisiert sich bei Auswahländerungen; Zusammenfassung zeigt die gewählten Bestandteile und denselben Gesamtpreis.

## UAT-03 – Anfrage absenden und PDF prüfen

- **Anforderungen:** F-06, F-07, F-08
- **Voraussetzungen:** Pflichtfelder und PDF-Inhalt sind festgelegt; angemeldetes Testkundenkonto vorhanden. Die Anmeldepflicht zum Absenden ist in F-06.1 und F-09.3 bereits festgelegt.
- **Testdaten:** Beispielkunde, gültige Konfiguration und Kontaktdaten.
- **Schritte:** Konfiguration abschließen; Anfrageformular ausfüllen; Anfrage absenden; gespeicherte Anfrage und erzeugtes PDF öffnen.
- **Erwartetes Ergebnis:** Anfrage wird einmal gespeichert; Pflichtfeldfehler werden verständlich angezeigt; gespeicherte Anfrage und PDF stimmen mit der beim Absenden gewählten Konfiguration und dem Preisstand überein. Das Dokument ist als Konfigurationsübersicht erkennbar und nicht als offizielles AMS-ERP-Angebot.

## UAT-04 – Kunde sieht nur eigene Anfragen

- **Anforderungen:** F-09, F-12, Q-04
- **Voraussetzungen:** Zwei Kundenkonten und je mindestens eine Testanfrage.
- **Testdaten:** Kunde A und Kunde B mit getrennten Anfragen.
- **Schritte:** Als Kunde A anmelden; eigene Anfrage öffnen; versuchen, Anfrage von Kunde B aufzurufen; anschließend als Kunde B wiederholen.
- **Erwartetes Ergebnis:** Jeder Kunde kann eigene Anfragen ansehen; Zugriffe auf Anfragen anderer Kunden werden verweigert.

## UAT-05 – Admin ändert Option und Preis

- **Anforderungen:** F-08, F-10, Q-06
- **Voraussetzungen:** Admin-Zugang und Preis-/Optionstestdaten vorhanden.
- **Testdaten:** Eine Option mit bekanntem Ausgangspreis sowie eine zuvor gespeicherte Anfrage.
- **Schritte:** Als Admin Preis oder verfügbare Option ändern und speichern; Konfigurator neu laden; neue Beispielanfrage erstellen; alte Anfrage prüfen.
- **Erwartetes Ergebnis:** Der Konfigurator verwendet die gespeicherte Änderung; die alte Anfrage behält den bisherigen gespeicherten Preis- und Konfigurationsstand.

## UAT-06 – Admin bearbeitet Anfrage und ERP-Übergabe

- **Anforderungen:** F-06, F-07, F-11
- **Voraussetzungen:** Admin-Zugang und Anfrage mit PDF vorhanden; vereinbarter Bearbeitungsumfang bekannt.
- **Testdaten:** Abgesendete Beispielanfrage und zugehörige PDF-Konfigurationsübersicht.
- **Schritte:** Als Admin anmelden; Anfrage finden und im vereinbarten Umfang bearbeiten; PDF öffnen; die für AMS-ERP benötigten Angaben mit der Anfrage vergleichen.
- **Erwartetes Ergebnis:** Anfrage ist im Admin-Bereich vollständig sichtbar und bearbeitbar. Die Übersicht bietet die vereinbarten Angaben für die manuelle Übernahme; die offizielle Angebotserstellung findet weiterhin in AMS-ERP statt.

## UAT-07 – Kernabläufe auf Geräten und Browsern

- **Anforderungen:** Q-01, Q-02, Q-03
- **Voraussetzungen:** Vereinbarte Testgeräte und unterstützte Browserversionen verfügbar.
- **Testdaten:** Standardkonfiguration und Testkonto.
- **Schritte:** UAT-01 bis UAT-03 auf vereinbarten Desktop-, Tablet- und Smartphone-Ansichten sowie in Chrome, Safari, Firefox und Edge durchführen.
- **Erwartetes Ergebnis:** Kernabläufe sind bedienbar; Darstellung, Vorschau und Formulare sind nutzbar. Browser, Versionen, Ansichtsgrößen und Abweichungen werden dokumentiert.

## UAT-08 – Backup und Wiederherstellung prüfen

- **Anforderungen:** Q-07
- **Voraussetzungen:** Backup- und Wiederherstellungsverfahren sowie Testumgebung verfügbar.
- **Testdaten:** Gespeicherte Beispielanfragen vor einem geplanten Wiederherstellungstest.
- **Schritte:** Backup gemäß dokumentiertem Verfahren erstellen; Wiederherstellung in der vorgesehenen Umgebung durchführen; Beispielanfragen prüfen.
- **Erwartetes Ergebnis:** Wiederhergestellte Anfragen sind lesbar und vollständig; Ergebnis, Dauer und Abweichungen werden dokumentiert.

## UAT-09 – Preisreaktion messen

- **Anforderungen:** Q-05
- **Voraussetzungen:** Messbedingungen und angestrebte Reaktionszeit sind vom Team vereinbart.
- **Testdaten:** Repräsentative Optionen und dokumentierte Gerätekonfiguration.
- **Schritte:** Zeit zwischen einer Auswahländerung und der aktualisierten Vorschau/Preisanzeige unter den festgelegten Bedingungen messen und mehrfach dokumentieren.
- **Erwartetes Ergebnis:** Messwerte erfüllen den vereinbarten Zielwert; Abweichungen sind reproduzierbar dokumentiert.

## Offene Festlegungen und Fragen zur Abnahme

Bereits im [Solution Design](../Solution-Design.md) und [README](../../README.md) beschriebene Technik, Browsernamen und die Railway-Testplattform werden nicht erneut erfragt. Zuständigkeitsfragen entfallen. Ungeklärte fachliche Regeln und Messwerte werden nicht durch Annahmen ersetzt. Die ausführlicheren Testszenarien aus [PR #31 zu Issue #18](https://github.com/26-27-SYP4/4c_Faschang/pull/31) werden separat geprüft; dieser Abschnitt verwendet die Test-IDs des vorliegenden Plans.

- **UAT-01 / F-01 bis F-03:** Welche konkreten Optionen und Pflichtauswahlen, erlaubten und verbotenen Beispielkombinationen sowie transparenten Bauteilbilder und Referenzansichten werden für die 2D-Vorschau verwendet?
- **UAT-02 / F-04:** Welche Preisregeln und unabhängig berechneten Sollpreise gelten für die konkreten Testkonfigurationen von Privatkunden in Österreich, Deutschland und der Schweiz?
- **UAT-03 / F-06, F-07:** Welche Kontaktdaten sind Pflichtfelder, welche Angaben muss das PDF enthalten und ist zusätzlich zur Webseitenbestätigung eine E-Mail nötig? Wie werden Speicher-/Übermittlungsfehler reproduzierbar ausgelöst?
- **Kontoabläufe / F-09.4:** Welche Registrierungs-, Passwortzurücksetzungs- und Löschabläufe werden geprüft? Was geschieht nach einer Kontolöschung mit bestehenden Anfragen und PDFs?
- **UAT-05 / F-08, F-10:** Welche zusätzlichen Detailfelder über den Datenmodellentwurf hinaus werden benötigt? Wie wird das Löschen bereits verwendeter Optionen behandelt, ohne historische Anfragewerte zu verlieren?
- **UAT-06 / F-11:** Welche Angaben dürfen Admins ändern, und wie wirken sich Änderungen auf Anfrage und PDF aus? Welche Daten werden manuell nach AMS-ERP übertragen, und welche ERP-Testumgebung oder alternative Prüfmethode steht bereit? Werden die vorgeschlagenen Bearbeitungszustände und die Markierung der manuellen ERP-Übernahme bestätigt?
- **UAT-07 / Q-01 bis Q-03:** Welche konkreten Testgeräte, Mindestansichtsgrößen und Browser-/Betriebssystemkombinationen werden eingesetzt? Wie viele repräsentative Nutzer testen ohne Anleitung, und welches Erfolgskriterium gilt?
- **UAT-08 / Q-07:** Welches konkrete Backup- und Wiederherstellungsverfahren, Backupintervall, welche Aufbewahrung, maximale Wiederherstellungszeit und welcher zulässige Datenverlust gelten?
- **UAT-09 / Q-05:** Welcher Zeitgrenzwert gilt unter welchen Geräte-, Netzwerk- und Datenbedingungen? Wie viele Messläufe erfolgen, und wie werden die Ergebnisse ausgewertet?
- **Datenschutz / Q-08:** Welche vorgeschlagenen Aufbewahrungs-, Lösch- und Hinweispflichten werden bestätigt, einschließlich des Umgangs mit Backup-Daten?
- **Homepage-Einstieg / F-13.1:** Welcher konkrete Link oder Navigationseintrag öffnet den Konfigurator? Welche URL dient zur Prüfung dieses Einstiegs?
- **Product Goal, Abschnitt 4:** Welche Vergleichsfälle, Messgrenzen, Durchlaufzahlen, Ausgangswerte und Verbesserungsziele gelten für den Aufwandsvergleich? Welcher Abnahmetermin gilt?
