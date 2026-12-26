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
| E-Mail-Versand | Brevo HTTP-API aus dem .NET-Backend | Eingangsbestätigung an den Kunden und Benachrichtigung aller Admins über neue gespeicherte PDFs, Absender `faschang@backöfen.at`. Einrichtung gemäß F-06.6. |
| Hintergrundverarbeitung | Persistente Versandaufträge in PostgreSQL, Verarbeitung durch einen BackgroundService im vorhandenen ASP.NET-Core-Backend | Anfrage und Versandauftrag werden gemeinsam gespeichert. Nach einem Neustart bleiben offene Aufträge erhalten. Ein externer Queue-Dienst ist dafür nicht erforderlich. Wiederholungen richten sich nach Abschnitt 4.6. |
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
| Konfigurationsdokument | Dokument-ID, Anfrage-ID, Erstellungszeitpunkt und Dokumentversion der PDF-Konfigurationsübersicht; PDF-Datei als Binärdaten in PostgreSQL; Abruf über eine berechtigungsgeprüfte Backend-Route. |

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
8. Nach erfolgreicher PDF-Erstellung speichert das Backend die Anfrage mit ihren Positionen und der PDF-Datei samt Dokument-ID und Version als einen Vorgang in PostgreSQL.
9. Erst nach erfolgreichem Abschluss erhält der Kunde die Bestätigung. Anfrage und gespeichertes PDF sind dann im Kundenkonto und im Admin-Dashboard verfügbar. Nach der Speicherung werden die Kundenbestätigung und die Benachrichtigungen an alle Admins ausgelöst.

Scheitert die PDF-Erstellung, bricht das Backend das Absenden vor dem Speichern der Anfrage ab. Die Website behält Auswahl und Formulareingaben bei und zeigt den Grund des PDF-Fehlers in verständlicher Sprache an. Der Kunde kann das Absenden mit denselben Eingaben erneut auslösen.

## 4.2 Manuelle Weiterbearbeitung in AMS-ERP

Der Verkäufer verwendet die PDF-Konfigurationsübersicht, um die Kundenwünsche manuell in AMS-ERP zu übernehmen. Das offizielle Angebot sowie die anschließende Auftrags-, Liefer- und Rechnungsabwicklung verbleiben im ERP-System. Der Konfigurator erstellt kein offizielles Angebot. Eine automatische ERP-Anbindung ist zunächst nicht vorgesehen.

## 4.3 Verwaltung

Admins pflegen Optionen und Preise und bearbeiten eingegangene Anfragen. Als mögliche Statuswerte werden Neu, In Bearbeitung, In AMS-ERP übernommen und Abgeschlossen vorgeschlagen. Die Übernahme wird manuell vermerkt; ein automatischer Statusabgleich mit AMS-ERP ist nicht vorgesehen.

## 4.4 Eingangsbestätigung per E-Mail und Adminbenachrichtigung

Nach dem erfolgreichen Speichervorgang aus Abschnitt 4.1 versendet ein Backend-Service über `POST https://api.brevo.com/v3/smtp/email` die Bestätigung an die E-Mail-Adresse des anfragenden Kunden. Die Anwendung verwendet die gespeicherte Anfrage als Grundlage. Der Absender ist fest auf `faschang@backöfen.at` konfiguriert. Für Domainverifizierung und technische Adressverarbeitung ist die internationale Domain korrekt zu berücksichtigen. Keine abweichende Absenderadresse automatisch einsetzen.

