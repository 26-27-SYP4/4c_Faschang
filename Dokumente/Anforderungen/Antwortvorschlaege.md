# Antwortvorschläge zu den Anforderungsfragen

**Arbeitsstand:** Branch `19-offene-fragen-bezüglich-dem-anforderungsdokument-klären`  
**Bewertung:** „Vollständig“ bedeutet, dass die vorhandenen Projektunterlagen eine inhaltlich vollständige Antwort tragen. „Teilweise“ bedeutet, dass ein sinnvoller Vorschlag möglich ist, aber eine Firmen- oder Teamentscheidung fehlt. „Kein Antwortvorschlag“ bedeutet, dass die erforderlichen Fakten im Repository fehlen.

Die Vorschläge sind Arbeitsgrundlagen und keine bestätigten Geschäftsentscheidungen. Die Projektunterlagen nennen konkrete Optionen, Preise, Kontaktdaten und Fristen nur teilweise; solche Werte werden daher nicht erfunden.

## Dokument: Anforderungsdokument.md

| Frage / offener Punkt | Einstufung | Antwortvorschlag und Beleg |
|---|---|---|
| Welche grundsätzlichen Funktionen und Abgrenzungen gelten? | Vollständiger Antwortvorschlag | Der Konfigurator unterstützt Auswahl, Vorschau, Preisberechnung, Anfrage, PDF-Konfigurationsübersicht sowie Kunden- und Adminfunktionen. Onlinezahlung, automatische AMS-ERP-Anbindung, Herstellung, Lager, Lieferung und Rechnungslegung sind ausgeschlossen. Beleg: Ziel und Umfang sowie Ablauf im Anforderungsdokument und Product Goal, Abschnitte 3.1 und 3.3. |
| Welche Nutzerrollen und Anfrageberechtigung gelten? | Vollständiger Antwortvorschlag | Besucher dürfen konfigurieren, aber nicht absenden. Kunden müssen angemeldet sein; Admin/Vertrieb verwalten Optionen, Preise und Anfragen. Kontoabläufe und genaue Bearbeitungsrechte bleiben getrennte offene Fragen. Beleg: F-09.3 bis F-09.6 und F-11.3. |
| Welche offenen Punkte sind noch zentral? | Teilweiser Antwortvorschlag | Die offenen Themen lassen sich nach Optionskatalog, Kombinationsregeln, Preisen, Kontaktfeldern, Konten, PDF, Anfragebearbeitung, Hosting/Homepage, Qualitätsmessung und Abnahme gliedern. Konkrete Werte und Firmenentscheidungen fehlen noch. Beleg: die nach Quelldokument gegliederten Fragen in dieser Datei und die offenen Messvorgaben in Qualitaetsanforderungen.md. |

## Dokument: Funktionale-Anforderungen.md

