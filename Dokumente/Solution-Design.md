# Solution Design – Holzbackofen-Konfigurator

Dieses Dokument beschreibt den technischen Entwurf zur Umsetzung des Product Goals. Der vereinbarte Stack besteht aus Angular mit TypeScript im Frontend und C# mit ASP.NET Core sowie Entity Framework Core im Backend. Weitere Empfehlungen und noch offene Entscheidungen sind entsprechend gekennzeichnet.

# 1. Tech Stack

| Bereich | Technologie / Entscheidung | Begründung |
| --- | --- | --- |
| Frontend | Angular mit TypeScript | Komponenten für Konfigurator, Kundenkonto und Adminbereich; Angular Router übernimmt die Seitennavigation. |
| Backend | ASP.NET Core Web API auf .NET 10 LTS | Zentrale Verarbeitung von Preisberechnung, Anfragen, Berechtigungen und PDF-Erstellung. |
| Sprache | C# im Backend, TypeScript im Frontend, HTML und CSS | Klare Zuständigkeiten und typisierte Datenmodelle auf beiden Seiten. |
| UI | Responsive Angular-Komponenten und CSS | Bedienung auf Desktop, Tablet und Smartphone. Eine zusätzliche UI-Bibliothek ist noch offen. |
| State Management | Angular Signals in einem Konfigurator-Service | Verwaltet die ausgewählten Bestandteile, Vorschau und angezeigten Preise. Eine zusätzliche State-Bibliothek ist zunächst nicht vorgesehen. |
| Authentifizierung | Empfehlung: ASP.NET Core Identity mit HttpOnly-Cookies | Benutzerverwaltung und Rollen Kunde/Admin; Berechtigungen werden im Backend geprüft. |
| Datenbank | PostgreSQL | Speichert Benutzer, Optionen, Preise und Anfragen. Lokale und gehostete Datenbank verwenden dieselbe Hauptversion. |
| ORM | Entity Framework Core 10 mit Npgsql.EntityFrameworkCore.PostgreSQL 10 | Datenbankzugriff und versionierte Schemaänderungen durch Migrationen. |
| Ofenvorschau | Erste Umsetzung: 2D-Vorschau mit transparenten Bildschichten | Gewählte Bauteile werden in einer festen Perspektive kombiniert. Eine 3D-Vorschau wäre eine spätere Erweiterung. |
| Navigation | Angular Router | Routen für Konfigurator, Anmeldung, eigene Anfragen und Adminbereich. |
| Formulare | Angular Reactive Forms | Strukturierte Formulare mit Eingabeprüfung für Anmeldung, Anfragen und Verwaltung. |
| API | HTTP mit JSON; Angular HttpClient; Beschreibung über OpenAPI | Angular-Services bündeln API-Aufrufe und Fehlerbehandlung; OpenAPI beschreibt den gemeinsamen Schnittstellenvertrag. |
| API-Validierung | Serverseitige Eingabe- und Fachprüfung | Prüft Pflichtfelder, verfügbare Optionen und Preise; Kombinationsregeln nur, wenn entsprechende Einschränkungen fachlich bestätigt sind. |
| PDF-Erstellung | QuestPDF im Backend | Erzeugt die PDF-Konfigurationsübersicht für die manuelle Datenübernahme in AMS-ERP. Das offizielle Angebot entsteht im ERP-System. Vor einem produktiven Einsatz muss die Lizenzberechtigung der Firma geprüft und gegebenenfalls eine kostenpflichtige Lizenz eingeplant werden. |
| Hintergrundjobs | Zunächst keine eigene Job-Infrastruktur vorgesehen | Bei späterem Hintergrundversand oder längeren PDF-Aufgaben erneut bewerten. |
| CI/CD | GitHub Actions für Build und Tests; Railway für Deployment der Testversion | Pull Requests werden geprüft. Nach erfolgreichem Merge auf `main` wird die gemeinsame Testversion aktualisiert. |
| Monitoring | ASP.NET Core `ILogger` mit Konsolenausgabe und Erreichbarkeitsprüfung | Strukturierte Logs und Railway-Betriebsansicht machen Fehler bei Anfragen und Dokumenterstellung nachvollziehbar. |

## 1.1 Infrastruktur

