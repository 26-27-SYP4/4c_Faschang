# Qualitätsanforderungen

**Zugehöriger Arbeitsauftrag:** [#3 – Qualitätsanforderungen ausarbeiten](../Anforderungsdokument.md#arbeitsauftrag-3--qualitätsanforderungen-ausarbeiten)

Messwerte und Bedingungen werden nur dann als feste Ziele behandelt, wenn das Team sie bestätigt hat. Andernfalls sind sie als offen oder vorgeschlagen gekennzeichnet.

## Q-01 – Bedienbarkeit auf verschiedenen Geräten

- **Beschreibung:** Die Kernabläufe sind auf Desktop, Tablet und Smartphone bedienbar.
- **Priorität:** Muss (Vorschlag)
- **Status:** Bestätigt durch das Product Goal
- **Prüfung:** Konfigurator, Vorschau, Zusammenfassung und Anfrageformular manuell auf vereinbarten Desktop-, Tablet- und Smartphone-Ansichtsgrößen durchgehen.
- **Offen:** Konkrete Mindestansichtsgrößen und Testgeräte.

## Q-02 – Verständliche Bedienung und Rückmeldungen

- **Beschreibung:** Bezeichnungen und Rückmeldungen sind für Kunden ohne technische Vorkenntnisse verständlich.
- **Priorität:** Soll (Vorschlag)
- **Status:** Bestätigt durch das Product Goal
- **Prüfung:** Repräsentative Nutzer führen die Kernabläufe ohne Anleitung durch; Probleme und Rückmeldungen werden dokumentiert.
- **Offen:** Anzahl der Testpersonen und vereinbartes Erfolgskriterium.

## Q-03 – Browserkompatibilität

- **Beschreibung:** Kernfunktionen sind in aktuellen Versionen von Chrome, Safari, Firefox und Edge nutzbar.
- **Priorität:** Muss (Vorschlag)
- **Status:** Bestätigt durch das Product Goal
- **Prüfung:** Kernabläufe in den zum Testzeitpunkt aktuellen Versionen der vier Browser durchführen und Versionen/Ergebnisse protokollieren.
- **Offen:** Umgang mit älteren Versionen und konkrete Browser-/Betriebssystemkombinationen.

## Q-04 – Schutz von Anmeldung und Rollen

- **Beschreibung:** Passwörter werden sicher gehasht; Anmeldung und Rollenprüfung schützen Kundenanfragen und Admin-Funktionen.
- **Priorität:** Muss (Vorschlag)
- **Status:** Bestätigt durch das Product Goal
- **Prüfung:** Prüfen, dass Passwörter nicht im Klartext gespeichert werden, Kunden keine fremden Anfragen abrufen können und nicht angemeldete bzw. nicht berechtigte Nutzer keine Admin-Funktionen verwenden können.
- **Offen:** Weitere Sicherheitsanforderungen, Richtlinien und formaler Prüfungsumfang.

## Q-05 – Reaktionszeit von Vorschau und Preis

- **Beschreibung:** Änderungen an der Auswahl aktualisieren Vorschau und Preis zügig und ohne störende Wartezeit.
- **Priorität:** Soll (Vorschlag)
- **Status:** Ziel im Product Goal beschrieben; nicht quantifiziert
- **Prüfung:** Reaktionszeit bei repräsentativen Auswahländerungen unter dokumentierten Testbedingungen messen und Ergebnisse protokollieren.
- **Offen:** Maximal zulässige Reaktionszeit, Datenmenge, Gerät und Netzbedingungen.

## Q-06 – Wartbarkeit

- **Beschreibung:** Das im Product Goal vorgesehene .NET-Backend ist modular aufgebaut; Optionen und Preise sind über Admin-Masken pflegbar.
- **Priorität:** Soll (Vorschlag)
- **Status:** Product Goal nennt .NET; genaue Architektur offen
- **Prüfung:** Architektur und Codeaufteilung anhand des Solution Design sowie die Pflege von Option und Preis ohne Codeänderung prüfen.
- **Offen:** Konkrete Module, Bibliotheken und Architekturregeln. Das Solution Design ist noch nicht ausgefüllt.

## Q-07 – Zuverlässige Speicherung und Wiederherstellung

- **Beschreibung:** Gespeicherte Anfragen bleiben erhalten; automatisierte Backups und eine geprüfte Wiederherstellung sichern die Daten.
- **Priorität:** Muss (Vorschlag)
- **Status:** Bestätigt durch das Product Goal
- **Prüfung:** Backup- und Wiederherstellungsverfahren dokumentiert ausführen und prüfen, ob zuvor gespeicherte Testanfragen wieder verfügbar sind.
- **Offen:** Backup-Intervall, Aufbewahrung, Wiederherstellungszeit und zulässiger Datenverlust.

## Q-08 – Datenschutz und Aufbewahrung

- **Beschreibung:** Personenbezogene Kontakt- und Kontodaten werden nur für die vorgesehenen Projektzwecke verarbeitet und geschützt.
- **Priorität:** Muss (Vorschlag)
- **Status:** Vorgeschlagen; konkrete Regeln offen
- **Prüfung:** Vor Abnahme festgelegte Datenfelder, Zugriffe, Aufbewahrungs- und Löschregeln gegen die Umsetzung prüfen.
- **Offen:** Verbindliche Aufbewahrungsdauer, Löschabläufe und erforderliche Hinweise für Nutzer.
