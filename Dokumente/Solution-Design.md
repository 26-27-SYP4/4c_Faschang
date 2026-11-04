# Solution Design – Holzbackofen-Konfigurator

Dieses Dokument beschreibt den technischen Entwurf zur Umsetzung des Product Goals. Der vereinbarte Stack besteht aus Angular mit TypeScript im Frontend und C# mit ASP.NET Core sowie Entity Framework Core im Backend. Weitere Empfehlungen und noch offene Entscheidungen sind entsprechend gekennzeichnet.

# 1. Tech Stack

| Bereich | Technologie / Entscheidung | Begründung |
| --- | --- | --- |
| Frontend | Angular mit TypeScript | Komponenten für Konfigurator, Kundenkonto und Adminbereich; Angular Router übernimmt die Seitennavigation. |
| Backend | ASP.NET Core Web API | Zentrale Verarbeitung von Preisberechnung, Anfragen, Berechtigungen und PDF-Erstellung. |
| Sprache | C# im Backend, TypeScript im Frontend, HTML und CSS | Klare Zuständigkeiten und typisierte Datenmodelle auf beiden Seiten. |
| UI | Responsive Angular-Komponenten und CSS | Bedienung auf Desktop, Tablet und Smartphone. Eine zusätzliche UI-Bibliothek ist noch offen. |
| State Management | Angular Signals in einem Konfigurator-Service | Verwaltet die ausgewählten Bestandteile, Vorschau und angezeigten Preise. Eine zusätzliche State-Bibliothek ist zunächst nicht vorgesehen. |
| Authentifizierung | Empfehlung: ASP.NET Core Identity mit HttpOnly-Cookies | Benutzerverwaltung und Rollen Kunde/Admin; Berechtigungen werden im Backend geprüft. |
| Datenbank | Relationale SQL-Datenbank; PostgreSQL oder SQL Server noch offen | Speichert Benutzer, Optionen, Preise und Anfragen. |
| ORM | Entity Framework Core | Datenbankzugriff und versionierte Schemaänderungen durch Migrationen. Der Provider richtet sich nach der Datenbank. |
| Ofenvorschau | Erste Umsetzung: 2D-Vorschau mit transparenten Bildschichten | Gewählte Bauteile werden in einer festen Perspektive kombiniert. Eine 3D-Vorschau wäre eine spätere Erweiterung. |
| Navigation | Angular Router | Routen für Konfigurator, Anmeldung, eigene Anfragen und Adminbereich. |
| Formulare | Angular Reactive Forms | Strukturierte Formulare mit Eingabeprüfung für Anmeldung, Anfragen und Verwaltung. |
| API | HTTP mit JSON; Angular HttpClient; Beschreibung über OpenAPI | Angular-Services bündeln API-Aufrufe und Fehlerbehandlung; OpenAPI beschreibt den gemeinsamen Schnittstellenvertrag. |
| API-Validierung | Serverseitige Eingabe- und Fachprüfung | Prüft Pflichtfelder, verfügbare Optionen und Preise; Kombinationsregeln nur, wenn entsprechende Einschränkungen fachlich bestätigt sind. |
| PDF-Erstellung | PDF-Konfigurationsübersicht im Backend; Bibliothek noch offen, beispielsweise QuestPDF | Grundlage für die manuelle Datenübernahme in AMS-ERP. Das offizielle Angebot entsteht im ERP-System. Lizenz vor Auswahl prüfen. |
| Hintergrundjobs | Zunächst keine eigene Job-Infrastruktur vorgesehen | Bei späterem Hintergrundversand oder längeren PDF-Aufgaben erneut bewerten. |
| CI/CD | Empfehlung: GitHub Actions | Baut und prüft Frontend und Backend bei Pull Requests. Automatisches Deployment bleibt offen. |
| Monitoring | Anwendungslogging und Erreichbarkeitsprüfung | Fehler bei Anfragen und Dokumenterstellung sollen nachvollziehbar sein. |

