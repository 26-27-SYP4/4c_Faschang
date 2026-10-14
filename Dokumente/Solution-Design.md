# Solution Design – Holzbackofen-Konfigurator

Dieses Dokument beschreibt den technischen Entwurf zur Umsetzung des Product Goals. Der vereinbarte Stack besteht aus Svelte/SvelteKit mit TypeScript im Frontend und C# mit ASP.NET Core sowie Entity Framework Core im Backend. Weitere Empfehlungen und noch offene Entscheidungen sind entsprechend gekennzeichnet.

# 1. Tech Stack

| Bereich | Technologie / Entscheidung | Begründung |
| --- | --- | --- |
| Frontend | Svelte mit SvelteKit | Komponenten für Konfigurator, Kundenkonto und Adminbereich; SvelteKit übernimmt die Seitennavigation. |
| Backend | ASP.NET Core Web API | Zentrale Verarbeitung von Preisberechnung, Anfragen, Berechtigungen und PDF-Erstellung. |
| Sprache | C# im Backend, TypeScript im Frontend, HTML und CSS | Klare Zuständigkeiten und typisierte Datenmodelle auf beiden Seiten. |
| UI | Responsive Svelte-Komponenten und CSS | Bedienung auf Desktop, Tablet und Smartphone. Eine zusätzliche UI-Bibliothek ist noch offen. |
| State Management | Svelte-Zustand für die aktuelle Konfiguration | Verwaltet die ausgewählten Bestandteile, Vorschau und angezeigten Preise. |
| Authentifizierung | Empfehlung: ASP.NET Core Identity mit HttpOnly-Cookies | Benutzerverwaltung und Rollen Kunde/Admin; Berechtigungen werden im Backend geprüft. |
| Datenbank | Relationale SQL-Datenbank; PostgreSQL oder SQL Server noch offen | Speichert Benutzer, Optionen, Preise und Anfragen. |
| ORM | Entity Framework Core | Datenbankzugriff und versionierte Schemaänderungen durch Migrationen. Der Provider richtet sich nach der Datenbank. |
| Ofenvorschau | Empfehlung: 2D-Vorschau mit transparenten Bildschichten | Gewählte Bauteile werden in einer festen Perspektive kombiniert. Eine 3D-Vorschau wäre eine spätere Erweiterung. |
| API | HTTP mit JSON; Beschreibung über OpenAPI | Gemeinsamer Schnittstellenvertrag für Frontend und Backend. |
| API-Validierung | Serverseitige Eingabe- und Fachprüfung | Prüft Pflichtfelder, verfügbare Optionen, erlaubte Kombinationen und Preise. |
| PDF-Erstellung | Backend; Bibliothek noch offen, beispielsweise QuestPDF | Erzeugt das Dokument aus gespeicherten Anfrage- und Preisdaten. Lizenz vor Auswahl prüfen. |
| Hintergrundjobs | Zunächst keine eigene Job-Infrastruktur vorgesehen | Bei späterem Hintergrundversand oder längeren PDF-Aufgaben erneut bewerten. |
| CI/CD | Empfehlung: GitHub Actions | Baut und prüft Frontend und Backend bei Pull Requests. Automatisches Deployment bleibt offen. |
| Monitoring | Anwendungslogging und Erreichbarkeitsprüfung | Fehler bei Anfragen und Dokumenterstellung sollen nachvollziehbar sein. |

## 1.1 Infrastruktur

