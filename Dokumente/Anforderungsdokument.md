# Anforderungsdokument

## Zweck

Dieses Dokument ist der Einstiegspunkt für die Anforderungen an den Online-Konfigurator der Firma Faschang. Die Anforderungen und Arbeitsaufträge in den verlinkten Dokumenten sind die verbindliche Informationsquelle für Teammitglieder und KI-Unterstützung. GitHub-Issues dienen der Koordination: Zuständigkeit, Bearbeitungsstatus und Abhängigkeiten werden dort festgehalten; fachliche Arbeitsanweisungen und Akzeptanzkriterien stehen in den Dokumenten.

## Produktziel und Geltungsbereich

Der Online-Konfigurator unterstützt Kunden dabei, eine gewünschte Innviertler Holzbackofen-Ausführung zusammenzustellen und als Anfrage mit einer PDF-Konfigurationsübersicht zu übermitteln. Die Übersicht bildet die Grundlage für die persönliche Beratung und die manuelle Angebotserstellung im bestehenden AMS-ERP-System.

Zum Projektumfang gehören die schrittweise Konfiguration, eine visuelle Vorschau, die Preisberechnung nach den noch zu klärenden Regeln, die Anfrageübermittlung, die Konfigurationsübersicht als PDF sowie die vorgesehenen Kunden- und Verwaltungsfunktionen.

Nicht zum Projektumfang gehören Onlinezahlung, eine automatische AMS-ERP-Anbindung, Herstellung, Lagerverwaltung, Lieferung und Rechnungslegung. Das offizielle Angebot wird in AMS-ERP erstellt.

## Nutzerrollen

- **Besucher:** Kann den Konfigurator aufrufen. Ob Besucher ohne Konto eine Anfrage absenden dürfen, ist noch offen.
- **Kunde:** Kann eine Ofenausführung konfigurieren, Vorschau und Preis prüfen, eine Anfrage absenden und eigene Anfragen ansehen. Die genaue Konto- und Anmeldepflicht ist noch offen.
- **Admin/Vertrieb:** Kann Konfigurationsoptionen und Preise pflegen sowie eingegangene Anfragen einsehen und bearbeiten. Der genaue Bearbeitungsablauf ist noch offen.

## Geplanter Ablauf

1. Kunde wählt Grundkorpus, Seitenwände, Dach und Zubehör.
2. Konfigurator zeigt Vorschau und berechneten Preis.
3. Kunde prüft eine Zusammenfassung und sendet eine Anfrage.
4. Webapp speichert die Anfrage und erzeugt eine PDF-Konfigurationsübersicht.
5. Admin/Vertrieb bearbeitet die Anfrage und übernimmt die vereinbarten Daten manuell in AMS-ERP.
6. Das offizielle Angebot wird in AMS-ERP erstellt und im persönlichen Beratungsprozess weitergegeben.

Die Preisangabe des Konfigurators ersetzt kein offizielles Angebot. Preis-, Steuer-, Länder- und Lieferkostenregeln sind noch zu klären.

## Arbeitsaufträge für Team und KI

Die Nummern sind Dokument-IDs und keine GitHub-Issue-Nummern. Die Issues koordinieren die Bearbeitung dieser Dokumentaufträge.

### Arbeitsauftrag #1 – Struktur, Umfang und Rollen festlegen

Dieses Dokument definiert Zweck, Umfang, Rollen und den bestätigten Prozess. Bei Änderungen am Product Goal müssen diese Abschnitte und die davon betroffenen Anforderungen gemeinsam aktualisiert werden. Offene Entscheidungen dürfen nicht als bestätigt formuliert werden.

### Arbeitsauftrag #2 – Funktionale Anforderungen ausarbeiten

Die vollständigen funktionalen Anforderungen stehen in [Funktionale Anforderungen](Anforderungen/Funktionale-Anforderungen.md). Jede Anforderung hat eine ID, Priorität, Status und überprüfbare Akzeptanzkriterien. Bei „Nicht fix“ steht eine kurze Erklärung; offene Fragen sind am Ende des Dokuments nach Anforderungs-ID gesammelt. Fragen, die für die nächste Bearbeitung geklärt werden müssen, werden im Chat gestellt.

### Arbeitsauftrag #3 – Qualitätsanforderungen ausarbeiten

Die vollständigen Qualitätsanforderungen stehen in [Qualitätsanforderungen](Anforderungen/Qualitaetsanforderungen.md). Für jede Anforderung sind Prüfmethode und offene Messwerte angegeben. Keine nicht vereinbarten Grenzwerte erfinden.

### Arbeitsauftrag #4 – Abnahmetests planen

Die geplanten Tests stehen in [Abnahmetests](Anforderungen/Abnahmetests.md). Jeder Test verweist auf Anforderungen und enthält Voraussetzungen, Testdaten, Schritte und erwartetes Ergebnis. Alle Tests sind geplant und noch nicht ausgeführt.

### Arbeitsauftrag #5 – Dokumentation konsistent prüfen

Vor der Abnahme Product Goal, Solution Design, funktionale Anforderungen, Qualitätsanforderungen und Abnahmetests gemeinsam prüfen. Begriffe, Umfang, Rollen, PDF-/AMS-ERP-Ablauf, IDs und Verweise müssen zusammenpassen. Ungeklärte Geschäftsentscheidungen bleiben sichtbar; eine leere Solution-Design-Tabelle darf nicht als abgeschlossene Architekturentscheidung behandelt werden.

## Anforderungsschema

- `F-xx`: funktionale Anforderung
- `Q-xx`: Qualitätsanforderung
- `UAT-xx`: Nutzerabnahmetest
- **Priorität:** Muss, Soll oder Kann.
- **Status:** Fix oder Nicht fix. Bei „Nicht fix“ steht eine kurze Erklärung und ein Verweis auf die zugehörige offene Frage.

## Verbindliche Grundlagen und offene Punkte

Das aktuelle [Product Goal](Product-Goal.md) ist die fachliche Grundlage. Das [Solution Design](Solution-Design.md) enthält derzeit noch keine ausgefüllte Technologie- oder Infrastrukturentscheidung. Technische Festlegungen dürfen daher nicht aus leeren Tabellen abgeleitet werden.

Noch zu klären sind insbesondere der konkrete Optionskatalog und erlaubte Kombinationen, Preis- und Steuerregeln, Einbeziehung von Lieferkosten, Pflichtfelder und Gastanfragen, PDF-Inhalt, Anfrage-Statusmodell, Einbindung in die bestehende Homepage sowie messbare Qualitätsziele und Abnahmetermin.