## 1.1 Infrastruktur

| Komponente | Entwurf | Begründung |
| --- | --- | --- |
| Hosting | Anbieter noch offen; möglichst gemeinsame Domain für Oberfläche und API | Oberfläche unter / und API unter /api vereinfachen Anmeldung und Betrieb. |
| Frontend-Betrieb | Angular als clientseitige Single-Page Application (SPA); statische Build-Dateien | Bereitstellung über ASP.NET Core oder einen Webserver. Für Frontend-Routen ist ein Fallback auf index.html nötig; /api bleibt davon ausgenommen. Serverseitiges Rendering ist zunächst nicht vorgesehen. |
| Datenbank | Dauerhaft betriebene SQL-Datenbank | Daten dürfen bei Neustarts oder Deployments nicht verloren gehen. |
| Transport | HTTPS | Schützt Anmeldung und übertragene Kundendaten. |
| Secrets Management | Umgebungsvariablen bzw. Secret-Verwaltung des Hosters; lokal .NET User Secrets | Zugangsdaten werden außerhalb des Repositorys verwaltet. |
| Logging | Strukturiertes Backend-Logging | Technische Fehler dokumentieren, ohne Passwörter oder vollständige Kundendaten zu protokollieren. |
| Backup | Automatisierte Datenbanksicherung und geprüfte Wiederherstellung | Erfüllt die Zuverlässigkeitsanforderung aus dem Product Goal. Intervall und Aufbewahrung sind noch festzulegen. |
| Entwicklung | .NET SDK, Node.js, npm und Angular CLI | Kompatible Versionen, Startbefehle und lokale Konfiguration werden im README dokumentiert. Ein Entwicklungsproxy leitet /api an das lokale Backend weiter. |

# 2. Architektur und Zuständigkeiten

Die Anwendung besteht aus einem Angular-Frontend und einem modularen ASP.NET-Core-Backend. Das Frontend greift ausschließlich über die API auf fachliche Daten zu. Geschäftslogik und Datenbankzugriff liegen im Backend.

```text
Angular mit TypeScript
               |
          HTTP / JSON
               |
      ASP.NET Core Web API
               |
       Entity Framework Core
               |
          SQL-Datenbank
```

| Modul | Verantwortung |
| --- | --- |
| Konfigurator | Optionen anzeigen, Auswahl verwalten, Vorschau und Zusammenfassung darstellen. |
| Produktkatalog | Bauteile, Preise, Bilder und Verfügbarkeit verwalten; Kombinationsregeln nur bei bestätigtem Bedarf. |
| Preisberechnung | Auswahl prüfen und maßgeblichen Gesamtpreis berechnen. |
| Anfragen | Konfiguration und Kontaktdaten speichern sowie Bearbeitungsstatus verwalten. |
| PDF | Konfigurationsübersicht aus den gespeicherten Daten einer Anfrage erzeugen. |
| Benutzerverwaltung | Anmeldung, Rollen und Zugriff auf eigene bzw. alle Anfragen prüfen. |

Angular-Komponenten bilden die Oberfläche ab; Angular Router steuert die Navigation. Services bündeln API-Zugriffe über HttpClient und den gemeinsam benötigten Konfigurationszustand. Reactive Forms unterstützen die Formularverarbeitung. Fachliche Logik und verbindliche Validierung werden zentral im .NET-Backend umgesetzt. Die Backend-Module können gemeinsam in einer Anwendung betrieben werden.

# 3. Datenmodell – Entwurf

