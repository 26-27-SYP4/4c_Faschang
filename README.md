# 4c_Faschang

## Holzbackofen-Konfigurator lokal starten

Die Startseite lädt die Kategorien über die ASP.NET-Core-API. Für den Demokatalog wird keine Datenbank benötigt.

### Voraussetzungen

- Git
- .NET 10 SDK (die passende SDK-Version steht in `global.json`)
- Node.js 26 und npm (die Node-Hauptversion steht in `.nvmrc`; unter Windows kann `nvm install 26` und `nvm use 26` verwendet werden)

### Starten

Das Repository klonen und im Projektverzeichnis zwei Terminals öffnen:

**Terminal 1 – Backend:**

```powershell
dotnet run --project backend/Faschang.Api --environment Development --urls http://localhost:5000 --DemoCatalog:Enabled=true
```

**Terminal 2 – Frontend:**

```powershell
cd frontend
npm ci
npm start
```

Anschließend `http://localhost:4200` im Browser öffnen. Grundkorpus, Seitenwände, Dach und Zubehör erscheinen in dieser Reihenfolge. Das Angular-Frontend leitet Anfragen unter `/api` während der lokalen Entwicklung an `http://localhost:5000` weiter.

Die Backend-Solution liegt unter `backend/Faschang.sln`. Unter `http://localhost:5000/swagger` könnt ihr die API ausprobieren. Die maschinenlesbare OpenAPI-Beschreibung liegt unter `http://localhost:5000/openapi/v1.json`. Beide Seiten sind nur in der lokalen Entwicklungsumgebung aktiviert.

Bei „Der Katalog konnte nicht geladen werden“ prüfen, ob das Backend mit aktivierter Demo auf Port 5000 läuft. Dann „Erneut versuchen“ wählen. Zum Beenden in beiden Terminals `Strg+C` drücken.

### Demokatalog für Sprint 2

