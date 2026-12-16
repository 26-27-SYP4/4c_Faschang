# Anforderungsdokument

## Einstieg für die Umsetzung

Für einen Auftrag zuerst die [Arbeitsweise](../AGENTS.md) lesen. Für [Sprint 2](Sprint-2.md) genügen die Aufgaben-IDs S2-01 bis S2-08. Jede grenzt die Lieferung ein. Die F-IDs bleiben sprintübergreifend stabil.

Die funktionalen Anforderungen bestimmen das Verhalten, die Qualitätsanforderungen die übergreifenden Kriterien und das Solution Design die technischen Schnittstellen. Tests liefern Nachweise. Eine Sprintaufgabe kann nur einen Teil davon abdecken. Bestätigte Entscheidungen aus der Fragensammlung in die zuständige Anforderung und die zugehörigen Tests übernehmen.

## Ziel und Umfang

Der Online-Konfigurator ermöglicht Kunden, einen Innviertler Holzbackofen zusammenzustellen und anzufragen. Dazu gehören Vorschau, Preisberechnung, PDF-Konfigurationsübersicht sowie Kunden- und Verwaltungsfunktionen.

Onlinezahlung, automatische AMS-ERP-Anbindung, Herstellung, Lagerverwaltung, Lieferung und Rechnungslegung gehören nicht zum Projektumfang.

## Nutzerrollen

- **Besucher:** Kann den Konfigurator aufrufen und einen Ofen zusammenstellen. Ohne Anmeldung kann er keine Anfrage absenden.
- **Kunde:** Konfiguriert einen Ofen, prüft Vorschau und Preis, sendet nach Anmeldung eine Anfrage und sieht eigene Anfragen ein. Die Anmeldepflicht steht in F-09.3. Registrierung, Passwortzurücksetzung und Kontolöschung sind in F-09.4 bis F-09.6 beschrieben.
- **Admin/Vertrieb:** Pflegt Optionen und Preise und bearbeitet Anfragen. Der genaue Bearbeitungsablauf ist noch offen.

## Ablauf

Der Kunde prüft seine Konfiguration und löst das Absenden aus. Die Webapp erstellt zuerst die PDF-Konfigurationsübersicht. Erst wenn das gelingt, speichert sie die Anfrage mit dem zugehörigen PDF und bestätigt die Übermittlung. Der Vertrieb überträgt die Daten manuell in AMS-ERP und erstellt dort das offizielle Angebot. Der angezeigte Preis ist kein offizielles Angebot.

## Dokumente und Kennzeichnung

- [Product Goal](Product-Goal.md): fachliche Grundlage
- [Solution Design](Solution-Design.md): ausgefüllte technische Grundlagen sowie ausdrücklich gekennzeichnete Empfehlungen und offene Entscheidungen
- [Funktionale Anforderungen](Anforderungen/Funktionale-Anforderungen.md): `F-xx`
- [Qualitätsanforderungen](Anforderungen/Qualitaetsanforderungen.md): `Q-xx`
- [Abnahmetests](Anforderungen/Abnahmetests.md): Nutzerabnahmetests `UAT-xx` und technische Abnahmenachweise `TECH-xx`
- [Fragensammlung und Antwortvorschläge](Anforderungen/Fragen.md): offene Fragen nach Quelldokument und Anforderungs-/Test-ID

Die **Priorität** einer Anforderung ist Muss, Soll oder Kann. Offene Festlegungen werden im Text kenntlich gemacht; die zugehörigen Fragen stehen nach Anforderungs-/Test-ID in der zentralen Fragensammlung. Separate Statusfelder werden nicht verwendet. Nutzerabnahmetests und technische Nachweise sind geplant; technische Nachweise werden von entsprechend berechtigten technischen Personen erbracht.

## Offene Punkte

Zu klären sind insbesondere der konkrete Optionskatalog und Pflichtauswahlen, Kombinationsregeln, Preis-, Steuer- und Lieferkostenregeln, Kontaktpflichtfelder, Kontoabläufe, PDF-Inhalt und -Speicherung, Anfragebearbeitung, Produktivhosting und Homepage-Einbindung sowie messbare Qualitätsziele und Abnahmetermin. Das Absenden setzt bereits eine Anmeldung voraus; Gastanfragen sind nicht vorgesehen. Vorhandene Architektur- und Sicherheitsfestlegungen sowie die Railway-Testplattform werden nicht erneut als offene Entscheidungen geführt.
