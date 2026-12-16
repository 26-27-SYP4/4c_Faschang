# Fragen.md

## 1. Fragen für das Team

### Funktionale Anforderungen

| Bezug | Offene Frage |
|---|---|
| F-06.4 | Falls ein E-Mail-Versand erforderlich ist, welcher Dienst und Absender werden verwendet? |
| F-07, F-09.2 | Wie bleiben PDFs abrufbar und versioniert? Werden diese gespeichert oder aus dem historischen Datenstand erneut erzeugt? |

### Qualitätsanforderungen und technische Entscheidungen

| Bezug | Offene Frage |
|---|---|
| Q-01, Q-03 | Welche Mindestansichtsgrößen und Testgeräte verwenden wir? |
| Q-01, Q-03 | Welche Betriebssysteme kombinieren wir mit den vier vorgegebenen aktuellen Browsern? |
| Q-02 | Wie viele repräsentative Nutzer testen ohne Anleitung und welches Erfolgskriterium gilt? |
| Q-05 | Welche Zeitgrenzen gelten für Preis und Vorschau? |
| Q-05 | Mit welchen Geräten, Netzbedingungen, Daten, Durchlaufzahlen und Auswertungsmethoden messen wir? |
| Q-07 | Wie wird die Wiederherstellung in der Testumgebung durchgeführt? |
| Solution Design | Welche PostgreSQL-Hauptversion wird vor der ersten Migration für lokale und gehostete Datenbanken festgelegt? |
| Solution Design | Wird die Empfehlung für ASP.NET Core Identity mit HttpOnly-Cookies übernommen? |
| Solution Design | Wird eine zusätzliche UI-Bibliothek benötigt? |

### Abnahmetests

| Bezug | Offene Frage |
|---|---|
| UAT-03 | Wie lösen wir PDF-, Speicher- und Übermittlungsfehler kontrolliert und reproduzierbar aus? |
| UAT-05 | Welche Beispieloptionen decken die zusätzlichen Detailfelder und die bestätigte Löschregel ab? |
| UAT-10 | Welche Testkonten und vorhandenen Anfragen mit PDFs bilden die bestätigten Kontoabläufe und Löschfolgen ab? |
| UAT-14 | Welche Beratungsfälle, Messgrenzen und Durchlaufzahlen sind vergleichbar? |

---

## 2. Fragen für den Kunden (Faschang)

### Funktionale Anforderungen

| Bezug | Offene Frage |
|---|---|
| F-01.2, F-01.3 | Welche realen Optionen sind je Kategorie freigegeben? Wo gelten Pflicht-, Mehrfach- und Abwahl? |
| F-02.1 | Welche Einschränkungen gelten für reale Produkte? Gibt es ausdrücklich keine? |
| F-03.1 | Welche Bauteile werden sichtbar dargestellt? Welche transparenten Bilder und Referenzansichten stehen bereit? |
| F-04.2, F-10.2 | Welche Komponentenpreise, Währungen, Netto-/Bruttopreise, Steuer- und Rundungsregeln gelten für Privatkunden in Österreich, Deutschland und der Schweiz? |
| F-04.2, F-10.2 | Welche Lieferkosten oder Zuschläge sind einzurechnen? |
| F-06.1 | Welche Kontaktfelder sind verpflichtend? |
| F-06.4 | Ist zusätzlich zur Webbestätigung eine E-Mail nötig? |
| F-07.2, F-11.4 | Welche Kontakt- und Preisangaben müssen einzeln im PDF stehen und welche weiteren Angaben benötigt der Vertrieb für AMS-ERP? |
| F-07, F-09.2 | Ist die QuestPDF-Lizenzberechtigung vor Produktivbetrieb geklärt? |
| F-08, F-10.5 | Welche Lösch- oder Archivierungsregel gilt für bereits verwendete Optionen? |
| F-09.4 bis F-09.6 | Welche Bestätigungsschritte gelten jeweils für Registrierung, Passwortzurücksetzung und Kontolöschung? |
| F-09.6 | Was geschieht nach Löschung mit Anfragen und PDFs? |
| F-10.4 | Welche zusätzlichen Felder benötigt die Optionspflege über den Datenmodellentwurf hinaus? |
| F-11.3 | Welche Felder dürfen Mitarbeiter ändern? |
| F-11.3 | Wie werden Korrekturen zur ursprünglichen Anfrage und zum PDF dokumentiert? |
| F-11.3 | Welche Notizen, Zuweisungen, Statuswerte und Übergänge sind vorgesehen? |
| F-13.1 | Welcher Anbieter, welches Budget, welche Domain oder welcher Pfad und welcher Navigationseintrag sind für den Produktivbetrieb vorgesehen? |

### Qualitätsanforderungen

| Bezug | Offene Frage |
|---|---|
| Q-07 | Welches automatische Sicherungsintervall, welche Aufbewahrung, maximale Wiederherstellungszeit und welcher zulässige Datenverlust gelten? |
| Q-08 | Welche Zwecke, Datenfelder, Hinweise, Aufbewahrungsfristen und Löschregeln einschließlich Backups werden bestätigt? |

### Abnahmetests und Projektziele

| Bezug | Offene Frage |
|---|---|
| UAT-01 | Welche freigegebenen Beispielkonfigurationen, Regelbeispiele und Referenzbilder belegen F-01 bis F-03 außerhalb der Demo? |
| UAT-02 | Welche unabhängig berechneten Sollpreise gelten für die vereinbarten Testfälle je Land? |
| UAT-06 | Welche AMS-ERP-Testumgebung oder alternative Prüfmethode ohne produktive Anlage ist verfügbar? |
| UAT-13 | Über welche tatsächliche Homepage-URL wird der vereinbarte Einstieg geprüft? |
| UAT-14 | Welche Ausgangsaufwände sind für die bisherigen Beratungsfälle anzusetzen? |
| UAT-14 | Welche Verbesserung und welcher Abnahmetermin werden vereinbart? |

---

## Zusammenfassung

| Zuständigkeit | Anzahl |
|---|---:|
| Team | 15 |
| Kunde | 25 |
| **Gesamt** | **40** |
