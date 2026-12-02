# Anforderungsdokument

## Ziel und Umfang

Der Online-Konfigurator ermöglicht Kunden, einen Innviertler Holzbackofen zusammenzustellen und anzufragen. Dazu gehören Vorschau, Preisberechnung, PDF-Konfigurationsübersicht sowie Kunden- und Verwaltungsfunktionen.

Onlinezahlung, automatische AMS-ERP-Anbindung, Herstellung, Lagerverwaltung, Lieferung und Rechnungslegung gehören nicht zum Projektumfang.

## Nutzerrollen

- **Besucher:** Kann den Konfigurator aufrufen. Gastanfragen sind noch zu klären.
- **Kunde:** Konfiguriert einen Ofen, prüft Vorschau und Preis, sendet eine Anfrage und sieht eigene Anfragen ein. Die Kontopflicht ist noch offen.
- **Admin/Vertrieb:** Pflegt Optionen und Preise und bearbeitet Anfragen. Der genaue Bearbeitungsablauf ist noch offen.

## Ablauf

Der Kunde konfiguriert den Ofen und sendet eine Anfrage. Die Webapp speichert diese und erstellt eine PDF-Konfigurationsübersicht. Der Vertrieb überträgt die Daten manuell in AMS-ERP und erstellt dort das offizielle Angebot. Der angezeigte Preis ist kein offizielles Angebot.

## Dokumente und Kennzeichnung

- [Product Goal](Product-Goal.md): fachliche Grundlage
- [Solution Design](Solution-Design.md): technische Grundlagen; die Tabellen sind noch nicht ausgefüllt
- [Funktionale Anforderungen](Anforderungen/Funktionale-Anforderungen.md): `F-xx`
- [Qualitätsanforderungen](Anforderungen/Qualitaetsanforderungen.md): `Q-xx`
- [Abnahmetests](Anforderungen/Abnahmetests.md): `UAT-xx`

Die **Priorität** einer Anforderung ist Muss, Soll oder Kann. Ihr **Status** ist Fix oder Nicht fix; bei Nicht fix werden Begründung und offene Frage angegeben. Zuständigkeiten und Dateiverantwortung sind im Team abzustimmen.

## Offene Punkte

Zu klären sind insbesondere Optionen und Kombinationen, Preis-, Steuer- und Lieferkostenregeln, Pflichtfelder und Gastanfragen, PDF-Inhalt, Anfrageablauf, Einbindung in die Homepage sowie messbare Qualitätsziele und Abnahmetermin.
