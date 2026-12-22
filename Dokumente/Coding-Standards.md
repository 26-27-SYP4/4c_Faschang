# Coding Standards für den Holzbackofen-Konfigurator

Diese Regeln gelten für Implementierung und Review. Das [Solution Design](Solution-Design.md) legt die Architektur und die API-Verträge fest. Für bestehende Dateien gilt der bisherige Ablageort. Verschiebe sie nur, wenn der Auftrag das erfordert.

## Wo lege ich eine Datei ab?

Wähle zuerst den fachlichen Bereich, etwa Katalog, Konfigurator oder Anfragen. Suche dort nach vorhandenem Code und erweitere ihn, bevor du neue Dateien anlegst. Erstelle einen Unterordner erst mit der ersten Datei, die hineingehört.

### Backend mit ASP.NET Core Minimal APIs

Die Pfade beginnen unter [backend/Faschang.Api](../backend/Faschang.Api). Die Beispiele zeigen den Katalog.

| Aufgabe | Ablage | Verantwortung |
| --- | --- | --- |
| Anwendung starten | [Program.cs](../backend/Faschang.Api/Program.cs) | Konfiguration lesen, Abhängigkeiten registrieren, Middleware und Routen einbinden |
| HTTP-Anfrage bearbeiten | `Catalog/Endpoints/` | Routen und OpenAPI beschreiben, Eingabe lesen, Ergebnis auf HTTP-Status und Antwort abbilden |
| Fachlogik ausführen | `Catalog/Services/` | Regeln und wiederverwendbare Verarbeitung unabhängig von HTTP testen und aufrufen |
| Fachliche Daten darstellen | `Catalog/Models/` | Interne Typen und Zustände definieren, sofern noch kein passender Typ existiert |
| Daten übertragen | `Catalog/DTOs/` | Request- und Response-Typen auf die vereinbarten API-Felder begrenzen |
| Daten laden | `Catalog/Data/` | Neue Datenquellen für das Modul implementieren. Bestehende Quellen über ihre Schnittstelle verwenden. |
| Datenbank gemeinsam nutzen | `Data/` | EF-Core-Kontext und Migrationen bei Einführung der Datenbank ablegen |

Die vorhandene [ICatalogSource](../backend/Faschang.Api/Catalog/ICatalogSource.cs) enthält bereits die Katalogtypen. Die [DemoCatalogSource](../backend/Faschang.Api/Catalog/DemoCatalogSource.cs) enthält auch inaktive Einträge für die serverseitige Prüfung. Verwende dieselbe Quelle für den öffentlichen Katalog und die Prüfung. Filtere für die öffentliche Antwort, ohne den internen Bestand zu verändern.

### Frontend mit Angular

Die Pfade beginnen unter [frontend/src/app](../frontend/src/app). Ordne Code dem jeweiligen Feature zu.

| Ablage | Verantwortung |
| --- | --- |
| `features/configurator/pages/` | Seiten zusammensetzen, Laden anstoßen und Eingaben der Komponenten verbinden |
| `features/configurator/components/` | Daten über Inputs anzeigen und Benutzeraktionen über Outputs melden |
| `features/configurator/services/` | HTTP-Aufrufe und Fehlerbehandlung bündeln. Den gemeinsamen Auswahlstand zentral über Signals verwalten. |
| `features/configurator/models/` | Typen für API-Daten und Zustand definieren, etwa `CatalogCategory` |
| `shared/` | Komponenten oder Hilfsfunktionen ablegen, die mehrere Features tatsächlich verwenden |
| `core/` | Anwendungsweite Infrastruktur wie HTTP-Interceptors oder Route Guards ablegen |

Komponenten beziehen Fachdaten über Services. Verbindliche Regeln zu Berechtigungen, Preisen und Kompatibilität wertet das Backend aus. Verwende für einen gemeinsamen Datenstand genau eine Quelle.

## Namen und Formatierung

Schreibe Code und Dateinamen auf Englisch, Oberfläche, Dokumentation und erklärende Kommentare auf Deutsch. Kommentiere an komplexen Stellen den Grund für die Entscheidung. Verwende kurze Funktionen mit einer klaren Aufgabe.

- **Bezeichner** sollen kurz und sprechend sein. Verzichte auf lange Erklärungen und Bedingungen im Namen, wenn sie sich aus dem Code oder dem Testfall ergeben.
- **Methoden** können mit einem Verb in der Grundform beginnen, wenn es den Zweck verständlich macht, etwa `LoadRules` oder `ValidateSelection`. Methoden mit einem booleschen Ergebnis können eine Frage ausdrücken, etwa `IsOptionActive`.
- **Variablen** benennen den Wert und seine fachliche Rolle. Verwende etwa `selectedOptionIds` für die gewählten IDs und `rules` für eine Sammlung von Regeln. Boolesche Werte lesen sich als Aussage, etwa `hasConflicts`. Gib die Einheit an, wenn sie für die Interpretation wichtig ist, etwa `timeoutSeconds`.
- **Testmethoden** benennen den geprüften Fall knapp, etwa `LoadDemoRules` oder `RejectInvalidReferences`. Die konkreten Eingaben, Bedingungen und Erwartungen stehen im Testcode.