| Komponente | Entwurf | Begründung |
| --- | --- | --- |
| Hosting | Railway für die gemeinsame Testumgebung; produktiver Anbieter mit der Firma abzustimmen | Die Testversion erhält eine eigene URL und Testdaten. Kosten und Betriebsverantwortung für echte Kunden werden vor der Veröffentlichung geklärt. |
| Frontend-Betrieb | Angular als clientseitige Single-Page Application (SPA); statische Build-Dateien werden von ASP.NET Core ausgeliefert | Eine Webanwendung stellt Oberfläche unter `/` und API unter `/api` bereit. Für Frontend-Routen ist ein Fallback auf `index.html` nötig; `/api` bleibt davon ausgenommen. Serverseitiges Rendering ist zunächst nicht vorgesehen. |
| Datenbank | Eigener PostgreSQL-Dienst auf Railway für die Testumgebung; lokal PostgreSQL über Docker Compose | Testdaten bleiben von späteren Produktivdaten getrennt. Daten überstehen Neustarts und Deployments. |
| Transport | HTTPS | Schützt Anmeldung und übertragene Kundendaten. |
| Secrets Management | Umgebungsvariablen bzw. Secret-Verwaltung des Hosters; lokal .NET User Secrets | Zugangsdaten werden außerhalb des Repositorys verwaltet. |
| Logging | ASP.NET Core `ILogger` und Konsolenausgabe | Technische Fehler dokumentieren, ohne Passwörter oder vollständige Kundendaten zu protokollieren. Zunächst keine zusätzliche Logging-Bibliothek. |
| Backup | Automatisierte Datenbanksicherung und geprüfte Wiederherstellung | Erfüllt die Zuverlässigkeitsanforderung aus dem Product Goal. Intervall und Aufbewahrung sind noch festzulegen. |
| Entwicklung | .NET SDK 10, Node.js 26 LTS, npm und projektlokale Angular CLI 22 | Versionen, Startbefehle und lokale Konfiguration werden im README dokumentiert. Ein Entwicklungsproxy leitet `/api` an das lokale Backend weiter. |

## 1.2 Entwicklungs- und Testaufbau

Die folgenden Festlegungen beschreiben den Aufbau, der mit der Hello-World-Anwendung umgesetzt wird. Sie sind noch keine Behauptung, dass die Infrastruktur bereits eingerichtet ist.

| Bereich | Festlegung |
| --- | --- |
| Versionen | .NET SDK und ASP.NET Core 10 LTS; EF Core und Npgsql-Provider 10; Angular und Angular CLI 22; Node.js 26 LTS; TypeScript 6.0.x im von Angular 22 unterstützten Bereich. Die tatsächlich verwendeten Paketversionen werden beim Anlegen der Projekte in `global.json`, `.nvmrc` und Lockfiles festgehalten. |
| Projektstruktur | `backend/Faschang.Api/` für die Web API, `backend/Faschang.Tests/` für Backend-Tests, `frontend/` für Angular, `compose.yaml` für die lokale Datenbank, `Dockerfile` für die Bereitstellung und `.github/workflows/ci.yml` für die automatische Prüfung. |
| Lokal starten | Das README dokumentiert Installation, `docker compose up -d` für PostgreSQL, `dotnet run` für das Backend und `npm ci` sowie `npm start` für das Frontend. Die Angular-CLI wird aus dem Projekt verwendet; Zugangsdaten stehen nicht im Repository. |
| Hello World | Die API liefert unter `/api/hello` eine einfache Antwort. Die Angular-Startseite ruft den Endpunkt über den lokalen `/api`-Proxy auf und zeigt die Antwort. Ein zweites Teammitglied prüft den Start anhand des README. Für diesen ersten Durchstich ist noch keine Datenbankabfrage nötig. |
| CI | GitHub Actions läuft bei Pull Requests und nach Änderungen auf `main`. Der Workflow stellt .NET und Node.js bereit, führt `dotnet restore`, `dotnet build`, `dotnet test`, `npm ci` und `npm run build` aus. Frontend-Tests werden ergänzt, sobald prüfbare Komponenten oder Services vorhanden sind. |
| Gemeinsamer Test | Auf Railway wird eine Testumgebung mit einer eigenen URL eingerichtet. Ein Docker-Build erstellt Angular und ASP.NET Core; ASP.NET Core liefert die Angular-Dateien und die API aus einem Webdienst aus. PostgreSQL läuft als eigener Dienst mit Testdaten. Railway übernimmt Änderungen von `main` erst nach erfolgreichen GitHub-Prüfungen. |

Eine spätere Produktivumgebung erhält eigene Konfiguration und eine getrennte Datenbank. Vor einem Kundenbetrieb werden Domain, Zuständigkeit, laufende Kosten, Datensicherung und Wiederherstellung mit der Firma festgelegt.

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
| PDF | Konfigurationsübersicht aus demselben geprüften Datenstand erzeugen, der beim erfolgreichen Absenden gespeichert wird. |
| Benutzerverwaltung | Anmeldung, Rollen und Zugriff auf eigene bzw. alle Anfragen prüfen. |

Angular-Komponenten bilden die Oberfläche ab; Angular Router steuert die Navigation. Services bündeln API-Zugriffe über HttpClient und den gemeinsam benötigten Konfigurationszustand. Reactive Forms unterstützen die Formularverarbeitung. Fachliche Logik und verbindliche Validierung werden zentral im .NET-Backend umgesetzt. Die Backend-Module können gemeinsam in einer Anwendung betrieben werden.