| Datensatz | Wesentliche Inhalte |
| --- | --- |
| Benutzer | Benutzer-ID, Name, E-Mail und Rolle; Anmeldung über Identity. |
| Konfigurationsoption | Options-ID, Kategorie (Grundkorpus, Seitenwände, Dach, Zubehör), Bezeichnung, Preis, Vorschaubild und Aktivstatus. |
| Kompatibilitätsregel (optional) | Nur bei bestätigten Einschränkungen: betroffene Optionen und Art der Einschränkung. Noch kein verbindlicher Bestandteil des Datenmodells. |
| Anfrage | Anfrage-ID, Benutzer-ID, Kontaktdaten zum Anfragezeitpunkt, Erstellungszeitpunkt, Status und Gesamtpreis. |
| Anfrageposition | Positions-ID, Anfrage-ID, Options-ID, Bezeichnung und Einzelpreis zum Anfragezeitpunkt sowie Menge. |
| Konfigurationsdokument | Dokument-ID, Anfrage-ID, Erstellungszeitpunkt und Dokumentversion der PDF-Konfigurationsübersicht; Speicherung noch offen. |

Eine Anfrage speichert die damaligen Bezeichnungen und Preise als eigene Werte. Spätere Änderungen am Katalog verändern bestehende Anfragen und Dokumente dadurch nicht. Bereits verwendete Optionen werden vorzugsweise deaktiviert statt gelöscht. Geldbeträge werden im Backend mit decimal und einer passenden SQL-Dezimalspalte verarbeitet.

## 3.1 Beziehungen der Datensätze

Der Entwurf geht davon aus, dass eine Anfrage einem angemeldeten Kunden zugeordnet ist. Sollte später eine Gastanfrage vorgesehen werden, muss diese Beziehung angepasst werden.

```mermaid
erDiagram
    BENUTZER ||--o{ ANFRAGE : stellt
    ANFRAGE ||--|{ ANFRAGEPOSITION : enthaelt
    KONFIGURATIONSOPTION ||--o{ ANFRAGEPOSITION : referenziert
    ANFRAGE ||--o{ KONFIGURATIONSDOKUMENT : dokumentiert
```

- Ein Benutzer kann keine, eine oder mehrere Anfragen stellen; jede Anfrage gehört genau einem Benutzer.
- Eine gespeicherte Anfrage enthält mindestens eine Position; jede Position gehört genau einer Anfrage und verweist auf eine Konfigurationsoption.
- Eine Option kann in mehreren Anfragepositionen vorkommen. Ihre Deaktivierung verändert die gespeicherten historischen Positionsdaten nicht.
- Eine Anfrage kann mehrere Dokumentversionen besitzen. Vor der ersten erfolgreichen PDF-Erstellung kann noch kein Dokument vorhanden sein. Die Beziehung gilt unabhängig davon, ob später die PDF-Datei oder nur die zu ihrer Reproduktion nötigen Daten gespeichert werden.
- Optionale Kompatibilitätsregeln sind nicht im Diagramm enthalten. Ihre Beziehungen werden erst nach Klärung der tatsächlichen Einschränkungen ergänzt.

## 3.2 Preisbezogene Daten

Welche Preise als Netto- oder Bruttopreise geführt werden und wie Verkaufsland, Steuern und mögliche Lieferkosten einfließen, wird mit der Firma geklärt. Daraus ergeben sich zusätzliche Felder, beispielsweise Verkaufsland, Preisbasis, Steuersatz und Lieferkosten. Diese sind noch kein festgelegtes Schema. Nach der Entscheidung werden die für die Berechnung verwendeten Werte zusammen mit der Anfrage gespeichert, damit historische Preise nachvollziehbar bleiben.

# 4. Zentrale Abläufe

## 4.1 Ofen konfigurieren und Anfrage senden