| Bereich | Konvention | Beispiele |
| --- | --- | --- |
| C# | PascalCase für Typen, Methoden und Eigenschaften. Interfaces mit `I`, asynchrone Methoden mit `Async`. Lokale Variablen und Parameter in camelCase. | `ICatalogSource`, `GetCatalogAsync`, `selectedIds` |
| C#-Dateien | Name des Haupttyps, Namespace passend zum Projekt und Modulpfad | `CatalogEndpoints.cs`, `Faschang.Api.Catalog.Endpoints` |
| TypeScript | PascalCase für Klassen und Typen, camelCase für Funktionen und Variablen. Typisiere API-Antworten und vermeide `any`. | `CatalogService`, `loadCatalog()` |
| Angular-Dateien | kebab-case, zusammengehörige Dateien mit demselben Stamm | `catalog-service.ts`, `catalog-service.spec.ts`, `option-list.html` |
| HTTP und JSON | Routen unter `/api` in Kleinbuchstaben, mehrteilige Segmente in kebab-case. Felder in camelCase. IDs exakt übernehmen. | `GET /api/catalog`, `optionIds`, `B1` |
| Neue PostgreSQL-Objekte | snake_case, Tabellen im Plural, Fremdschlüssel mit `_id`. Namen beim EF-Core-Mapping explizit festlegen. | `catalog_options`, `category_id`, `ix_catalog_options_category_id` |

- [Backend-EditorConfig](../backend/.editorconfig) – vier Leerzeichen in C#, zwei in Projekt- und JSON-Dateien. Prüfe bei Bedarf vom Repository-Stamm aus mit `dotnet format whitespace backend/Faschang.sln --verify-no-changes --no-restore` nach dem Restore.
- [Frontend-EditorConfig](../frontend/.editorconfig) und [Prettier](../frontend/.prettierrc) – zwei Leerzeichen, einfache Anführungszeichen in TypeScript, Zielbreite 100 Zeichen und Angular-Parser für HTML.

## Vom Auftrag zum Test

Leite Tests aus den Akzeptanzkriterien ab. Prüfe Erfolg, Grenzfälle und Fehler. Neue xUnit-Tests spiegeln das fachliche Modul unter `backend/Faschang.Tests/` und heißen `<Typ>Tests.cs`. Angular-Tests liegen als `.spec.ts` neben der geprüften Datei. Bei Fehlerkorrekturen muss ein Test den ursprünglichen Fehler zeigen.

### Beispiel #56 – Katalog abrufen

Für [S2-02](Sprint-2.md#s2-02) registriert `Program.cs` die Routen über `MapCatalogEndpoints()`. Der Endpunkt nutzt die vorhandene Katalogquelle und liefert die im [API-Vertrag](Solution-Design.md#sprint-2-api) vereinbarte Antwort.

- **Route** – `backend/Faschang.Api/Catalog/Endpoints/CatalogEndpoints.cs`
- **Antwort** – `backend/Faschang.Api/Catalog/DTOs/CatalogResponse.cs`
- **Integrationstest** – `backend/Faschang.Tests/Catalog/CatalogEndpointsTests.cs` ruft mit `WebApplicationFactory<Program>` den Endpunkt ohne Anmeldung auf. Prüfe HTTP 200, vier Kategorien in Reihenfolge, nur aktive Optionen und eine leere Dachkategorie. Bei fehlender Quelle muss HTTP 503 zurückkommen.

### Beispiel #43 – Kategorien anzeigen

Für [S2-03](Sprint-2.md#s2-03) lädt die Seite auf `/` den Katalog einmal über den Service. Sie übergibt die Optionen je Kategorie an die Optionsliste aus #45. Die Liste führt keine zweite HTTP-Anfrage aus.

| Datei unter `frontend/src/app/features/configurator/` | Test daneben | Prüffall |
| --- | --- | --- |
| `services/catalog-service.ts` | `services/catalog-service.spec.ts` | Mit `HttpTestingController` die GET-Anfrage, die Antwort und einen API-Fehler prüfen |
| `pages/configurator/configurator.ts` | `pages/configurator/configurator.spec.ts` | Vier Kategorien richtig zuordnen, leere Kategorie sichtbar und gesperrt lassen, nach einem Fehler erneut laden |

Ein Ladefehler erhält eine verständliche Meldung mit Wiederholmöglichkeit. Eine erfolgreich geladene leere Liste bleibt ein gültiges Ergebnis. Ersetze bei #43 auch den bisherigen Hello-World-Test der Startseite. Der Backend-Healthcheck bleibt erhalten.

## Prüfung im Code-Review

1. Stimmen Pfad, Name und Zuständigkeit? Gibt es bereits eine passende Schnittstelle oder einen Service?
2. Entsprechen Datenfluss und Fehlerfälle dem Vertrag? Prüft das Backend Eingaben und Berechtigungen? Bleiben interne Fehlerdetails und Zugangsdaten geschützt?
3. Sind die passenden Tests enthalten und tatsächlich gelaufen? Vergleiche die Ergebnisse mit [Build und Test](../README.md#build-und-test) und der [CI](../.github/workflows/ci.yml). Für die Architekturprüfung gelten [Q-06](Anforderungen/Qualitaetsanforderungen.md#q-06--wartbarkeit) und [TECH-02](Anforderungen/Abnahmetests.md#tech-02--modularität-und-architektur-prüfen).