# 3. Datenmodell – Entwurf

| Datensatz | Wesentliche Inhalte |
| --- | --- |
| Benutzer | Benutzer-ID, Name, E-Mail und Rolle. Für die Anmeldung gilt die Empfehlung aus dem [Tech Stack](#1-tech-stack). |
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


## 3.2 Preisbezogene Daten

Welche Preise als Netto- oder Bruttopreise geführt werden und wie Verkaufsland, Steuern und mögliche Lieferkosten einfließen, wird mit der Firma geklärt. Daraus ergeben sich zusätzliche Felder, beispielsweise Verkaufsland, Preisbasis, Steuersatz und Lieferkosten. Diese sind noch kein festgelegtes Schema. Nach der Entscheidung werden die für die Berechnung verwendeten Werte zusammen mit der Anfrage gespeichert, damit historische Preise nachvollziehbar bleiben.

# 4. Zentrale Abläufe

## 4.1 Ofen konfigurieren und Anfrage senden

1. Das Frontend lädt verfügbare Optionen aus der API.
2. Der Kunde wählt Grundkorpus, Seitenwände, Dach und Zubehör.
3. Die 2D-Vorschau aktualisiert sich; das Backend liefert den berechneten Preis nach den vereinbarten Preisregeln. Fachlich bestätigte Kombinationseinschränkungen werden berücksichtigt sowie Landabhängigkeiten.
4. Eine Zusammenfassung zeigt die Auswahl und den aktuellen Preis.
5. Beim Absenden prüft das Backend Auswahl, Kontaktdaten und Berechtigung erneut. Ein vom Browser übermittelter Gesamtpreis wird nicht als maßgeblich übernommen.
6. Falls sich der Preis seit der Zusammenfassung geändert hat, wird er vor der endgültigen Bestätigung erneut angezeigt.
7. Das Backend erzeugt die PDF-Konfigurationsübersicht aus der geprüften Auswahl, den Kontaktdaten und dem bestätigten Preisstand.
8. Nach erfolgreicher PDF-Erstellung speichert das Backend die Anfrage mit ihren Positionen und der Zuordnung zum abrufbaren PDF als einen Vorgang.
9. Erst nach erfolgreichem Abschluss erhält der Kunde die Bestätigung. Anfrage und PDF sind dann im Kundenkonto und im Admin-Dashboard verfügbar.

Scheitert die PDF-Erstellung, bricht das Backend das Absenden vor dem Speichern der Anfrage ab. Die Website behält Auswahl und Formulareingaben bei und zeigt den Grund des PDF-Fehlers in verständlicher Sprache an. Der Kunde kann das Absenden mit denselben Eingaben erneut auslösen.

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

## Sprint-2-API

Dieser Vertrag gilt für den [Demobestand und die acht Aufgaben](Sprint-2.md). Die Umgebungsvariable `DemoCatalog__Enabled=true` aktiviert ihn lokal oder in der Railway-Testumgebung. Ohne explizite Aktivierung keine Demodaten ausliefern. Beide Endpunkte sind ohne Anmeldung aufrufbar und speichern nichts. JSON verwendet camelCase und IDs als Zeichenketten mit exakter Schreibweise.

**GET /api/catalog** liefert HTTP 200. Beispiel für das Antwortformat mit einer einzelnen Kategorie (im Sprint alle vier liefern):

```json
{"categories":[{"id":"body","name":"Grundkorpus","required":true,"options":[{"id":"B1","name":"Korpus A"},{"id":"B2","name":"Korpus B"}]}]}
```

Das Backend filtert nach Aktivstatus. Eine Kategorie ohne aktive Optionen enthält `"options":[]`. Pflichtwert und Bezeichnungen kommen ausschließlich aus dem Katalog.

**POST /api/configurations/validate** nimmt den vollständigen aktuellen Auswahlstand entgegen, auch wenn noch Pflichtoptionen fehlen. Beispiel einer Anfrage mit zwei Konflikten:

```json
{"optionIds":["B1","S1","D2","Z1"]}
```

HTTP 200 bedeutet, dass die Prüfung ausgeführt wurde. Die Reihenfolge der Konflikte und ihrer IDs ist unerheblich.

```json
{"conflicts":[{"ruleId":"R1","optionIds":["B1","D2"]},{"ruleId":"R2","optionIds":["S1","D2"]}]}
```

- Bei kompatibler Auswahl, auch bei leerer Liste, lautet die Antwort `{"conflicts":[]}`. Das ist keine Freigabe zum Absenden.
- HTTP 400 bei fehlender oder fehlerhafter Liste, doppelten, unbekannten oder nicht aktiven IDs sowie mehreren Optionen derselben Demo-Kategorie. Beispiel einer Fehlerantwort im ProblemDetails-Format: `{"status":400,"title":"Ungültige Auswahl"}`.
- Wenn keine Katalogquelle verfügbar ist, antworten beide Endpunkte mit HTTP 503. Fehler und ausstehende Antworten gelten nie als bestandene Prüfung. Der Browser behält die Auswahl und wertet nur die Antwort des jüngsten Prüfaufrufs zum aktuellen Stand aus.

# 6. Umsetzung und Prüfung

Die Umsetzung folgt dem dokumentierten Sprint- und Git-Ablauf: kleine Aufgaben, Feature-Branches, Build und Tests, Pull Request und Prüfung durch mindestens eine andere Person vor dem Merge.

1. Produktkatalog, Auswahl und Preisberechnung.
2. 2D-Vorschau und Konfigurationszusammenfassung. Eine 3D-Vorschau ist eine mögliche spätere Erweiterung und gehört nicht zur ersten Umsetzung.
3. Anmeldung, Speicherung und eigene Anfragen.
4. PDF-Konfigurationsübersicht und Admin-Verwaltung mit manuell dokumentierter Übernahme in AMS-ERP.
5. Abnahme, mobile Bedienung sowie Backup und Wiederherstellung.

Besonders relevante Prüffälle sind korrekte Preise nach den vereinbarten Länder-, Steuer- und Lieferkostenregeln, Zugriff auf fremde Anfragen, Adminberechtigungen und unveränderte historische Preise. Unzulässige Kombinationen werden geprüft, sofern fachliche Einschränkungen bestätigt sind. Zusätzlich wird der vollständige Ablauf von der Konfiguration bis zur PDF-Konfigurationsübersicht geprüft. Ein Verkäufer prüft an einem Beispielfall, ob sich die erforderlichen Angaben manuell in AMS-ERP übernehmen lassen. Die Kernfunktionen werden in aktuellen Versionen von Chrome, Safari, Firefox und Edge geprüft. CI-Prüfungen berücksichtigen sowohl .NET als auch das Angular-Frontend: Backend-Build und Tests sowie Frontend-Build und relevante Komponenten- und Service-Tests. Direkte Aufrufe und Neuladen von Frontend-Routen sowie Anmeldung und API-Zugriff werden beim Deployment geprüft.

# 7. Offene Entscheidungen und Klärungszeitpunkte

| Entscheidung | Noch zu klären | Spätestens erforderlich |
| --- | --- | --- |
| Testumgebung | Die Railway-Test-URL steht im [README](../README.md). Offen ist die PostgreSQL-Hauptversion. | Vor den ersten Migrationen. |
| Produktivhosting und Homepage | Anbieter, Budget, Domain und Einbindung in die bestehende Homepage. | Vor der Veröffentlichung für Kunden und der endgültigen Cookie-Konfiguration. |
| Kontoabläufe | Registrierung (F-09.4), Passwortzurücksetzung (F-09.5) und Kontolöschung einschließlich der Behandlung bestehender Anfragen und PDFs (F-09.6). Für das Absenden gilt F-09.3. | Jeweils vor Umsetzung der betroffenen Kontoaktion. |
| Kombinationsregeln | Ob sich Komponenten ausschließen und welche Einschränkungen tatsächlich gelten. | Vor produktiver Regelverwaltung oder Prüfung mit realen Daten. |
| Preisberechnung | Verkaufsland, Netto-/Bruttopreise, Steuerregeln, Rundung und Berücksichtigung möglicher Lieferkosten; Besonderheiten der Schweiz. | Vor dem endgültigen Preismodell und der fachlichen Abnahme der Preisberechnung. |
| PDF-Inhalt, Lizenz und Speicherung | Benötigte Angaben, QuestPDF-Lizenzberechtigung der Firma, Speicherung der PDF-Dateien oder reproduzierbare Erzeugung sowie Versionierung und Aufbewahrung. | Vor Umsetzung der Dokumenterstellung; Lizenz vor produktiver Verwendung klären. |
| E-Mail-Versand | Ob ein Versand benötigt wird und welcher Dienst ihn gegebenenfalls übernimmt. | Vor Umsetzung einer Versandfunktion; ein Versanddienst wäre eine zusätzliche externe Schnittstelle. |
| Bearbeitungsstatus | Endgültige Statuswerte und erlaubte Übergänge. | Vor Umsetzung der Statusbearbeitung im Adminbereich. |
| Datensicherung | Backupintervall, Aufbewahrungsdauer, Wiederherstellungsverfahren, maximale Wiederherstellungszeit und zulässiger Datenverlust. | Vor dem produktiven Betrieb; Wiederherstellung vor Abnahme prüfen. |
| Abnahme | Termin und messbare Zielwerte aus dem Product Goal. | Vor der verbindlichen Abnahmeplanung. |