| Frage / ID | Einstufung | Antwortvorschlag und Beleg |
|---|---|---|
| F-01.2/F-01.3: Welche konkreten Optionen und Pflichtauswahlen; Mehrfachwahl? | Teilweise | Kategorien sind Grundkorpus, Seitenwände, Dach und Zubehör. Optionen kommen aus dem freigegebenen, aktiven Katalog; für jede Kategorie sind Pflicht- und Mehrfachauswahl im Katalog festzulegen. Konkrete Produktoptionen fehlen. Beleg: F-01.1–F-01.3 und Product Goal 3.1. |
| F-02.1: Welche Komponenten schließen sich aus? | Kein Antwortvorschlag | Das Solution Design sieht Prüfung nur bei fachlich bestätigten Einschränkungen vor; konkrete Regeln oder Beispiele sind nicht dokumentiert. Das Unternehmen muss erlaubte/verbotene Kombinationen nennen oder bestätigen, dass keine Einschränkungen gelten. |
| F-03.1: Welche Teile und Assets zeigt die 2D-Vorschau? | Teilweise | Geplant ist eine 2D-Vorschau mit transparenten Bildschichten in fester Perspektive; die gewählten Bauteile sollen sichtbar sein. Welche Teile und konkreten Bilddateien verfügbar sind, ist offen. Beleg: Solution Design, Tech Stack, Ofenvorschau; Product Goal 1.2 weist nur technische Zeichnungen für den Grundkorpus aus. |
| F-04.2/F-10.2: Währung, Preisbasis, Steuer, Rundung, Lieferkosten/Zuschläge? | Teilweise | Preise werden aus den hinterlegten Komponentenpreisen berechnet und müssen für Privatkunden in Österreich, Deutschland und der Schweiz nach vereinbarten Länderregeln entstehen; der angezeigte Preis bleibt unverbindlich. Währung, Netto/Brutto, Steuerbehandlung, Rundung, konkrete Länderfälle und Lieferkosten brauchen Firmenbestätigung. Beleg: F-04, Product Goal 1.4 und 3.1, Solution Design 3.2. |
| F-06.1: Welche Kontaktdaten sind Pflicht? | Kein Antwortvorschlag | Es ist nur festgelegt, dass die Firma die Pflichtfelder bestimmt. Feldliste fehlt. Firma soll notwendige Kontaktfelder und optionale Felder benennen. Beleg: F-06.1/F-06.2. |
| F-06.4: Webseite oder zusätzlich E-Mail? | Teilweise | Ein eindeutiger Erfolgshinweis auf der Webseite ist vorgesehen. Ein zusätzlicher E-Mail-Versand ist im Solution Design als offene Entscheidung geführt und benötigt außerdem Dienst/Absender. Vorschlag: zunächst Webbestätigung als Mindestverhalten; E-Mail nur nach expliziter Bestätigung ergänzen. Beleg: F-06.4 und Solution Design, offene Entscheidung E-Mail-Versand. |
| F-07.2: Welche PDF-Angaben? | Teilweise | Mindestvorschlag: Anfragekennung und -zeitpunkt, Kontaktdaten, gewählte Komponenten, gespeicherte Preise/Preisstand und Gesamtsumme; Kennzeichnung als unverbindliche Konfigurationsübersicht, kein offizielles Angebot. Das ergibt sich aus Anfrage- und Preisumfang sowie manueller ERP-Übergabe. Firma muss erforderliche ERP-Felder und Kontaktangaben bestätigen. Beleg: F-06.3, F-07.1–F-07.3, F-08, F-11.4, Solution Design 4.1/4.2. |
| F-08.1/F-10.5: Löschen genutzter Optionen? | Teilweise | Bereits verwendete Optionen sollen vorzugsweise deaktiviert statt gelöscht werden; historische Anfragewerte und Preise bleiben als damalige Werte erhalten. Noch festzulegen ist, ob ein Löschen technisch gesperrt, als Archivieren umgesetzt oder nur für ungenutzte Optionen erlaubt wird. Beleg: F-08.1/F-08.2 und Solution Design, Datenmodell. |
| F-09.4 bis F-09.6: Registrierung, Passwortreset, Löschung und bestehende Daten? | Teilweise | Geplant sind Registrierung, Passwortzurücksetzung und Kontolöschung; Anmeldung ist für Anfragen zwingend, Gastanfragen sind ausgeschlossen. Für bestehende Anfragen/PDFs nach Löschung gibt es keine bestätigte Regel. Vorschlag: erst Regel für Datenbezug und Aufbewahrung festlegen, dann Kontoaktionen implementieren. Beleg: F-09.3 bis F-09.6, Solution Design, offene Entscheidung Kontoabläufe. |
| F-10.4: zusätzliche Optionsfelder? | Teilweise | Datenmodell nennt Kategorie, Bezeichnung, Beschreibung/Details, Preis, Vorschaubild und Aktivstatus; weitere Felder nur bei fachlichem Bedarf ergänzen. Welche zusätzlichen Angaben gebraucht werden, muss die Firma bestimmen. Beleg: F-10.4 und Solution Design, Datenmodell. |
| F-11.3: Bearbeitungsumfang, Originaldaten/PDF, Notizen/Zuweisung und Statusübergänge? | Teilweise | Vorgeschlagene Statuswerte im Solution Design: Neu, In Bearbeitung, In AMS-ERP übernommen, Abgeschlossen. Die Anfrage soll die ursprüngliche Konfiguration und Preiswerte behalten; Änderungen an Kundeneingaben sollten nachvollziehbar getrennt werden. Welche Admin-Felder, Notizen, Zuweisungen und Übergänge erlaubt sind, muss das Unternehmen bestätigen. Beleg: F-08, F-11.3, Solution Design 4.3 und offene Entscheidung Bearbeitungsstatus. |
| F-11.5: ERP-Übernahme markieren? | Teilweise | Das Solution Design schlägt eine manuelle Markierung „In AMS-ERP übernommen“ vor; ein automatischer Abgleich ist ausgeschlossen. Vorschlag: Markierung samt Zeitpunkt und bearbeitendem Admin speichern, falls das Team diesen Status bestätigt. Beleg: F-11.5 und Solution Design 4.3. |
| F-13.1: Produktivhosting, Domain/Pfad, Homepage-Einstieg? | Teilweise | Für Tests ist Railway vorgesehen; Produktivhosting, Domain und Homepage-Einbindung sind offen. Eine konkrete URL oder Navigation ist nicht dokumentiert. Firma muss Hosting/Domain und gewünschten Einstieg festlegen; danach Link über den vereinbarten Menüpunkt oder Unterpfad einbinden. Beleg: Solution Design 1.1/7 und README „Gemeinsame Testversion auf Railway“. |