Brevo-Konto, Absender- und Domainverifizierung sowie API-Schlüssel sind Voraussetzungen aus F-06.6. Der Schlüssel wird im `api-key`-Header ausschließlich vom Backend übermittelt. Siehe die [Brevo-Versanddokumentation](https://developers.brevo.com/docs/send-a-transactional-email) und [Absenderverifizierung](https://developers.brevo.com/docs/getting-started-with-senders-and-domains).

Eine API-Annahme beweist noch keine Zustellung ins Postfach. Der Versandstatus bleibt von der Speicherung der Anfrage getrennt. Bei API-Fehler oder Timeout bleibt die Anfrage erhalten. Ein unklarer Versandstatus darf keine automatische erneute Anfrage oder blinde Versandwiederholung auslösen. Keine Mail bei fehlgeschlagener PDF-Erstellung oder Speicherung. Die Anwendung protokolliert Versandfehler und gegebenenfalls die Brevo-Nachrichtenkennung, ohne API-Schlüssel oder vollständige Nachrichteninhalte zu protokollieren.

Der Wortlaut, Anzeigename, eine mögliche Antwortadresse und ein möglicher PDF-Anhang werden noch abgestimmt. Für jedes neu gespeicherte PDF erhalten außerdem alle Konten mit Adminrolle eine eigene Benachrichtigung gemäß F-06.7 über denselben Brevo-Dienst und Absender. Die Mail nennt die Anfrage und enthält einen Link zur geschützten Admin-Detailansicht. Die Empfänger werden aus den Adminrollen ermittelt. Ein einzelner Versandfehler verhindert die übrigen Versandversuche nicht. Je Dokument-ID und Admin wird der Versandstatus getrennt geführt. Ein erneuter Abruf derselben Datei löst keine Mail aus. Kontoaktionsmails bleiben gesondert festzulegen.

## 4.5 Speicherung und Abruf von PDF-Dateien

Die tatsächlichen PDF-Dateien werden als Binärdaten im Konfigurationsdokument in PostgreSQL gespeichert. Dokument-ID, Anfrage-ID, Erstellungszeitpunkt und Version gehören zum Datensatz. Diese Festlegung nutzt die vorhandene Datenbank und bezieht PDF-Dateien in das Datenbankbackup ein. Eine spätere Änderung des Speichermediums muss denselben dauerhaften und geschützten Abruf gewährleisten.

Eine neu erzeugte Version wird als neuer Datensatz gespeichert. Das Original wird erhalten. Jede neue gespeicherte Dokument-ID löst F-06.7 aus. Diese Regel führt keinen zusätzlichen Auftrag für eine manuelle PDF-Neuerzeugung ein. Anzeigen und Herunterladen lesen die gespeicherte Datei.

F-11.2 listet die PDF-Versionen in der Admin-Detailansicht. Das Backend prüft vor dem Dateistream die Adminrolle oder die Berechtigung des anfragenden Kunden für die zugehörige Anfrage. Der E-Mail-Link führt zur Anmeldung beziehungsweise geschützten Detailansicht. Die Dateien werden nicht im öffentlichen Webroot abgelegt. Backup und Wiederherstellung sichern Datei und Metadaten gemeinsam. Aufbewahrung und Löschung richten sich nach den noch abzustimmenden Regeln aus Q-08.

## 4.6 Verbindlicher Ablauf für Speicherung und Versand

### Verarbeitung einer neuen Anfrage

1. Das Backend prüft Anmeldung, Auswahl, Kontaktangaben und Preis gemäß Abschnitt 4.1. Die Empfängeradresse für die Kundenbestätigung stammt aus dem Konto des angemeldeten Kunden. Die Adresse wird für diesen Vorgang festgehalten. Unabhängig davon bleiben die zusätzlichen Kontaktpflichtfelder offen.
2. Der PDF-Generator erzeugt die Datei aus genau dem geprüften Anfragezustand. Ein Fehler beendet den Vorgang vor der Speicherung.
3. Innerhalb einer Datenbanktransaktion werden Anfrage, Positionen, PDF-Datei und die zugehörigen Versandaufträge gespeichert. Ein Fehler rollt die gesamte Transaktion zurück. Erst nach erfolgreichem Commit dürfen Mailaufträge verarbeitet werden.
4. Pro neuer Anfrage entsteht ein Auftrag für die Kundenbestätigung. Pro neuem PDF wird die Menge der Admin-Konten ermittelt und ein Auftrag je Admin erzeugt. Diese Empfängermenge wird bei der Erstellung der Aufträge festgehalten. Die Rollenprüfung ist unmittelbar vor der Versandübergabe erneut durchzuführen, damit ein inzwischen entzogener Adminzugriff nicht zur Benachrichtigung berechtigt.
5. Die Website bestätigt die gespeicherte Anfrage mit ihrer Kennung. Sie kann einen noch ausstehenden Mailversand anzeigen. Der Kunde muss eine gespeicherte Anfrage wegen einer fehlenden Mail nicht erneut absenden.
6. Ein BackgroundService verarbeitet die offenen Versandaufträge über die Brevo-API. Ein Neustart vor der Verarbeitung verliert die Aufträge nicht. Mehrere parallele Verarbeiter dürfen denselben Auftrag nicht gleichzeitig übernehmen.

Die Ermittlung der Admins in diesem Abschnitt konkretisiert den Versandzeitpunkt aus F-06.7. Später neu angelegte Admin-Konten erhalten keine rückwirkenden Benachrichtigungen für bereits angelegte Versandaufträge. Hat ein Admin keine verwendbare Adresse, bleibt dieser Empfänger mit Fehlergrund dokumentiert. Die anderen Empfänger werden verarbeitet.

### Daten für Dokumente und Versandaufträge

| Datensatz | Wesentliche Felder und Regeln |
|---|---|
| Konfigurationsdokument | Dokument-ID, Anfrage-ID, Version, Erstellungszeitpunkt in UTC, PDF-Binärdaten und Dateiname. Eindeutige Kombination aus Anfrage und Version. Die Datei wird nach dem Speichern unverändert gelesen. |
| Versandauftrag | Auftrags-ID, Art Kundenbestätigung oder Adminbenachrichtigung, Anfrage-ID, gegebenenfalls Dokument-ID, Empfängerkonto-ID, Empfängeradresse zum Auslösezeitpunkt, Zustand, Versuchszähler, Zeitpunkte und gegebenenfalls Brevo-Nachrichtenkennung. |
| Eindeutigkeit | Kundenbestätigung je Anfrage und Kundenkonto. Adminbenachrichtigung je Dokument und Adminkonto. Datenbankseitig gegen doppelte Aufträge absichern. Zwei Admin-Konten mit gleicher Adresse gelten als zwei Empfängerkonten. |
| Fehlernachweis | Fehlerklasse und bereinigter technischer Grund am Auftrag. Keine API-Schlüssel, vollständigen Nachrichtentexte oder vollständigen Kontaktdatensätze in Logs. |

Der Versandauftrag ist kein Bearbeitungsstatus der Anfrage. Eine vom Vertrieb bearbeitete Anfrage kann unabhängig davon einen fehlgeschlagenen Mailauftrag haben. Die Aufbewahrung der Empfängerdaten und Versandnachweise ist mit Q-08 abzustimmen.

Nach Wiederherstellung eines Backups bleibt die Verarbeitung der Versandaufträge zunächst pausiert. Eine Betriebsperson gleicht den wiederhergestellten Stand mit den Brevo-Nachweisen ab, bevor offene Aufträge freigegeben werden. Ein älterer Datenbankstand kann einen Auftrag als offen enthalten, der vor der Störung bereits übergeben wurde.

### Zustände und Fehlerbehandlung

| Zustand | Bedeutung | Weiteres Verhalten |
|---|---|---|
| Ausstehend | Noch kein Versandversuch gestartet | Nach erfolgreichem Commit verarbeiten, auch nach einem Neustart. |
| In Verarbeitung | Auftrag wurde exklusiv übernommen | Kein zweiter paralleler Aufruf. Ein Neustart in diesem Zustand kann einen unklaren Ausgang hinterlassen. |
| Angenommen | Brevo hat den Auftrag bestätigt | Nachrichtenkennung speichern. Daraus keine bestätigte Postfachzustellung ableiten. Nicht erneut übermitteln. |
| Fehlgeschlagen | Eine eindeutige Ablehnung oder eine fehlende Konfiguration verhindert den Versand | Fehler dokumentieren und andere Empfänger weiterverarbeiten. Nach Behebung kann eine berechtigte Betriebsperson denselben Auftrag kontrolliert erneut freigeben. Dafür wird kein zusätzliches Admin-UI vorausgesetzt. |
| Unklar | Timeout, Verbindungsabbruch nach möglicher Übergabe oder Neustart während eines nicht abschließend protokollierten Aufrufs | Keine automatische Wiederholung. Zuerst Brevo-Versandnachweise anhand des Vorgangs prüfen. Eine erneute Freigabe und ihr Grund werden dokumentiert. |
| Übersprungen | Vor Übergabe besteht die Adminrolle nicht mehr | Keinen Versand auslösen und den Grund festhalten. |

Eine exakt einmalige Zustellung kann die Anwendung gegenüber einem externen Maildienst nicht garantieren. Die Eindeutigkeit der Aufträge verhindert doppelte eigene Auslöser. Unklare Übergaben erfordern die oben beschriebene Prüfung. Automatische Webhook-Verarbeitung für spätere Zustellereignisse ist bisher nicht beauftragt.

### Adminansicht und geschützter PDF-Abruf

Die Anfrage-Detailansicht zeigt die vorhandenen Dokumente mit Version, Erstellungszeitpunkt und Dateiname. Die neueste Version steht zuerst. „PDF öffnen“ lädt die gespeicherten Bytes. Der Abruf verändert weder das Dokument noch seinen Versandstatus. Für eine vorhandene ältere Version gilt dieselbe Berechtigungsprüfung.

Die folgenden Routen sind für die spätere Implementierung als Schnittstellenvertrag vorgesehen und noch nicht vorhanden.

| Route | Verhalten |
|---|---|
| GET /api/admin/requests/{requestId}/documents | Nur Admin. Liefert eine Liste mit id, version, createdAt, fileName und downloadUrl. PDF-Binärdaten gehören nicht in die JSON-Liste. |
| GET /api/admin/requests/{requestId}/documents/{documentId} | Nur Admin. Prüft auch die Zuordnung zur Anfrage und liefert die gespeicherte Datei mit Content-Type application/pdf. |
| GET /api/requests/{requestId}/documents/{documentId} | Nur der Kunde, dem die Anfrage gehört. Eine Adminansicht wird dadurch nicht freigegeben. |

Ohne Anmeldung antwortet die API mit HTTP 401. Ein angemeldetes Konto ohne Adminrolle erhält am Admin-Endpunkt HTTP 403. Bei fehlender Datei, falscher Zuordnung oder einem fremden Kundendokument liefert der Kundenabruf HTTP 404. Dateinamen dürfen keine ungeprüften Pfade enthalten. Der Browser erhält private Antworten ohne öffentlichen Cache. Ein bloßer Besitz der URL berechtigt nicht zum Zugriff.

Der Adminlink in der Mail verwendet die konfigurierte öffentliche Basisadresse und die Route /admin/requests/{requestId} mit der Dokument-ID als Auswahlparameter. Nach Anmeldung und Rollenprüfung wird das referenzierte Dokument ausgewählt. Die Basisadresse kommt aus der Backend-Konfiguration, nicht aus ungeprüften Request-Headern. Ein fehlender oder fehlerhafter Link darf nicht durch eine öffentliche PDF-Adresse ersetzt werden.

### Noch abzustimmende Inhalte

Die Adminmail benötigt mindestens Anfragekennung und den geschützten Link. Der genaue Wortlaut, Betreff, Anzeigename und eine mögliche Antwortadresse bleiben abzustimmen. Für die Kundenbestätigung gilt ebenfalls die offene Textfreigabe. Ein PDF-Anhang ist noch nicht bestätigt. Bis zur Entscheidung darf daraus keine Pflicht zum Versand des PDF-Inhalts per E-Mail abgeleitet werden. Die Einrichtung aus F-06.6 ist eine auszuführende Aufgabe, keine fehlende Anbieterentscheidung.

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

Im Backend prüft `CompatibilityValidator.TryValidate` den Auswahlstand gegen den Katalogstand, mit dem der Regelsatz geladen wurde. Der Rückgabewert gibt an, ob die Eingabe gültig war. Für gültige Eingaben enthält das Ergebnis je verletzter Regel die Regel-ID und beide Options-IDs. Die Anbindung in S2-07 bildet das Ergebnis auf die vereinbarten HTTP-Antworten ab.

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
| PDF-Inhalt, Lizenz und Aufbewahrung | Zusätzliche Angaben, QuestPDF-Lizenzberechtigung der Firma und Aufbewahrungsregeln. Die PDF-Dateien werden gemäß Abschnitt 4.5 dauerhaft mit Version gespeichert. | Vor Umsetzung der Dokumenterstellung; Lizenz vor produktiver Verwendung klären. |
| E-Mail-Inhalt | Wortlaut, Anzeigename, Antwortadresse und PDF-Anhang der Eingangsbestätigung. Brevo und `faschang@backöfen.at` sind festgelegt. Konto und Verifizierung gehören zu F-06.6. | Vor der vollständigen Abnahme von F-06.5. |
| Bearbeitungsstatus | Endgültige Statuswerte und erlaubte Übergänge. | Vor Umsetzung der Statusbearbeitung im Adminbereich. |
| Datensicherung | Backupintervall, Aufbewahrungsdauer, Wiederherstellungsverfahren, maximale Wiederherstellungszeit und zulässiger Datenverlust. | Vor dem produktiven Betrieb; Wiederherstellung vor Abnahme prüfen. |
| Abnahme | Termin und messbare Zielwerte aus dem Product Goal. | Vor der verbindlichen Abnahmeplanung. |
