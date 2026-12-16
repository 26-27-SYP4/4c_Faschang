# Anforderungsdokument

## Einstieg für die Umsetzung

Für einen Auftrag zuerst die [Arbeitsweise](../AGENTS.md) lesen. Für [Sprint 2](Sprint-2.md) genügen die Aufgaben-IDs S2-01 bis S2-08. Jede grenzt die Lieferung ein. Die F-IDs bleiben sprintübergreifend stabil.

Die funktionalen Anforderungen bestimmen das Verhalten, die Qualitätsanforderungen die übergreifenden Kriterien und das Solution Design die technischen Schnittstellen. Tests liefern Nachweise. Eine Sprintaufgabe kann nur einen Teil davon abdecken. Bestätigte Entscheidungen aus der Fragensammlung in die zuständige Anforderung und die zugehörigen Tests übernehmen.

## Ziel und Umfang

Der Online-Konfigurator ermöglicht Kunden, einen Innviertler Holzbackofen zusammenzustellen und anzufragen. Dazu gehören Vorschau, Preisberechnung, PDF-Konfigurationsübersicht sowie Kunden- und Verwaltungsfunktionen.

Onlinezahlung, automatische AMS-ERP-Anbindung, Herstellung, Lagerverwaltung, Lieferung und Rechnungslegung gehören nicht zum Projektumfang.

## Nutzerrollen

- **Besucher:** Kann den Konfigurator aufrufen und einen Ofen zusammenstellen. Ohne Anmeldung kann er keine Anfrage absenden.
- **Kunde:** Konfiguriert einen Ofen, prüft Vorschau und Preis, sendet nach Anmeldung eine Anfrage und sieht eigene Anfragen samt gespeicherten PDFs ein. Nach erfolgreicher Speicherung erhält er eine Eingangsbestätigung per E-Mail. Die Anmeldepflicht steht in F-09.3. Registrierung, Passwortzurücksetzung und Kontolöschung sind in F-09.4 bis F-09.6 beschrieben.
- **Admin/Vertrieb:** Pflegt Optionen und Preise und bearbeitet Anfragen. Alle Konten mit Adminrolle werden über neue gespeicherte PDFs benachrichtigt. Admins sehen die PDF-Versionen in der Anfrage-Detailansicht und können die gespeicherten Dateien öffnen. Die genauen bearbeitbaren Felder, Statuswerte und Übergänge sind noch offen.

## Ablauf

Der Kunde prüft seine Konfiguration und löst das Absenden aus. Die Webapp erstellt zuerst die PDF-Konfigurationsübersicht. Erst wenn das gelingt, speichert sie die Anfrage mit dem zugehörigen PDF und bestätigt die Übermittlung auf der Website. Anschließend sendet das Backend über Brevo eine Eingangsbestätigung von faschang@backöfen.at an den Kunden. Einrichtung und Versand sind in F-06.5 und F-06.6 beschrieben. Für jedes neu erstellte und gespeicherte PDF erhalten alle Admins eine Benachrichtigung über denselben Versanddienst und Absender. Die PDF-Dateien bleiben gespeichert und sind im Adminbereich abrufbar. Ein E-Mail-Fehler macht die Speicherung nicht rückgängig. Der Vertrieb überträgt die Daten manuell in AMS-ERP und erstellt dort das offizielle Angebot. Der angezeigte Preis ist kein offizielles Angebot.

### Speicherung und Zugriff

Die Anwendung speichert die tatsächliche PDF-Datei dauerhaft in PostgreSQL. Dokument-ID, Anfragezuordnung, Erstellungszeitpunkt und Version gehören zu diesem Datensatz. Neue Versionen erhalten neue IDs und überschreiben frühere Dokumente nicht. Das Öffnen einer Datei liest den gespeicherten Stand und erzeugt keine weitere Version. Die Dateien bleiben bei Neustarts und Deployments erhalten und gehören zum Backup.