## Dokument: Qualitätsanforderungen.md

| Frage / ID | Einstufung | Antwortvorschlag und Beleg |
|---|---|---|
| Q-01: Mindestansichtsgrößen und Testgeräte? | Teilweise | Desktop, Tablet und Smartphone sind als Ziel gesetzt. Konkrete Geräte und Mindestbreiten fehlen; Team soll repräsentative Geräte/Ansichtsgrößen vor UAT festlegen. Beleg: Q-01, Product Goal 3.4. |
| Q-02: Zahl der Testpersonen und Erfolgskriterium? | Kein Antwortvorschlag | Nutzer sollen ohne Anleitung testen, aber weder Anzahl noch messbares Kriterium ist belegt. Team muss Zielgruppe, Anzahl und Bestehensregel vereinbaren. Beleg: Q-02. |
| Q-03: ältere Versionen/Betriebssystemkombinationen? | Teilweise | Aktuelle Chrome-, Safari-, Firefox- und Edge-Versionen bilden die Basis. Ältere Versionen und Betriebssystemmatrix bleiben offen; Vorschlag: aktuelle stabile Versionen auf vereinbarten Betriebssystemen testen und Versionen protokollieren. Beleg: Q-03 und README. |
| Q-04: Schutz von Anmeldung und Rollen? | Vollständiger Antwortvorschlag | Passwörter sicher hashen, HTTPS und serverseitige Rollen-/Objektberechtigungen verwenden; Kunden sehen nur eigene Anfragen/Dokumente, Admin-Funktionen erfordern Adminrolle. Bei Cookie-Anmeldung HttpOnly und CSRF-Schutz; Angular Guards sind kein Ersatz für Backend-Prüfung. Beleg: Q-04 und Solution Design 1.1/5. ASP.NET Core Identity ist Empfehlung, keine bestätigte Pflicht. |
| Q-05: maximale Reaktionszeit und Messbedingungen? | Kein Antwortvorschlag | Gewünscht ist Aktualisierung ohne merkliche Verzögerung, doch Zielwert, Gerät, Netzwerk, Daten und Messmethode fehlen. Team muss Grenzwert und reproduzierbare Bedingungen definieren. Beleg: Q-05 und UAT-09. |
| Q-06: Wartbarkeit/Optionenpflege? | Vollständiger Antwortvorschlag | Backend modular auf .NET, Admins pflegen Optionen/Preise ohne Codeänderung. Tech- und Modulaufteilung sind im Solution Design beschrieben. Priorität bleibt laut Dokument ein Vorschlag. Beleg: Q-06 und Solution Design 1/2. |
| Q-07: Backupparameter? | Teilweise | Automatisierte Sicherung und Wiederherstellung sind gefordert; vor Produktivbetrieb soll eine Wiederherstellung geprüft werden. Intervall, Aufbewahrung, maximale Wiederherstellungszeit und zulässiger Datenverlust müssen festgelegt werden. Beleg: Q-07, Solution Design 1.1 und Abschnitt 7. |
| Q-08: Aufbewahrung, Löschung und Nutzerhinweise? | Kein Antwortvorschlag | Es gibt nur das Ziel, Kontakt- und Kontodaten projektbezogen und geschützt zu verarbeiten. Konkrete Dauer, Löschabläufe, Hinweise und Backupbehandlung fehlen; Umfang muss fachlich festgelegt werden. Beleg: Q-08 und die ausgelagerte Datenschutzfrage zu TECH-03. |