Für [S2-01](Dokumente/Sprint-2.md#s2-01) aktiviert der Startbefehl oben die Demo mit `--DemoCatalog:Enabled=true`. Alternativ lässt sich vor dem Backendstart lokal oder in der Railway-Testumgebung die Umgebungsvariable `DemoCatalog__Enabled=true` setzen. Zum Abschalten den Startparameter und die Variable entfernen und das Backend neu starten. Bei fehlendem oder ungültigem Wert bleibt die Demo aus.

Die [Katalogquelle](backend/Faschang.Api/Catalog/ICatalogSource.cs) liefert den [Testbestand](Dokumente/Sprint-2.md#gemeinsame-testdaten) im Speicher. `CatalogCategory.Required` ist der boolesche Pflichtwert für F-01.3 (TECH-02, Schritt 4). Die Quelle enthält auch inaktive Optionen für die Auswahlprüfung. Die [Katalogtests](backend/Faschang.Tests/DemoCatalogTests.cs) aktivieren die Demo selbst.

### Katalog abrufen

Für [S2-02](Dokumente/Sprint-2.md#s2-02) bei laufendem Backend [GET /api/catalog](http://localhost:5000/api/catalog) ohne Anmeldung öffnen. Mit aktivierter Demo liefert HTTP 200 alle vier Kategorien in Sprintreihenfolge und sieben aktive Optionen. B3 und S3 bleiben intern. Eine Kategorie ohne aktive Optionen behält ihre Position und enthält `"options":[]`.

Ohne registrierte Quelle liefert die API HTTP 503 mit einer Fehlerbeschreibung. Die [Integrationstests](backend/Faschang.Tests/Catalog/CatalogEndpointsTests.cs) prüfen beide Antworten, die leere Dachkategorie und die OpenAPI-Beschreibung gemäß [API-Vertrag](Dokumente/Solution-Design.md#sprint-2-api).

### Kategorien anzeigen

Die Aufteilung orientiert sich am [visuellen Entwurf](Dokumente/Visueller%20Entwurf.md). Das KI-generierte Ofenbild ist eine statische Beispielabbildung. Die Schrittanzeige zeigt den geplanten Ablauf. Pflichtstatus und Anzahl der Optionen stammen aus dem geladenen Katalog.

Für [S2-03](Dokumente/Sprint-2.md#s2-03) ruft die Startseite über den [CatalogService](frontend/src/app/features/configurator/services/catalog-service.ts) einmal `GET /api/catalog` auf. Ein erneuter Versuch nach einem Fehler löst genau einen weiteren Abruf aus. Leere Kategorien bleiben mit dem Hinweis „Keine Optionen verfügbar“ sichtbar.

Bis zur Einbindung von [#45](https://github.com/26-27-SYP4/4c_Faschang/issues/45) zeigt eine Übergangskomponente die Optionsnamen an. Die [Konfiguratorseite](frontend/src/app/features/configurator/pages/configurator.html) übergibt je Kategorie `category.options` als Input `options` an `app-option-list`. Die Liste braucht keinen eigenen HTTP-Aufruf. Die Auswahl folgt in S2-04.

### Build und Test

```powershell
dotnet restore backend/Faschang.sln
dotnet build backend/Faschang.sln --configuration Release --no-restore
dotnet test backend/Faschang.sln --configuration Release --no-build
cd frontend
npm ci
npm run build
npm test -- --watch=false
```

### Automatische Prüfung auf GitHub

Bei jedem Pull Request gegen `main` und nach jedem Push auf `main` startet GitHub Actions den Workflow `Build and test`. Er baut Backend und Frontend auf frischen GitHub-Rechnern und führt die vorhandenen Tests aus. Der Workflow ist in `.github/workflows/ci.yml` beschrieben.

Das Ergebnis steht im Pull Request unter **Checks** und im Repository unter **Actions**. Ein grüner Haken bedeutet, dass alle Schritte erfolgreich waren. Bei einem roten Kreuz den fehlgeschlagenen Job (**Backend** oder **Frontend**) öffnen und den ersten roten Schritt aufklappen. Dort steht die Fehlermeldung. Nach einer Korrektur und einem neuen Push läuft der Workflow erneut.

Das [Backend-Testprojekt](backend/Faschang.Tests/) startet die API im Testprozess. Dafür muss kein separater Server laufen. Der [Healthcheck-Test](backend/Faschang.Tests/HelloTests.cs) prüft bei `GET /api/hello` den Status 200, den JSON-Inhaltstyp und die Nachricht `Hello World 1`. Der Angular-Test prüft die Anzeige auf der Startseite.

Im Job **Backend** zeigt `dotnet test` die Testergebnisse an. Ein fehlgeschlagener Test stoppt den Job. Zusätzlich wertet GitHub Actions die TRX-Ergebnisdateien aus und verlangt mindestens einen bestandenen Test. Fehlende Berichte, null gefundene oder ausschließlich übersprungene Tests lassen den Job ebenfalls fehlschlagen.

### Gemeinsame Testversion auf Railway

Der `Dockerfile` im Repository-Hauptordner baut Angular und ASP.NET Core zu einem Webdienst. Die fertige App liefert die Oberfläche unter `/` und die API unter `/api` aus. Der Container hört auf dem von Railway vorgegebenen `PORT`. Für die Sprint-Demo die Variable `DemoCatalog__Enabled=true` explizit setzen.

Für die Einrichtung ein Railway-Projekt im vereinbarten Testkonto erstellen und das Repository `26-27-SYP4/4c_Faschang` als GitHub-Quelle verbinden. Den Webdienst mit Branch `main` und dem Dockerfile im Repository-Hauptordner betreiben. In den Service-Einstellungen **Wait for CI** einschalten, damit ein neuer Stand erst nach erfolgreichen GitHub-Actions-Prüfungen bereitgestellt wird. Als Healthcheck-Pfad `/api/hello` verwenden und eine Railway-Domain erzeugen.

Nach dem ersten Deployment die Test-URL hier eintragen. An der URL `/`, `/api/hello` und das Neuladen einer Frontend-Route prüfen. Das Railway-Projekt bleibt eine Testumgebung ohne echte Kundendaten; eine spätere Produktionsumgebung erhält getrennte Daten und Einstellungen. Zugangsdaten gehören nur in Railway-Variablen, nie in Git. Die lokale PostgreSQL-Datenbank wird erst ergänzt, wenn die Anwendung Daten speichert.

- **Test-URL:** https://4cfaschang-test.up.railway.app/
- **Verantwortlich:** FaschangJ23014 (Railway-Testkonto; nur kostenloser Plan).

### Geplanter E-Mail-Versand mit Brevo

Die Einrichtung gehört zu F-06.6 und ist noch nicht umgesetzt. Nach erfolgreicher Anfrage wird gemäß F-06.5 über die Brevo-HTTP-API von faschang@backöfen.at eine Eingangsbestätigung versendet. Derselbe Dienst und Absender benachrichtigen gemäß F-06.7 alle Admins über jedes neu gespeicherte PDF.

Für die Implementierung gelten folgende Konfigurationsnamen im Backend.

| Konfiguration | Verwendung |
|---|---|
| Email:BrevoApiKey | API-Schlüssel, lokal in .NET User Secrets, auf Railway als Email__BrevoApiKey |
| Email:SenderAddress | faschang@backöfen.at, auf Railway als Email__SenderAddress |
| Email:SenderName | Noch abzustimmender Anzeigename, auf Railway als Email__SenderName |
| App:PublicBaseUrl | Basisadresse der Webapp für geschützte Adminlinks, auf Railway als App__PublicBaseUrl |

Das Backend darf den Schlüssel weder an Angular übertragen noch protokollieren. Konto, freigegebener Absender und verifizierte Domain werden im Rahmen von F-06.6 eingerichtet. Die Übergabedokumentation nennt den Kontoinhaber und das Verfahren zum Setzen oder Erneuern des Schlüssels, ohne Secrets zu enthalten. Automatisierte Tests verwenden eine nachgebildete Versandschnittstelle. Echte Versandtests erfolgen ausschließlich an ein kontrolliertes Testpostfach gemäß TECH-06. Eine fehlende Konfiguration darf keine fremde Absenderadresse oder einen ungeplanten Versand auslösen.

Die PDF-Dateien werden gemäß F-07.4 zusammen mit ihren Versionen in PostgreSQL gespeichert. Für gehostete Daten ist ein persistenter Datenbankdienst erforderlich. Backups müssen die PDF-Datensätze einschließen. Die Adminansicht bietet den berechtigungsgeprüften Abruf. Diese Funktionen sind dokumentierte Anforderungen und noch nicht implementiert.

### Einrichtung und spätere Übergabe des Mailversands

1. Das Team richtet das Brevo-Konto für das Projekt ein und dokumentiert, wer den Zugang für Faschang übernimmt. Kontokennwort und Wiederherstellungscodes werden außerhalb des Repositorys übergeben.
2. Der Domainverantwortliche bestätigt den Absender faschang@backöfen.at und richtet die von Brevo angezeigten DNS-Einträge ein. Das Team prüft anschließend den Verifizierungsstatus. Der Umlaut in der Domain muss in den eingesetzten Diensten korrekt verarbeitet werden.
3. Ein Brevo-API-Schlüssel wird angelegt. Lokal wird Email:BrevoApiKey im User-Secrets-Speicher des Backendprojekts gesetzt. Auf Railway kommt der Schlüssel ausschließlich in Email__BrevoApiKey. Schlüssel niemals in appsettings.json, Angular-Konfiguration, Testdaten oder GitHub-Issue-Beschreibungen eintragen.
4. Senderadresse, freigegebenen Anzeigenamen und App:PublicBaseUrl konfigurieren. Die Basisadresse muss auf die passende Umgebung zeigen. Die Railway-Testadresse darf nicht als Produktivadresse übernommen werden.
5. Für einen echten Versandtest kontrollierte Postfächer für Kunde und mindestens zwei Admin-Konten verwenden. Automatisierte Tests verwenden eine nachgebildete Brevo-Schnittstelle. Keine Testläufe an alle echten Admins auslösen.
6. TECH-06 für die Einrichtung sowie UAT-15 und UAT-16 für den tatsächlichen Empfang protokollieren. Die Annahme durch Brevo und der Eingang im Postfach sind getrennte Nachweise.
7. Für die Übergabe Kontoinhaber, Stelle zum Erneuern des API-Schlüssels, betroffene Konfigurationsnamen und die Prüfung fehlgeschlagener Versandaufträge beschreiben. Einen Schlüsselwechsel mit einem kontrollierten Test prüfen. Dokumentierte Nachweise enthalten keine Secrets.

### Betrieb von Dokumenten und Versandaufträgen

Das geplante Backend speichert Anfrage, PDF und ausstehende Mailaufträge in einer gemeinsamen PostgreSQL-Transaktion. Ein BackgroundService verarbeitet die Mailaufträge. Dafür wird kein zusätzlicher Queue-Dienst benötigt. Die Umsetzung und die Zustände sind in Solution Design, Abschnitt 4.6 beschrieben.

Bei einer Störung zuerst die gespeicherte Anfrage und das PDF prüfen. Ein Mailfehler ist kein Anlass, eine neue Anfrage anzulegen. Eindeutig fehlgeschlagene Aufträge können nach Behebung kontrolliert freigegeben werden. Bei Timeout oder Neustart während einer Übergabe zuerst die Brevo-Nachweise vergleichen. Bereits angenommene Aufträge werden nicht erneut versendet.

Backups enthalten neben den Anfragen die tatsächlichen PDF-Binärdaten und Versandaufträge. Nach einer Wiederherstellung ist der Versand zunächst zu pausieren, bis bereits vor dem Backup oder danach erfolgte Versandübergaben abgeglichen sind. Sonst könnten alte Aufträge erneut verarbeitet werden. TECH-04 prüft die gespeicherten Dateien, ihre Zuordnungen und Versionen. Das konkrete Backupintervall und die Aufbewahrung bleiben gemäß Q-07 und Q-08 abzustimmen.
