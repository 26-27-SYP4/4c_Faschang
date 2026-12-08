# Qualitätsanforderungen

**Zugehöriger Arbeitsauftrag:** [#3 – Qualitätsanforderungen ausarbeiten](../Anforderungsdokument.md#arbeitsauftrag-3--qualitätsanforderungen-ausarbeiten)

Die Merkmale stammen aus dem Product Goal. Prioritäten sind Vorschläge. Messwerte und Testbedingungen bleiben offen, bis das Team sie bestätigt. Alle Prüfungen sind geplant und noch nicht durchgeführt.

Technische Festlegungen stehen im [Solution Design](../Solution-Design.md), Angaben zur Entwicklungs- und Testumgebung im [README](../../README.md). Bereits beschriebene Festlegungen werden nicht erneut als offene Fragen geführt. Q-08 bleibt ein Vorschlag, dessen Umfang und Regeln noch zu bestätigen sind.

## Q-01 – Bedienbarkeit auf verschiedenen Geräten

- **Beschreibung:** Die Kernabläufe funktionieren auf Desktop, Tablet und Smartphone.
- **Priorität:** Muss (Vorschlag)
- **Prüfung:** Kernabläufe auf vereinbarten Geräten und Ansichtsgrößen durchspielen; Probleme dokumentieren.
- **Offen:** Mindestansichtsgrößen und Testgeräte.

## Q-02 – Verständliche Bedienung und Rückmeldungen

- **Beschreibung:** Kunden können den Konfigurator ohne technische Vorkenntnisse bedienen.
- **Priorität:** Soll (Vorschlag)
- **Prüfung:** Repräsentative Nutzer führen die Kernabläufe ohne Anleitung durch. Abschlüsse und Verständnisprobleme gemäß [UAT-12](Abnahmetests.md#uat-12--verständlichkeit-ohne-anleitung-prüfen) dokumentieren.
- **Offen:** Anzahl der Testpersonen und Erfolgskriterium.

## Q-03 – Browserkompatibilität

- **Beschreibung:** Kernfunktionen laufen in aktuellen Versionen von Chrome, Safari, Firefox und Edge.
- **Priorität:** Muss (Vorschlag)
- **Prüfung:** Kernabläufe in allen vier Browsern testen; Versionen und Ergebnisse festhalten.
- **Offen:** Ältere Versionen und Browser-/Betriebssystemkombinationen.

## Q-04 – Schutz von Anmeldung und Rollen

- **Beschreibung:** Passwörter werden sicher gehasht; Anmeldung und Rollenprüfung schützen Kundenanfragen und Admin-Funktionen.
- **Priorität:** Muss (Vorschlag)
- **Prüfung:** Passwortspeicherung prüfen. Zugriffe auf fremde Anfragen und Admin-Funktionen mit Kundenkonten sowie nicht angemeldeten Nutzern testen.
- **Grundlage:** Das Solution Design beschreibt HTTPS, serverseitige Berechtigungsprüfung, Secret-Verwaltung und Logging sowie bei Cookie-Anmeldung HttpOnly-Cookies und CSRF-Schutz. ASP.NET Core Identity ist dort als Empfehlung gekennzeichnet.

## Q-05 – Reaktionszeit von Vorschau und Preis

- **Beschreibung:** Vorschau und Preis aktualisieren sich nach einer Auswahländerung ohne merkliche Verzögerung.
- **Priorität:** Soll (Vorschlag)
- **Prüfung:** Zeit bis zur Aktualisierung von Vorschau und Preis messen; Testbedingungen festhalten.
- **Offen:** Maximale Reaktionszeit, Testdaten, Gerät und Netzwerk.

## Q-06 – Wartbarkeit

- **Beschreibung:** Das .NET-Backend ist modular. Admins können Optionen und Preise ohne Codeänderung pflegen.
- **Priorität:** Soll (Vorschlag)
- **Prüfung:** Modularen Aufbau prüfen. Optionen und Preise über die Admin-Oberfläche ändern.
- **Grundlage:** Das Solution Design beschreibt Angular/TypeScript, ASP.NET Core, Entity Framework Core und PostgreSQL sowie die Module Konfigurator, Produktkatalog, Preisberechnung, Anfragen, PDF und Benutzerverwaltung mit ihren Zuständigkeiten.

## Q-07 – Zuverlässige Speicherung und Wiederherstellung

- **Beschreibung:** Gespeicherte Anfragen bleiben erhalten; automatisierte Backups und eine geprüfte Wiederherstellung sichern die Daten.
- **Priorität:** Muss (Vorschlag)
- **Prüfung:** Automatische Backup-Ausführung nachweisen, Backup wiederherstellen und gespeicherte Testanfragen prüfen. Intervall, Aufbewahrung, Wiederherstellungszeit und Datenverlust gegen die bestätigten Grenzen prüfen; die Schritte und Nachweise stehen in [TECH-04](Abnahmetests.md#tech-04--backup-und-wiederherstellung-nachweisen).
- **Offen:** Backup-Intervall, Aufbewahrung, Wiederherstellungszeit und maximaler Datenverlust.

## Q-08 – Datenschutz und Aufbewahrung

- **Beschreibung:** Kontakt- und Kontodaten werden nur für Projektzwecke verarbeitet und geschützt.
- **Priorität:** Muss (Vorschlag)
- **Prüfung:** Vereinbarte Datenfelder, Zugriffe und Löschregeln mit der Umsetzung abgleichen.
- **Offen:** Aufbewahrungsdauer, Löschabläufe und Nutzerhinweise.