## Dokument: Abnahmetests.md

Die Test-IDs beziehen sich auf den ausführlichen Testplan aus PR #31. Der frühere Backup-Test UAT-08 wird dort als TECH-04 geführt.

| Frage / Test | Einstufung | Antwortvorschlag und Beleg |
|---|---|---|
| UAT-01: Optionen, Pflichtwahlen, Kombinationen, Assets? | Teilweise | Teste die vier Kategorien, aktive Optionen und die 2D-Vorschau; ungültige Kombinationen nur, falls fachlich bestätigt. Konkrete Testkonfigurationen, Assets und Regeln müssen bereitgestellt werden. Beleg: UAT-01, F-01–F-03, Solution Design. |
| UAT-02: Preisregeln und unabhängige Sollpreise? | Teilweise | Testfälle sollten mindestens bestätigte Konfigurationen für Privatkunden in AT/DE/CH abdecken und gegen unabhängig berechnete Sollwerte geprüft werden. Länderregeln und Sollpreise fehlen. Beleg: UAT-02, Product Goal 1.4 und F-04. |
| UAT-03: Pflichtfelder, PDF-Felder, Mail, Fehlerfälle? | Teilweise | Erfolgreiche Anfrage und PDF sowie sichtbare Webbestätigung und Fehlerbehandlung testen. Pflichtfelder und PDF-Feldliste müssen bestätigt werden; E-Mail bleibt optional/offen. Fehler kann nach Umsetzung über kontrollierten API-/Speicherfehler geprüft werden, konkrete Testmethode ist festzulegen. Beleg: UAT-03, F-06/F-07, Solution Design 4.1. |
| UAT-10 / F-09.4 bis F-09.6: Welche Testfälle und Datenfolgen? | Teilweise | Registrierung, Passwortreset und Löschantrag sind die vorgesehenen Flows; Kontolöschung muss zusätzlich mit vorhandenen Anfragen/PDFs geprüft werden. Deren Behandlung ist noch zu entscheiden. Beleg: F-09.4 bis F-09.6, UAT-10 und Solution Design, Kontoabläufe. |
| UAT-05: Optionsfelder und Löschen historischer Optionen? | Teilweise | Prüfe Pflege der festgelegten Felder und dass alte Anfragen ihre gespeicherten Werte behalten. Option deaktivieren statt löschen ist die Designempfehlung; Regeln für Löschen/Archivieren und zusätzliche Felder bedürfen Bestätigung. Beleg: UAT-05, F-08/F-10, Solution Design Datenmodell. |
| UAT-06: Bearbeitungsumfang, ERP-Daten, Testmöglichkeit und Status? | Teilweise | Admin öffnet Anfrage/PDF und überträgt vereinbarte Daten manuell in AMS-ERP; Webapp stellt kein offizielles Angebot und keine automatische Schnittstelle bereit. Welche Felder, Statusübergänge und ERP-Testmöglichkeit verwendet werden, ist offen. Beleg: UAT-06, F-11 und Solution Design 4.2/4.3. |
| UAT-07 / UAT-12: Geräte, Browsermatrix, Nutzerzahl/Erfolg? | Teilweise | Desktop/Tablet/Smartphone sowie aktuelle Chrome, Safari, Firefox und Edge testen; konkrete Geräte, Versionen, Ansichtsgrößen und Usability-Kennzahl sind offen. Beleg: UAT-07, Q-01–Q-03. |
| TECH-04: Backupverfahren und Zielwerte? | Teilweise | Backup erstellen, in vorgesehener Testumgebung wiederherstellen und Beispieldaten vergleichen. Intervall, Aufbewahrung, RTO/RPO und genauer Ablauf müssen vor dem Test vereinbart werden. Beleg: TECH-04, Q-07, Solution Design 1.1/7. |
| UAT-09: Preisreaktion messen? | Kein Antwortvorschlag | Messung ist vorgesehen, aber Grenzwert, Testgerät, Netzwerk, repräsentative Daten, Laufanzahl und Auswertung sind nicht festgelegt. Diese Bedingungen müssen gemeinsam bestimmt werden. Beleg: UAT-09/Q-05. |
| TECH-03 / Q-08: Aufbewahrung/Löschung bestätigen? | Kein Antwortvorschlag | Projektdokumente enthalten keine bestätigte Frist oder Löschregel. Es braucht eine fachliche Entscheidung einschließlich Backups und Nutzerhinweisen. Beleg: Q-08 und Solution Design Abschnitt 7. |
| UAT-13 / F-13.1: Link/URL? | Teilweise | Der Konfigurator soll über einen vereinbarten Homepage-Link erreichbar sein; konkrete Domain, URL und Menüposition fehlen. Railway-URL ist nur für die Testumgebung vorgesehen und derzeit nicht eingerichtet. Beleg: F-13.1, README, Solution Design 7. |
| UAT-14 / Product Goal Abschnitt 4: Vergleichsmessung und Abnahmetermin? | Kein Antwortvorschlag | Die Ziele benennen die zu messenden Ergebnisse, aber weder Ausgangswerte, Stichprobe, Verbesserungsziel noch Termin. Team/Firma müssen diese Werte vereinbaren. Beleg: Product Goal Abschnitte 4/5. |

