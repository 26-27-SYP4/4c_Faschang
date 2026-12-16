# Offene Fragen und Antwortvorschläge

Hier stehen nur ausstehende Entscheidungen und fehlende Nachweise. Für den fachlichen Umfang gelten [Product Goal](../Product-Goal.md) und [Projektübersicht](../Anforderungsdokument.md), für die technische Umsetzung das [Solution Design](../Solution-Design.md). Die [Sprint-2-Beispiele](../Sprint-2.md) gelten ausschließlich für die Demo. Vorschläge in dieser Datei benötigen noch eine Bestätigung.

## Product-Goal.md – Abschnitt 5

Die offenen Punkte zur Kombination, Preisberechnung einschließlich Lieferkosten, PDF und Homepage sind unten bei F-02, F-04, F-07 und F-13 zusammengefasst. Abnahmetermin und messbare Ziele stehen bei UAT-14 und den zugehörigen Qualitätsmerkmalen.

## Funktionale Anforderungen

| Bezug | Noch zu klären | Grundlage oder Vorschlag |
|---|---|---|
| F-01.2, F-01.3 | Welche realen Optionen sind je Kategorie freigegeben? Wo gelten Pflicht-, Mehrfach- und Abwahl? | Die vier Kategorien stehen fest. Die Demo-Auswahlregeln gelten nur für Sprint 2. |
| F-02.1 | Welche Einschränkungen bestätigt Faschang für reale Produkte? Gibt es ausdrücklich keine? | Für jede reale Regel erlaubte und gegebenenfalls verbotene Kombinationen anfordern. Die Testregeln R1 und R2 sind keine Firmenvorgaben. |
| F-03.1 | Welche Bauteile werden sichtbar dargestellt? Welche transparenten Bilder und Referenzansichten stehen bereit? | Die erste Umsetzung verwendet 2D-Bildschichten in fester Perspektive. |
| F-04.2, F-10.2 | Welche Komponentenpreise, Währungen, Netto-/Bruttopreise, Steuer- und Rundungsregeln gelten für Privatkunden in Österreich, Deutschland und der Schweiz? Welche Lieferkosten oder Zuschläge sind einzurechnen? | Die Berechnung erfolgt im Backend. Bei einer Preisänderung seit der Zusammenfassung gilt der Ablauf im Solution Design, Abschnitt 4.1. |
| F-06.1 | Welche Kontaktfelder sind verpflichtend? | Die Firma muss die Feldliste bestätigen. |
| F-06.4 | Ist zusätzlich zur Webbestätigung eine E-Mail nötig? Falls ja, welcher Dienst und Absender werden verwendet? | Versand erst nach Bestätigung ergänzen. |
| F-07.2, F-11.4 | Welche Kontakt- und Preisangaben müssen einzeln im PDF stehen und welche weiteren Angaben benötigt der Vertrieb für AMS-ERP? | Die vollständige Auswahl und die unverbindliche Kennzeichnung sind festgelegt. Als zusätzliche Felder kommen Anfragekennung und Zeitpunkt infrage. |
| F-07, F-09.2 | Wie bleiben PDFs abrufbar und versioniert? Ist die QuestPDF-Lizenzberechtigung vor Produktivbetrieb geklärt? | Dateispeicherung oder reproduzierbare Erzeugung aus dem historischen Stand prüfen. |
| F-08, F-10.5 | Welche Lösch- oder Archivierungsregel gilt für bereits verwendete Optionen? | Das Solution Design empfiehlt Deaktivieren. Historische Bezeichnungen und Preise müssen erhalten bleiben. |
| F-09.4 bis F-09.6 | Welche Bestätigungsschritte gelten jeweils für Registrierung, Passwortzurücksetzung und Kontolöschung? Was geschieht nach Löschung mit Anfragen und PDFs? | Die Datenfolgen vor Umsetzung der Löschung mit Q-08 abstimmen. |
| F-10.4 | Welche zusätzlichen Felder benötigt die Optionspflege über den Datenmodellentwurf hinaus? | Zusätzliche Detailangaben mit der Firma abstimmen. |
| F-11.3 | Welche Felder dürfen Mitarbeiter ändern? Wie werden Korrekturen zur ursprünglichen Anfrage und zum PDF dokumentiert? Welche Notizen, Zuweisungen, Statuswerte und Übergänge sind vorgesehen? | Die Statusliste in Abschnitt 4.3 des Solution Designs ist ein Vorschlag. Die manuelle Kennzeichnung der ERP-Übernahme gemäß F-11.5 steht fest. |
| F-13.1 | Welcher Anbieter, welches Budget, welche Domain oder welcher Pfad und welcher Navigationseintrag sind für den Produktivbetrieb vorgesehen? | Die im [README](../../README.md) dokumentierte Railway-URL dient der Testumgebung. |

