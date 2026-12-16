# Qualitätsanforderungen

[Dokumentübersicht und Kennzeichnung der Anforderungen](../Anforderungsdokument.md#dokumente-und-kennzeichnung)

Q-01 bis Q-07 setzen die festgelegten Qualitätsziele aus dem [Product Goal](../Product-Goal.md) um. Die vorgeschlagenen Prioritäten betreffen nur die Planung. Offene Messwerte und Testbedingungen begrenzen den Abnahmenachweis. Bereits festgelegte Anforderungen gelten auch vor der Festlegung dieser Werte.

Technische Festlegungen stehen im [Solution Design](../Solution-Design.md), Angaben zur Entwicklungs- und Testumgebung im [README](../../README.md). Bereits beschriebene Festlegungen werden nicht erneut als offene Fragen geführt. Bei Q-08 gelten die Schutzmaßnahmen aus Q-04 bereits. Die ergänzenden Datenschutzregeln sind ein Vorschlag.

## Welche Prüfungen gehören zum Auftrag?

Für jede Änderung die passenden Zeilen kombinieren. Die rechte Spalte grenzt ein, was mit einem Entwicklungsstand bereits überprüfbar ist. Für eine vollständige Abnahme gelten die unten verlinkten Tests.

| Änderung | Bezug | Prüfung während der Umsetzung |
|---|---|---|
| Bedienoberfläche | Q-01, Q-02, Q-03 | Geänderten Ablauf mit schmaler und breiter Ansicht bedienen. Prüfen, ob Auswahl, Fehler und Korrekturmöglichkeit erkennbar bleiben. Tatsächliche Browser und Größen angeben. |
| API, Backend oder Datenmodell | Q-04, Q-06 | Fachlogik im Backend und Datenzugriff des Frontends über die API nachweisen. Erfolgsfall und fehlerhafte Eingabe testen. Bei geschützten Funktionen auch unberechtigten Zugriff prüfen. |
| Vorschau oder Preis | Q-05 | Zeit vom Wechsel bis zum sichtbaren Ergebnis je Funktion erfassen. Ohne bestätigten Grenzwert nur die Messung berichten. |
| Pflege von Optionen oder Preisen | Q-06 | Geänderten Wert in einer neuen Konfiguration überprüfen. Austauschbare Testdaten allein belegen keine Admin-Pflege. |
| Speicherung, Sicherung oder Wiederherstellung | Q-07 | Gespeicherte Testanfrage erneut laden. Backup und Wiederherstellung gesondert in einer isolierten Testumgebung nachweisen. |
| Personenbezogene Daten | Q-08, Q-04 | Betroffene Felder, Empfänger und Zugriffe benennen. Nur künstliche Daten verwenden. Keine Löschfrist aus einem Vorschlag übernehmen. |

Fehlende Voraussetzungen je Teilprüfung im [Testprotokoll](Abnahmetests.md#allgemeine-durchführung-und-protokollierung) benennen. Eine lokale Sichtprüfung ersetzt weder die Geräte- und Browserabnahme noch den Test mit repräsentativen Nutzern.

## Q-01 – Bedienbarkeit auf verschiedenen Geräten

- **Beschreibung:** Die Kernabläufe funktionieren auf Desktop, Tablet und Smartphone.
- **Vorgeschlagene Priorität:** Muss
- **Prüfung:** Kernabläufe auf vereinbarten Geräten und Ansichtsgrößen gemäß [UAT-07](Abnahmetests.md#uat-07--kernabläufe-auf-geräten-und-browsern-prüfen) durchspielen; Probleme dokumentieren.
- **Offen:** Mindestansichtsgrößen und Testgeräte.

## Q-02 – Verständliche Bedienung und Rückmeldungen

- **Beschreibung:** Kunden können den Konfigurator ohne technische Vorkenntnisse bedienen. Die Oberfläche verwendet verständliche Bezeichnungen und ein zum Betrieb passendes Design.
- **Vorgeschlagene Priorität:** Soll
- **Prüfung:** Repräsentative Nutzer führen die Kernabläufe ohne Anleitung durch. Abschlüsse und Verständnisprobleme gemäß [UAT-12](Abnahmetests.md#uat-12--verständlichkeit-ohne-anleitung-prüfen) dokumentieren.
- **Offen:** Anzahl der Testpersonen und Erfolgskriterium.

## Q-03 – Browserkompatibilität

- **Beschreibung:** Kernfunktionen laufen in aktuellen Versionen von Chrome, Safari, Firefox und Edge.
- **Vorgeschlagene Priorität:** Muss
- **Prüfung:** Kernabläufe in allen vier Browsern gemäß [UAT-07](Abnahmetests.md#uat-07--kernabläufe-auf-geräten-und-browsern-prüfen) testen; Versionen und Ergebnisse festhalten.
- **Offen:** Zuordnung der Browser zu Testgeräten und Betriebssystemen. Unterstützung älterer Versionen ist bislang nicht gefordert.

## Q-04 – Schutz von Anmeldung und Rollen

- **Beschreibung:** Passwörter werden sicher gehasht. Das Backend prüft die Berechtigung bei jedem geschützten Zugriff. Kunden dürfen nur eigene Anfragen und PDFs abrufen. Verwaltungsfunktionen erfordern die Adminrolle.
- **Vorgeschlagene Priorität:** Muss
- **Prüfung:** Sichere Passwortspeicherung gemäß [TECH-01](Abnahmetests.md#tech-01--passwortspeicherung-nachweisen) nachweisen. Eigene und fremde Anfragen einschließlich PDF gemäß [UAT-04](Abnahmetests.md#uat-04--zugriff-auf-eigene-und-fremde-anfragen-prüfen) sowie Adminrechte gemäß [UAT-11](Abnahmetests.md#uat-11--verwaltungsfunktionen-gegen-unberechtigten-zugriff-prüfen) prüfen. Die ergänzenden technischen Sicherheitsfestlegungen werden in [TECH-05](Abnahmetests.md#tech-05--technische-sicherheitsfestlegungen-nachweisen) nachgewiesen.
- **Grundlage:** Das Solution Design beschreibt HTTPS, serverseitige Berechtigungsprüfung, Secret-Verwaltung und Logging sowie bei Cookie-Anmeldung HttpOnly-Cookies und CSRF-Schutz. ASP.NET Core Identity ist dort als Empfehlung gekennzeichnet.

## Q-05 – Reaktionszeit von Vorschau und Preis

- **Beschreibung:** Vorschau und Preis aktualisieren sich nach einer Auswahländerung ohne merkliche Verzögerung.
- **Vorgeschlagene Priorität:** Soll
- **Prüfung:** Zeit bis zur Aktualisierung von Vorschau und Preis gemäß [UAT-09](Abnahmetests.md#uat-09--reaktionszeit-von-vorschau-und-preis-messen) messen; Testbedingungen festhalten.
- **Offen:** Maximale Reaktionszeit, Testdaten, Gerät und Netzwerk.

## Q-06 – Wartbarkeit

- **Beschreibung:** Das .NET-Backend ist modular. Admins können Optionen und Preise ohne Codeänderung pflegen.
- **Vorgeschlagene Priorität:** Soll
- **Prüfung:** Modularen Aufbau gemäß [TECH-02](Abnahmetests.md#tech-02--modularität-und-architektur-prüfen) nachweisen. Optionen und Preise gemäß [UAT-05](Abnahmetests.md#uat-05--adminänderungen-an-optionen-und-preisen-prüfen) über die Admin-Oberfläche ändern.
- **Grundlage:** Das Solution Design beschreibt Angular/TypeScript, ASP.NET Core, Entity Framework Core und PostgreSQL sowie die Module Konfigurator, Produktkatalog, Preisberechnung, Anfragen, PDF und Benutzerverwaltung mit ihren Zuständigkeiten.

## Q-07 – Zuverlässige Speicherung und Wiederherstellung

- **Beschreibung:** Gespeicherte Anfragen bleiben bei Neustarts und Deployments erhalten. Automatische Datenbanksicherungen und eine geprüfte Wiederherstellung sichern die Daten.
- **Vorgeschlagene Priorität:** Muss
- **Prüfung:** Automatische Backup-Ausführung nachweisen, Backup wiederherstellen und gespeicherte Testanfragen prüfen. Intervall, Aufbewahrung, Wiederherstellungszeit und Datenverlust gegen die bestätigten Grenzen prüfen; die Schritte und Nachweise stehen in [TECH-04](Abnahmetests.md#tech-04--backup-und-wiederherstellung-nachweisen).
- **Offen:** Backup-Intervall, Aufbewahrung, Wiederherstellungszeit und maximaler Datenverlust.

## Q-08 – Datenschutz und Aufbewahrung

- **Beschreibung:** Zugriffe auf Kontakt- und Kontodaten unterliegen Q-04. Passwörter und vollständige Kundendaten dürfen nicht in den Logs erscheinen. Die Beschränkung der Verarbeitung auf Projektzwecke ist als ergänzende Regel vorgeschlagen.
- **Vorgeschlagene Priorität:** Muss
- **Prüfung:** Nach Bestätigung des Umfangs die vereinbarten Datenfelder, Zugriffe, Aufbewahrungs- und Löschregeln gemäß [TECH-03](Abnahmetests.md#tech-03--bestätigte-datenschutz--und-aufbewahrungsregeln-prüfen) mit der Umsetzung abgleichen.
- **Offen:** Verarbeitungszwecke, Aufbewahrungsdauer, Löschabläufe einschließlich Sicherungskopien und Nutzerhinweise.