1. Das Frontend lädt verfügbare Optionen aus der API.
2. Der Kunde wählt Grundkorpus, Seitenwände, Dach und Zubehör.
3. Die 2D-Vorschau aktualisiert sich; das Backend liefert den berechneten Preis nach den vereinbarten Preisregeln. Fachlich bestätigte Kombinationseinschränkungen werden berücksichtigt.
4. Eine Zusammenfassung zeigt die Auswahl und den aktuellen Preis.
5. Beim Absenden prüft das Backend Auswahl, Kontaktdaten und Berechtigung erneut. Ein vom Browser übermittelter Gesamtpreis wird nicht als maßgeblich übernommen.
6. Falls sich der Preis seit der Zusammenfassung geändert hat, wird er vor der endgültigen Bestätigung erneut angezeigt.
7. Anfrage und Positionen werden gemeinsam gespeichert.
8. Das Backend erzeugt die PDF-Konfigurationsübersicht aus diesen gespeicherten Daten.
9. Die Anfrage erscheint im Kundenkonto und im Admin-Dashboard. Die PDF-Konfigurationsübersicht ist für berechtigte Benutzer abrufbar.

Ein Fehler bei der PDF-Erstellung darf eine gespeicherte Anfrage nicht verlieren lassen. Der Fehler wird kenntlich gemacht; eine erneute Dokumenterstellung muss möglich sein.

## 4.2 Manuelle Weiterbearbeitung in AMS-ERP

Der Verkäufer verwendet die PDF-Konfigurationsübersicht, um die Kundenwünsche manuell in AMS-ERP zu übernehmen. Das offizielle Angebot sowie die anschließende Auftrags-, Liefer- und Rechnungsabwicklung verbleiben im ERP-System. Der Konfigurator erstellt kein offizielles Angebot. Eine automatische ERP-Anbindung ist zunächst nicht vorgesehen.

## 4.3 Verwaltung

Admins pflegen Optionen und Preise und bearbeiten eingegangene Anfragen. Als mögliche Statuswerte werden Neu, In Bearbeitung, In AMS-ERP übernommen und Abgeschlossen vorgeschlagen. Die Übernahme wird manuell vermerkt; ein automatischer Statusabgleich mit AMS-ERP ist nicht vorgesehen.

# 5. Sicherheit und API

- Kunden dürfen ausschließlich auf ihre eigenen Anfragen und Dokumente zugreifen. Adminrechte werden für jede geschützte Backend-Funktion geprüft. Angular Route Guards unterstützen die Benutzerführung, ersetzen aber keine serverseitige Berechtigungsprüfung.
- Bei Cookie-Anmeldung werden HttpOnly-Cookies, HTTPS und CSRF-Schutz für schreibende Anfragen vorgesehen. Die Namen und Übertragung von CSRF-Token-Cookie und Header werden zwischen Angular HttpClient und ASP.NET Core abgestimmt; das Backend prüft das Token.
- Bei getrennten Origins werden CORS und Cookie-Einstellungen für die tatsächlich verwendeten Frontend-Adressen konfiguriert.
- Die API validiert Eingaben unabhängig von der Frontend-Prüfung und liefert einheitliche, verständliche Fehlerantworten.
- API-Datenmodelle und Endpunkte werden über OpenAPI beschrieben. Datenbankentitäten werden nicht ungeprüft als API-Vertrag verwendet.
- Datenbankzugang und andere Secrets bleiben im Backend.

# 6. Umsetzung und Prüfung

Die Umsetzung folgt dem dokumentierten Sprint- und Git-Ablauf: kleine Aufgaben, Feature-Branches, Build und Tests, Pull Request und Prüfung durch mindestens eine andere Person vor dem Merge.

1. Produktkatalog, Auswahl und Preisberechnung.
2. 2D-Vorschau und Konfigurationszusammenfassung. Eine 3D-Vorschau ist eine mögliche spätere Erweiterung und gehört nicht zur ersten Umsetzung.
3. Anmeldung, Speicherung und eigene Anfragen.
4. PDF-Konfigurationsübersicht und Admin-Verwaltung mit manuell dokumentierter Übernahme in AMS-ERP.
5. Abnahme, mobile Bedienung sowie Backup und Wiederherstellung.