| Komponente | Entwurf | Begründung |
| --- | --- | --- |
| Hosting | Anbieter noch offen; möglichst gemeinsame Domain für Oberfläche und API | Oberfläche unter / und API unter /api vereinfachen Anmeldung und Betrieb. |
| Frontend-Betrieb | Bereitstellung mit SvelteKit; statischer Build oder Serverbetrieb noch offen | Die Wahl richtet sich nach dem Bedarf an serverseitigem Rendering und dem Hosting. |
| Datenbank | Dauerhaft betriebene SQL-Datenbank | Daten dürfen bei Neustarts oder Deployments nicht verloren gehen. |
| Transport | HTTPS | Schützt Anmeldung und übertragene Kundendaten. |
| Secrets Management | Umgebungsvariablen bzw. Secret-Verwaltung des Hosters; lokal .NET User Secrets | Zugangsdaten werden außerhalb des Repositorys verwaltet. |
| Logging | Strukturiertes Backend-Logging | Technische Fehler dokumentieren, ohne Passwörter oder vollständige Kundendaten zu protokollieren. |
| Backup | Automatisierte Datenbanksicherung und geprüfte Wiederherstellung | Erfüllt die Zuverlässigkeitsanforderung aus dem Product Goal. Intervall und Aufbewahrung sind noch festzulegen. |
| Entwicklung | .NET SDK, Node.js und Paketmanager | Versionen, Startbefehle und lokale Konfiguration werden im README dokumentiert. |

# 2. Architektur und Zuständigkeiten

Die Anwendung besteht aus einem Svelte-Frontend und einem modularen ASP.NET-Core-Backend. Das Frontend greift ausschließlich über die API auf fachliche Daten zu. Geschäftslogik und Datenbankzugriff liegen im Backend.