## Qualitätsanforderungen und technische Entscheidungen

| Bezug | Noch zu klären |
|---|---|
| Q-01, Q-03, UAT-07 | Welche Mindestansichtsgrößen und Testgeräte verwenden wir? Welche Betriebssysteme kombinieren wir mit den vier vorgegebenen aktuellen Browsern? |
| Q-02, UAT-12 | Wie viele repräsentative Nutzer testen ohne Anleitung und welches Erfolgskriterium gilt? |
| Q-05, UAT-09 | Welche Zeitgrenzen gelten für Preis und Vorschau? Mit welchen Geräten, Netzbedingungen, Daten, Durchlaufzahlen und Auswertungsmethoden messen wir? |
| Q-07, TECH-04 | Welches automatische Sicherungsintervall, welche Aufbewahrung, maximale Wiederherstellungszeit und welcher zulässige Datenverlust gelten? Wie wird in der Testumgebung wiederhergestellt? |
| Q-08, TECH-03 | Welche Zwecke, Datenfelder, Hinweise, Aufbewahrungsfristen und Löschregeln einschließlich Backups werden bestätigt? |
| Solution Design, Abschnitte 1 und 7 | Welche PostgreSQL-Hauptversion wird vor der ersten Migration für lokale und gehostete Datenbanken festgelegt? Wird die Empfehlung für ASP.NET Core Identity mit HttpOnly-Cookies übernommen? Wird eine zusätzliche UI-Bibliothek benötigt? |

## Abnahmetests.md – ausführlicher Testplan aus PR #31

Die fachlichen Fragen stehen einmalig bei den zugehörigen Anforderungen. Für die [Abnahmetests](Abnahmetests.md) fehlen darüber hinaus folgende konkrete Testmittel und Vereinbarungen.

| Test | Noch zu klären |
|---|---|
| UAT-01 | Welche freigegebenen Beispielkonfigurationen, Regelbeispiele und Referenzbilder belegen F-01 bis F-03 außerhalb der Demo? |
| UAT-02 | Welche unabhängig berechneten Sollpreise gelten für die vereinbarten Testfälle je Land? |
| UAT-03 | Wie lösen wir PDF-, Speicher- und Übermittlungsfehler kontrolliert und reproduzierbar aus? |
| UAT-05 | Welche Beispieloptionen decken die zusätzlichen Detailfelder und die bestätigte Löschregel ab? |
| UAT-06 | Welche AMS-ERP-Testumgebung oder alternative Prüfmethode ohne produktive Anlage ist verfügbar? |
| UAT-10 | Welche Testkonten und vorhandenen Anfragen mit PDFs bilden die bestätigten Kontoabläufe und Löschfolgen ab? |
| UAT-13 | Über welche tatsächliche Homepage-URL wird der vereinbarte Einstieg geprüft? |
| UAT-14, Product Goal Abschnitt 4 | Welche Beratungsfälle, Messgrenzen, Durchlaufzahlen und Ausgangsaufwände sind vergleichbar? Welche Verbesserung und welcher Abnahmetermin werden vereinbart? |
