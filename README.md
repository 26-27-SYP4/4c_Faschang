# 4c_Faschang

## Hello World 1 lokal starten

Diese erste Version prüft die Verbindung zwischen Angular und ASP.NET Core. Die Datenbank wird dafür noch nicht benötigt.

### Voraussetzungen

- Git
- .NET 10 SDK (die passende SDK-Version steht in `global.json`)
- Node.js 26 und npm (die Node-Hauptversion steht in `.nvmrc`; unter Windows kann `nvm install 26` und `nvm use 26` verwendet werden)

### Starten

Das Repository klonen und im Projektverzeichnis zwei Terminals öffnen:

**Terminal 1 – Backend:**

```powershell
dotnet run --project backend/Faschang.Api --environment Development --urls http://localhost:5000
```

**Terminal 2 – Frontend:**

```powershell
cd frontend
npm ci
npm start
```

Anschließend `http://localhost:4200` im Browser öffnen. Die Seite soll unter „Antwort vom Backend“ **Hello World 1** anzeigen. Das Angular-Frontend leitet Anfragen unter `/api` während der lokalen Entwicklung an `http://localhost:5000` weiter.

Die Backend-Solution liegt unter `backend/Faschang.sln`. Unter `http://localhost:5000/swagger` könnt ihr den API-Endpunkt im Browser ausprobieren. Die maschinenlesbare OpenAPI-Beschreibung liegt unter `http://localhost:5000/openapi/v1.json`. Beide Seiten sind nur in der lokalen Entwicklungsumgebung aktiviert. Der Angular-Aufruf ist momentan noch direkt eingebaut; ein daraus generierter Angular-Client ist der nächste Schritt.

Wenn „Die API ist nicht erreichbar“ erscheint, prüfen, ob Terminal 1 noch läuft und Port 5000 verwendet. Zum Beenden in beiden Terminals `Strg+C` drücken.

### Build und Test

```powershell
dotnet build backend/Faschang.sln
cd frontend
npm ci
npm run build
npm test -- --watch=false
```

### Automatische Prüfung auf GitHub

Bei jedem Pull Request gegen `main` und nach jedem Push auf `main` startet GitHub Actions den Workflow `Build and test`. Er baut Backend und Frontend auf frischen GitHub-Rechnern und führt die vorhandenen Tests aus. Der Workflow ist in `.github/workflows/ci.yml` beschrieben.

Das Ergebnis steht im Pull Request unter **Checks** und im Repository unter **Actions**. Ein grüner Haken bedeutet, dass alle Schritte erfolgreich waren. Bei einem roten Kreuz den fehlgeschlagenen Job (**Backend** oder **Frontend**) öffnen und den ersten roten Schritt aufklappen. Dort steht die Fehlermeldung. Nach einer Korrektur und einem neuen Push läuft der Workflow erneut.

Für das Backend gibt es noch kein Testprojekt; der Backend-Testschritt wird relevant, sobald eines zur Solution hinzugefügt wird. Der vorhandene Angular-Test prüft, ob die Antwort der API auf der Startseite angezeigt wird.

### Gemeinsame Testversion auf Railway

Der `Dockerfile` im Repository-Hauptordner baut Angular und ASP.NET Core zu einem Webdienst. Die fertige App liefert die Oberfläche unter `/` und die API unter `/api` aus. Der Container hört auf dem von Railway vorgegebenen `PORT`. Eine Datenbank wird für Hello World noch nicht benötigt.

Für die Einrichtung ein Railway-Projekt im vereinbarten Testkonto erstellen und das Repository `26-27-SYP4/4c_Faschang` als GitHub-Quelle verbinden. Den Webdienst mit Branch `main` und dem Dockerfile im Repository-Hauptordner betreiben. In den Service-Einstellungen **Wait for CI** einschalten, damit ein neuer Stand erst nach erfolgreichen GitHub-Actions-Prüfungen bereitgestellt wird. Als Healthcheck-Pfad `/api/hello` verwenden und eine Railway-Domain erzeugen.

Nach dem ersten Deployment die Test-URL hier eintragen. An der URL `/`, `/api/hello` und das Neuladen einer Frontend-Route prüfen. Das Railway-Projekt bleibt eine Testumgebung ohne echte Kundendaten; eine spätere Produktionsumgebung erhält getrennte Daten und Einstellungen. Zugangsdaten gehören nur in Railway-Variablen, nie in Git. Die lokale PostgreSQL-Datenbank wird erst ergänzt, wenn die Anwendung Daten speichert.

- **Test-URL:** https://4cfaschang-test.up.railway.app/
- **Verantwortlich:** FaschangJ23014 (Railway-Testkonto; nur kostenloser Plan).