```text
Svelte / SvelteKit mit TypeScript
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
| Produktkatalog | Bauteile, Preise, Bilder, Verfügbarkeit und Kombinationsregeln verwalten. |
| Preisberechnung | Auswahl prüfen und maßgeblichen Gesamtpreis berechnen. |
| Anfragen | Konfiguration und Kontaktdaten speichern sowie Bearbeitungsstatus verwalten. |
| PDF | Dokument aus den gespeicherten Daten einer Anfrage erzeugen. |
| Benutzerverwaltung | Anmeldung, Rollen und Zugriff auf eigene bzw. alle Anfragen prüfen. |

SvelteKit dient der Oberfläche und Navigation. Fachliche Logik wird zentral im .NET-Backend umgesetzt. Die Backend-Module können gemeinsam in einer Anwendung betrieben werden.

# 3. Datenmodell – Entwurf

| Datensatz | Wesentliche Inhalte |
| --- | --- |
| Benutzer | Benutzer-ID, Name, E-Mail und Rolle; Anmeldung über Identity. |
| Konfigurationsoption | Kategorie (Grundkorpus, Seitenwände, Dach, Zubehör), Bezeichnung, Preis, Vorschaubild und Aktivstatus. |
| Kompatibilitätsregel | Zulässige oder ausgeschlossene Kombinationen von Optionen. Die konkrete Regelstruktur ist noch festzulegen. |
| Anfrage | Kunde, Kontaktdaten zum Anfragezeitpunkt, Erstellungszeitpunkt, Status und Gesamtpreis. |
| Anfrageposition | Gewählte Option, Bezeichnung und Einzelpreis zum Anfragezeitpunkt sowie Menge. |
| Angebotsdokument | Zugehörige Anfrage, Erstellungszeitpunkt und Dokumentversion; Speicherung noch offen. |

Eine Anfrage speichert die damaligen Bezeichnungen und Preise als eigene Werte. Spätere Änderungen am Katalog verändern bestehende Anfragen und Dokumente dadurch nicht. Bereits verwendete Optionen werden vorzugsweise deaktiviert statt gelöscht. Geldbeträge werden im Backend mit decimal und einer passenden SQL-Dezimalspalte verarbeitet.

# 4. Zentrale Abläufe

## 4.1 Ofen konfigurieren und Anfrage senden

1. Das Frontend lädt verfügbare Optionen aus der API.
2. Der Kunde wählt Grundkorpus, Seitenwände, Dach und Zubehör.
3. Die Vorschau aktualisiert sich; das Backend liefert den berechneten Preis und prüft die Kombination.
4. Eine Zusammenfassung zeigt die Auswahl und den aktuellen Preis.
5. Beim Absenden prüft das Backend Auswahl, Kontaktdaten und Berechtigung erneut. Ein vom Browser übermittelter Gesamtpreis wird nicht als maßgeblich übernommen.
6. Falls sich der Preis seit der Zusammenfassung geändert hat, wird er vor der endgültigen Bestätigung erneut angezeigt.
7. Anfrage und Positionen werden gemeinsam gespeichert.
8. Das Backend erzeugt das PDF aus diesen gespeicherten Daten.
9. Die Anfrage erscheint im Kundenkonto und im Admin-Dashboard.

Ein Fehler bei der PDF-Erstellung darf eine gespeicherte Anfrage nicht verlieren lassen. Der Fehler wird kenntlich gemacht; eine erneute Dokumenterstellung muss möglich sein.

## 4.2 Verwaltung

Admins pflegen Optionen und Preise und bearbeiten eingegangene Anfragen. Als mögliche Statuswerte werden Neu, In Bearbeitung, Angebot erstellt und Abgeschlossen vorgeschlagen. Die endgültigen Statuswerte und Übergänge sind mit der Firma abzustimmen.

# 5. Sicherheit und API

- Kunden dürfen ausschließlich auf ihre eigenen Anfragen und Dokumente zugreifen. Adminrechte werden für jede geschützte Backend-Funktion geprüft.
- Bei Cookie-Anmeldung werden HttpOnly-Cookies, HTTPS und CSRF-Schutz für schreibende Anfragen vorgesehen.
- Bei getrennten Origins werden CORS und Cookie-Einstellungen für die tatsächlich verwendeten Frontend-Adressen konfiguriert.
- Die API validiert Eingaben unabhängig von der Frontend-Prüfung und liefert einheitliche, verständliche Fehlerantworten.
- API-Datenmodelle und Endpunkte werden über OpenAPI beschrieben. Datenbankentitäten werden nicht ungeprüft als API-Vertrag verwendet.
- Datenbankzugang und andere Secrets bleiben im Backend.

# 6. Umsetzung und Prüfung

Die Umsetzung folgt dem dokumentierten Sprint- und Git-Ablauf: kleine Aufgaben, Feature-Branches, Build und Tests, Pull Request und Prüfung durch mindestens eine andere Person vor dem Merge.

1. Produktkatalog, Auswahl und Preisberechnung.
2. 2D-Vorschau und Konfigurationszusammenfassung.
3. Anmeldung, Speicherung und eigene Anfragen.
4. PDF-Erstellung und Admin-Verwaltung.
5. Abnahme, mobile Bedienung sowie Backup und Wiederherstellung.

Besonders relevante Prüffälle sind korrekte Preise, unzulässige Kombinationen, deaktivierte Optionen, Zugriff auf fremde Anfragen, Adminberechtigungen und unveränderte historische Preise. Zusätzlich wird ein vollständiger Ablauf von der Konfiguration bis zum PDF geprüft. CI-Prüfungen berücksichtigen sowohl .NET als auch das TypeScript-Frontend.

# 7. Offene Entscheidungen

- PostgreSQL oder SQL Server sowie konkrete, kompatible Technologieversionen.
- Hostinganbieter, Budget, Betriebsverantwortung und SvelteKit-Betriebsart.
- Anmeldung: Empfehlung ist freie Konfiguration und Anmeldung spätestens beim Absenden; endgültiger Ablauf noch offen.
- Verbindliche Liste erlaubter Bauteilkombinationen.
- Benötigte 2D-Bilder in gleicher Perspektive, Größe und Ausrichtung.
- Preisregeln für Steuern, Lieferung, Montage, Mengen und Rundung.
- Bedeutung des automatisch erzeugten PDFs: fertiges Angebot oder zunächst Konfigurationsübersicht mit anschließender Freigabe durch den Verkäufer.
- PDF-Bibliothek, Dokumentaufbewahrung und möglicher E-Mail-Versand. Ein Versanddienst wäre eine zusätzliche externe Schnittstelle.
- Bearbeitungsstatus, Backupintervall und Aufbewahrungsdauer.
- Abnahmetermin und messbare Zielwerte aus dem Product Goal.
