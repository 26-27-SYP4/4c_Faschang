# Sprint 2 – Auswahl und Kompatibilität

Besucher können ohne Anmeldung einen Beispielofen zusammenstellen, einen Konflikt erkennen und ihn korrigieren. Für den Review genügt dieser Ablauf auf der [Railway-Testversion](../README.md#gemeinsame-testversion-auf-railway). Die Erreichbarkeit separat prüfen. Die acht Aufgaben umfassen weder Hostingänderungen noch Vorschau, Preise, Speicherung, Adminpflege oder Anfrageversand.

## Arbeitsaufträge

Ein Issue braucht nur ID, Titel und einen Link auf diesen Abschnitt. Beispiel: „Setze [S2-04](#s2-04) um.“ Die [F-IDs](Anforderungen/Funktionale-Anforderungen.md) beschreiben das Produktziel. Die folgenden Aufgaben begrenzen die Umsetzung für diesen Sprint. Für alle gelten die [Arbeitsweise](../AGENTS.md) und der [API-Vertrag](Solution-Design.md#sprint-2-api). Die Beispieldaten weiter unten sind ausschließlich Testvorgaben.

### [#37 – Auswahlmöglichkeiten konfigurieren](https://github.com/26-27-SYP4/4c_Faschang/issues/37)

#### S2-01

**Beispielkatalog bereitstellen · F-01.1–3 · Backend**

Lege im Katalogmodul unter `backend/Faschang.Api` eine austauschbare Datenquelle mit dem unten definierten Bestand an. Jede Options-ID ist global eindeutig und gehört zu genau einer Kategorie. Prüfe per Test die Zuordnung, Statuswerte und booleschen Pflichtwerte. Das Modul stellt auch inaktive Einträge für die serverseitige Prüfung bereit. Keine HTTP-Route in dieser Aufgabe.

#### S2-02

**Katalog abrufen · F-01.1–2 · Backend · nutzt S2-01**

Implementiere den GET-Endpunkt mit OpenAPI-Beschreibung. Ein Aufruf ohne Login liefert alle vier Kategorien in Tabellenreihenfolge und nur aktive Optionen. Teste auch einen Bestand ohne aktive Dachoptionen. Die Kategorie bleibt mit leerer Liste erhalten. Keine zweite Kopie des Katalogs anlegen.

#### S2-03

**Kategorien und Optionen anzeigen · F-01.1–2 · Angular · nutzt S2-02**

Lade auf `/` über einen Angular-Service den Katalog. Ersetze die Hello-World-Ansicht und ihren bisherigen Komponententest, erhalte den Healthcheck `/api/hello`. Zeige jede Kategorie mit ihren Optionsnamen. Teste die Zuordnung, eine sichtbare, nicht bedienbare leere Kategorie und einen Ladefehler mit erneutem Ladeversuch. Der Fehler darf nicht wie ein leerer Katalog wirken.

#### S2-04

**Auswahl ändern · F-01.3 · Angular · nutzt S2-03**

Halte die ausgewählten IDs zentral in einem Angular-Service. Beginne leer. Ein Wechsel ersetzt nur die bisherige Option derselben Kategorie. Zeige Pflichtstatus und Auswahl auch ohne Farberkennung. Teste Wechsel, zulässige Abwahl und den Versuch, eine Pflichtauswahl ersatzlos zu entfernen. Stelle den aktuellen Stand für S2-07 bereit. Kein eigener Regelauswerter im Frontend.

### [#38 – Zulässige Kombinationen prüfen](https://github.com/26-27-SYP4/4c_Faschang/issues/38)

#### S2-05

**Testregeln abbilden · F-02.1 · Backend · nutzt die IDs aus S2-01**

Hinterlege die beiden Ausschlusspaare als austauschbare Testdaten mit eindeutiger Regel-ID. Prüfe im Test, dass jede Regel zwei verschiedene aktive Optionen aus unterschiedlichen Kategorien referenziert. Decke auch eine fehlerhafte Referenz ab. Keine produktiven Einschränkungen oder Regelverwaltung anlegen.

#### S2-06

**Kombination auswerten · F-02.1 · Backend · nutzt S2-01 und S2-05**

Implementiere eine vom HTTP-Aufruf unabhängige Prüfung. Prüfe zuerst die Eingabe gegen den Katalog, dann alle Testregeln. Liefere pro verletzter Regel genau einen Konflikt. Teste die Fälle der Tabelle einschließlich umgekehrter ID-Reihenfolge, leerer Auswahl und leerer Regelliste. Keine UI-Texte in der Prüflogik.

#### S2-07

**Auswahlprüfung anbinden · F-02.1, Vorbereitung F-02.3 · API und Angular · nutzt S2-04 und S2-06**

Verbinde den POST-Endpunkt mit der vorhandenen Prüfung und beschreibe ihn in OpenAPI. Rufe ihn bei jeder Auswahländerung auf. Nur die Antwort zur jüngsten Auswahl darf den Prüfstatus verändern. Teste einen direkten ungültigen API-Aufruf, verspätete Antworten und einen Verbindungsfehler. Stelle Prüfstatus, Konflikte und erneuten Prüfaufruf für S2-08 bereit. Keine Anfrage absenden.

#### S2-08

**Konflikte erklären · F-02.2 · Angular · nutzt S2-07**

Setze die Meldung und Markierung gemäß F-02.2 um. Verknüpfe den Hinweis lesbar mit allen betroffenen Optionen. Entferne beim Wechsel veraltete Hinweise. Zeige während der Prüfung einen ausstehenden Status und bei technischem Fehler „Prüfung nicht möglich“ mit Wiederholen an. Teste insbesondere zwei gleichzeitige Konflikte und deren schrittweise Korrektur ohne Verlust anderer Auswahlen.

## Gemeinsame Testdaten

Für lokale Entwicklung und Railway eine ausdrücklich aktivierte Demo-Datenquelle verwenden. Keine automatische Übernahme in den Produktivkatalog. Der Testbestand benötigt keine Datenbankmigration. Für die Demo gilt höchstens eine Option pro Kategorie. Pflicht bedeutet hier, dass eine getroffene Auswahl nur ersetzt werden darf. Die Kompatibilitätsprüfung erlaubt unvollständige Zwischenstände.

| Kategorie-ID | Name | required | Aktive Optionen mit Anzeigenamen | Weitere Testeinträge |
| --- | --- | --- | --- | --- |
| body | Grundkorpus | true | B1 „Korpus A“, B2 „Korpus B“ | B3 deaktiviert |
| sides | Seitenwände | false | S1 „Wand A“, S2 „Wand B“ | S3 archiviert |
| roof | Dach | true | D1 „Dach A“, D2 „Dach B“ | – |
| extras | Zubehör | false | Z1 „Zubehör A“ | – |

Für den Leerfall nur im jeweiligen Test D1 und D2 deaktivieren. R1 schließt B1 mit D2 aus, R2 schließt S1 mit D2 aus. Beide Regeln gelten unabhängig von der Reihenfolge. Das sind frei erfundene Beispiele, keine Aussagen über Faschang-Produkte.

## Reviewablauf

Öffne den Konfigurator ohne Anmeldung und führe die Schritte nacheinander aus. Vergleiche nach jeder Antwort die sichtbare Auswahl und die Markierungen mit der Tabelle.

| Aktion | Auswahl danach | Konflikte | Markierte IDs |
| --- | --- | --- | --- |
| B1, S1, D1 und Z1 wählen | B1 S1 D1 Z1 | keine | keine |
| Auf D2 wechseln | B1 S1 D2 Z1 | R1 und R2 | B1 S1 D2 |
| Auf B2 wechseln | B2 S1 D2 Z1 | R2 | S1 D2 |
| S1 abwählen | B2 D2 Z1 | keine | keine |
| D2 ersatzlos entfernen versuchen | B2 D2 Z1 | keine | keine |
| Z1 abwählen | B2 D2 | keine | keine |

Für beide Regeln muss „Komponente inkompatibel“ erscheinen, sobald mindestens ein Konflikt besteht. Bei keinem Konflikt verschwindet die Meldung. Protokolliere den Durchlauf als Teilprüfung von [UAT-01](Anforderungen/Abnahmetests.md#uat-01--konfiguration-auswählen-und-vorschau-abgleichen). Die fachliche Freigabe mit echten Optionen und Regeln sowie die Ablehnung beim Absenden (F-02.3 mit F-06) bleiben separat nachzuweisen.