## Ergebnis und Grenzen

Die stärksten vollständigen Vorschläge betreffen den Projektumfang, die Anmeldungspflicht, die technische Sicherheitsbasis und den modularen Stack. Die meisten offenen Punkte betreffen fachliche Bestätigungen oder messbare Zielwerte, die in den Projektdateien nicht stehen. Die Antworten oben sind daher Vorschläge zur Klärung und dürfen erst nach Bestätigung als verbindliche Anforderungen gelten.

Geprüfte Dokumente: `Dokumente/Anforderungsdokument.md`, `Dokumente/Product-Goal.md`, `Dokumente/Solution-Design.md`, `Dokumente/Anforderungen/Funktionale-Anforderungen.md`, `Dokumente/Anforderungen/Qualitaetsanforderungen.md`, `Dokumente/Anforderungen/Abnahmetests.md` sowie `README.md` als Kontext für Testumgebung und Browser/Build-Aussagen.

## Ausgelagerte Fragen aus den Anforderungsdokumenten

Die folgenden Listen bewahren die ursprünglichen IDs. Für die Sprintplanung gilt heute: Registrierung F-09.4, Passwortzurücksetzung F-09.5, Kontolöschung F-09.6. Das Deaktivieren und Löschen von Optionen ist von F-10.1 nach F-10.5 verschoben.