Ein Admin sieht die Dokumente in der Detailansicht der jeweiligen Anfrage. Der Link aus der Benachrichtigung führt zu dieser geschützten Ansicht. Das Backend prüft die Berechtigung vor jedem Abruf. Kunden können weiterhin ausschließlich ihre eigenen Anfrage-PDFs öffnen. Ein vorhandener Mail-Link ersetzt die Berechtigungsprüfung nicht.

### Versand und Fehlerfälle

F-06.5 beschreibt die Eingangsbestätigung an den anfragenden Kunden. F-06.7 beschreibt die Benachrichtigung aller Admins je neuer gespeicherter Dokument-ID. Beide verwenden Brevo und den festen Absender `faschang@backöfen.at`. Wiederholtes Anzeigen oder Herunterladen desselben PDFs löst keinen Versand aus.

Bei fehlgeschlagener PDF-Erstellung oder Speicherung wird weder eine Kundenbestätigung noch eine Adminbenachrichtigung dafür versendet. Die Website erhält Auswahl und Eingaben für einen erneuten Versuch. Nach erfolgreicher Speicherung bleibt die Anfrage dagegen auch bei einem Versandfehler gültig und abrufbar. Ein Fehler bei einem Admin darf die übrigen Adminbenachrichtigungen nicht verhindern.

Konto, Absenderfreigabe, Domainverifizierung und sichere Schlüsselablage sind im Rahmen von F-06.6 umzusetzen. Nachrichtentext, Anzeigename, mögliche Antwortadresse und PDF-Anhang bleiben offene Entscheidungen. Der fachliche Ablauf steht ausführlich im [Product Goal](Product-Goal.md#31-wer-nutzt-die-webapp-und-welche-funktionen-werden-benötigt), die technischen Verträge und das Fehlerverhalten im [Solution Design](Solution-Design.md#44-eingangsbestätigung-per-e-mail-und-adminbenachrichtigung).

## Dokumente und Kennzeichnung

- [Product Goal](Product-Goal.md): fachliche Grundlage
- [Solution Design](Solution-Design.md): ausgefüllte technische Grundlagen sowie ausdrücklich gekennzeichnete Empfehlungen und offene Entscheidungen
- [Funktionale Anforderungen](Anforderungen/Funktionale-Anforderungen.md): `F-xx`
- [Qualitätsanforderungen](Anforderungen/Qualitaetsanforderungen.md): `Q-xx`
- [Abnahmetests](Anforderungen/Abnahmetests.md): Nutzerabnahmetests `UAT-xx` und technische Abnahmenachweise `TECH-xx`
- [Fragensammlung](Anforderungen/Fragen.md) für Team und Kunde mit Anforderungs- und Test-IDs

Die **Priorität** einer Anforderung ist Muss, Soll oder Kann. Offene Festlegungen werden im Text kenntlich gemacht; die zugehörigen Fragen stehen nach Anforderungs-/Test-ID in der zentralen Fragensammlung. Separate Statusfelder werden nicht verwendet. Nutzerabnahmetests und technische Nachweise sind geplant; technische Nachweise werden von entsprechend berechtigten technischen Personen erbracht.

## Offene Punkte

Zu klären sind insbesondere der konkrete Optionskatalog und Pflichtauswahlen, Kombinationsregeln, Preis-, Steuer- und Lieferkostenregeln, Kontaktpflichtfelder, Kontoabläufe, zusätzlicher PDF-Inhalt und Aufbewahrung, Anfragebearbeitung, Produktivhosting und Homepage-Einbindung sowie messbare Qualitätsziele und Abnahmetermin. Das Absenden setzt bereits eine Anmeldung voraus; Gastanfragen sind nicht vorgesehen. Vorhandene Architektur- und Sicherheitsfestlegungen sowie die Railway-Testplattform werden nicht erneut als offene Entscheidungen geführt.