Besonders relevante Prüffälle sind korrekte Preise nach den vereinbarten Länder-, Steuer- und Lieferkostenregeln, Zugriff auf fremde Anfragen, Adminberechtigungen und unveränderte historische Preise. Unzulässige Kombinationen werden geprüft, sofern fachliche Einschränkungen bestätigt sind. Zusätzlich wird der vollständige Ablauf von der Konfiguration bis zur PDF-Konfigurationsübersicht geprüft. Ein Verkäufer prüft an einem Beispielfall, ob sich die erforderlichen Angaben manuell in AMS-ERP übernehmen lassen. CI-Prüfungen berücksichtigen sowohl .NET als auch das Angular-Frontend: Backend-Build und Tests sowie Frontend-Build und relevante Komponenten- und Service-Tests. Direkte Aufrufe und Neuladen von Frontend-Routen sowie Anmeldung und API-Zugriff werden beim Deployment geprüft.

# 7. Offene Entscheidungen und Klärungszeitpunkte

| Entscheidung | Noch zu klären | Spätestens erforderlich |
| --- | --- | --- |
| Datenbank | PostgreSQL oder SQL Server und passender EF-Core-Provider. | Vor den ersten verbindlichen Datenbankmigrationen. |
| Technologieversionen | Kompatible Versionen von .NET, EF Core, Angular, TypeScript und Node.js. | Vor dem Anlegen der Anwendungsprojekte; anschließend im README festhalten. |
| Hosting und Homepage | Anbieter, Budget, Betriebsverantwortung, URL-Pfad und Einbindung der Angular-SPA; möglichst gemeinsame Domain mit der API. | Vor der Hosting-Einrichtung und der endgültigen Cookie-Konfiguration. |
| Anmeldung | Freie Konfiguration und Anmeldung spätestens beim Absenden sind empfohlen; Gastanfragen sind noch nicht beschlossen. | Vor Umsetzung der Benutzerzuordnung und des Anfrageformulars. |
| Kombinationsregeln | Ob sich Komponenten ausschließen und welche Einschränkungen tatsächlich gelten. | Vor Umsetzung einer Regelverwaltung oder entsprechender Auswahlprüfung. |
| Preisberechnung | Verkaufsland, Netto-/Bruttopreise, Steuerregeln, Rundung und Berücksichtigung möglicher Lieferkosten; Besonderheiten der Schweiz. | Vor dem endgültigen Preismodell und der fachlichen Abnahme der Preisberechnung. |
| PDF-Inhalt und Speicherung | Benötigte Angaben, Bibliothek und Lizenz, Speicherung der PDF-Dateien oder reproduzierbare Erzeugung sowie Versionierung und Aufbewahrung. | Vor Umsetzung der Dokumenterstellung und Dokumentablage. |
| E-Mail-Versand | Ob ein Versand benötigt wird und welcher Dienst ihn gegebenenfalls übernimmt. | Vor Umsetzung einer Versandfunktion; ein Versanddienst wäre eine zusätzliche externe Schnittstelle. |
| Bearbeitungsstatus | Endgültige Statuswerte und erlaubte Übergänge. | Vor Umsetzung der Statusbearbeitung im Adminbereich. |
| Datensicherung | Backupintervall, Aufbewahrungsdauer und Verantwortlichkeit für Wiederherstellung. | Vor dem produktiven Betrieb; Wiederherstellung vor Abnahme prüfen. |
| Abnahme | Termin und messbare Zielwerte aus dem Product Goal. | Vor der verbindlichen Abnahmeplanung. |

Die Teamentscheidungen werden mit Begründung in diesem Dokument nachgetragen. Fachliche Regeln, PDF-Inhalte und der Ablauf der manuellen ERP-Übernahme werden mit der Firma abgestimmt. Eine 3D-Vorschau wird nur bei einer späteren ausdrücklichen Erweiterung des Projektumfangs geplant.