### Product-Goal.md – Abschnitt 5

- Gibt es Komponenten, die nicht miteinander kombiniert werden dürfen?
- Welche Preis- und Steuerregeln muss der Konfigurator für Privatkunden in Österreich, Deutschland und der Schweiz berücksichtigen?
- Welche Angaben muss die PDF-Konfigurationsübersicht enthalten?
- Müssen Lieferkosten mit eingerechnet werden?
- Wie wird der Konfigurator technisch in die bestehende Homepage eingebunden?
- Welcher Abnahmetermin und welche messbaren Zielwerte werden vereinbart?

### Funktionale-Anforderungen.md – offene Fragen nach Anforderungs-ID

- **F-01.2 / F-01.3:** Welche konkreten Optionen und Pflichtauswahlen gibt es je Kategorie? Welche Optionen dürfen mehrfach ausgewählt oder abgewählt werden?
- **F-02.1:** Gibt es Komponenten, die nicht miteinander kombiniert werden dürfen? Wenn ja, welche Kombinationen sind erlaubt oder ausgeschlossen?
- **F-03.1:** Welche Komponenten sollen in der vorgesehenen 2D-Vorschau sichtbar sein, und welche transparenten Bauteilbilder stehen dafür zur Verfügung?
- **F-04.2 / F-10.2:** Welche Währung, Rundungs-, Netto-/Bruttopreis- und Steuerregeln gelten für Privatkunden in Österreich, Deutschland und der Schweiz? Werden Lieferkosten oder weitere Zuschläge einberechnet?
- **F-06.1:** Welche Kontaktdaten sind Pflichtfelder?
- **F-06.4:** Reicht eine Bestätigung auf der Webseite oder soll zusätzlich eine E-Mail versendet werden?
- **F-07.2:** Welche Angaben muss das PDF enthalten?
- **F-08.1 / F-10.1:** Wie wird das Löschen bereits in einer Anfrage verwendeter Optionen behandelt? Der Erhalt historischer Bezeichnungen und Preise ist bereits festgelegt.
- **F-09.4:** Welche Abläufe sollen für Registrierung, Passwortzurücksetzung und Kontolöschung gelten? Was geschieht nach der Kontolöschung mit bestehenden Anfragen und PDFs?
- **F-10.4:** Welche zusätzlichen Detailangaben sollen Admins über Kategorie, Bezeichnung, Preis, Vorschaubild und Aktivstatus aus dem Datenmodellentwurf hinaus pflegen können?
- **F-11.3:** Welche Angaben dürfen Admins an einer Anfrage bearbeiten, und wie wirken sich Änderungen auf die ursprünglichen Angaben und das PDF aus? Welche internen Notizen oder Zuweisungen werden benötigt? Werden die vorgeschlagenen Bearbeitungszustände aus dem Solution Design übernommen, und welche Übergänge sind erlaubt?
- **F-11.5:** Soll die manuelle Übernahme nach AMS-ERP in der Webapp als erledigt markiert werden können?
- **F-13.1:** Welches Produktivhosting, welche Domain bzw. welcher Unterpfad und welcher Navigationseintrag werden für die Einbindung in die bestehende Homepage verwendet?

### Abnahmetests.md – ursprünglicher Kurzplan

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

### Qualitätsanforderungen.md

Es gibt keine separaten Fragenlisten. Noch offene Messwerte stehen direkt bei den zugehörigen Q-Anforderungen und bleiben dort als offene Messvorgaben gekennzeichnet.


### Abnahmetests.md – ausführlicher Testplan aus PR #31

Diese Fragen gehören zum aktuellen Testplan. Der vorherige Abschnitt zum Kurzplan bewahrt die ursprünglich ausgelagerten Formulierungen; bei der Durchführung gelten die Test-IDs des ausführlichen Plans.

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
