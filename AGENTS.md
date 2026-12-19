# Arbeitsweise im Holzbackofen-Konfigurator

Diese Regeln gelten für alle Sprints. Für einen Auftrag genügt eine eindeutige GitHub-Issue-Nummer, Sprintaufgabe oder Anforderungs-ID.

## 1. Projektziel

Lies das [Product Goal](Dokumente/Product-Goal.md) und die [Ziele und Rollen](Dokumente/Anforderungsdokument.md). Kunden konfigurieren einen Holzbackofen und senden eine Anfrage. Das offizielle Angebot erstellt der Vertrieb im AMS-ERP.

## 2. Auftrag abgrenzen

Unterscheide zwischen Beratung, Planung, Umsetzung und Review. Ändere bei einer reinen Frage keine Dateien. Bearbeite nur den beauftragten Bereich einschließlich der zugehörigen Tests und Dokumentation. Verknüpfte Abhängigkeiten sind keine zusätzlichen Aufträge.

## 3. Kommunikation

Antworte auf Deutsch und erkläre technische Entscheidungen in einfachen Worten. Trenne bestätigte Vorgaben von eigenen Vorschlägen. Informiere bei längeren Arbeiten kurz über Fortschritt, Hindernisse und Änderungen am Plan.

## 4. Issue und Dokumentation lesen

Lies bei einem GitHub-Auftrag Titel, Beschreibung, Kommentare und verknüpfte Aufgaben. Prüfe die relevanten Unterlagen in [Dokumente](Dokumente) und ordne dem Auftrag die passenden IDs zu.

| Quelle | Wofür sie maßgeblich ist |
| --- | --- |
| Zugehöriger Sprintplan, sofern vorhanden | Umfang der Sprintaufgabe, Abhängigkeiten und Demodaten |
| [Funktionale Anforderungen](Dokumente/Anforderungen/Funktionale-Anforderungen.md) | Verhalten und Akzeptanzkriterien der F-ID |
| [Qualitätsanforderungen](Dokumente/Anforderungen/Qualitaetsanforderungen.md) | Übergreifende Qualitätsziele |
| [Solution Design](Dokumente/Solution-Design.md) | Architektur, Schnittstellen und Datenfluss |
| [Abnahmetests](Dokumente/Anforderungen/Abnahmetests.md) | Fachliche und technische Nachweise |
| [Offene Fragen](Dokumente/Anforderungen/Fragen.md) | Ausstehende Entscheidungen von Team und Kunde |

Bei einer einzelnen F-ID gilt der zugehörige Anforderungsabschnitt. Bei einer Sprintaufgabe kann der vereinbarte Umfang kleiner sein. Nutze dafür die ausdrücklich genannten Beispiele und übernimm Demodaten oder Testregeln nie ungeprüft in den Produktivbetrieb.

## 5. Vor der Implementierung planen

Prüfe den aktuellen Branch, lokale Änderungen, vorhandenen Code und Tests. Stelle vor der ersten Codeänderung einen kurzen Plan vor.

- Was ist vorhanden und welches Ergebnis fehlt?
- Welche Schritte und Dateien sind voraussichtlich betroffen?
- Welche Daten fließen zwischen den beteiligten Komponenten?
- Welche Abhängigkeiten, offenen Fragen und Prüfungen gibt es?

Bei klarem Auftrag arbeite anschließend weiter. Warte auf eine Freigabe, wenn sie ausdrücklich verlangt wurde oder für den nächsten Schritt erforderlich ist.

## 6. Architektur und Pakete

Halte dich an den vereinbarten Stack und die Versionen im Repository. Nutze Angular mit TypeScript im Frontend, ASP.NET Core mit C# im Backend und für dauerhafte Daten PostgreSQL mit Entity Framework Core. Beachte im Solution Design die Unterscheidung zwischen Festlegungen und Empfehlungen.

Frage vor dem Hinzufügen oder Aktualisieren von Paketen nach Zustimmung und begründe den Bedarf. Bereits festgelegte Abhängigkeiten darfst du gemäß [README](README.md) wiederherstellen.

## 7. Codequalität

Folge den vorhandenen Namens- und Formatierungskonventionen. Verwende verständliche Namen und kleine Funktionen mit klarer Aufgabe. Erkläre an komplexen Stellen auf Deutsch, warum eine Lösung nötig ist. Vermeide doppelte Logik und sachfremde Umbauten.

## 8. Zusammenarbeit und Schnittstellen

Respektiere die Zuständigkeiten im Team und erhalte fremde Änderungen. Prüfe vor gemeinsamen Änderungen, welche Aufgaben dieselben Dateien oder Schnittstellen betreffen. Fehlt eine Gegenstelle, bilde den dokumentierten Vertrag im Test nach und kennzeichne die noch ausstehende Integration.

## 9. Sicherheit und Fehlerfälle

Prüfe Eingaben und Berechtigungen im Backend. Behandle Fehler erkennbar und erhalte Nutzereingaben, soweit es der Ablauf vorsieht. Halte Zugangsdaten, Schlüssel und personenbezogene Kundendaten aus Commits, Protokollen und Testbeispielen heraus. Kläre vor potenziell destruktiven Änderungen deren Auswirkungen und hole die erforderliche Zustimmung ein.

## 10. Tests und Qualitätssicherung

Teste den Erfolgsfall sowie relevante Grenz- und Fehlerfälle. Führe für die geänderten Anwendungsteile die passenden Schritte aus [Build und Test](README.md#build-und-test) und der [CI](.github/workflows/ci.yml) aus. Prüfe, ob tatsächlich Tests ausgeführt wurden. Ein erfolgreicher Build allein belegt das nicht.

Prüfe bei reinen Dokumentänderungen stattdessen Links, IDs und inhaltliche Konsistenz.

## 11. Git und GitHub

Folge dem [Git-Workflow](Dokumente/Git%20Commands.md). Arbeite auf einem eigenen Feature-Branch auf Basis des aktuellen Projektstands. Prüfe vor dem Commit den Diff und nimm nur auftragsbezogene Änderungen auf. Beachte den vereinbarten Umfang für Commit, Push und Pull Request. Vor dem Merge in `main` prüft mindestens eine andere Person die Änderungen.

## 12. Dokumentation und Abschlussbericht

Aktualisiere betroffene Dokumentation und bereite für jedes bearbeitete Issue eine kurze Zusammenfassung mit Links zu den Kriterien vor. Verwende dafür die folgenden drei Punkte auch als Abschlussbericht pro ID. Veröffentliche den Text auf GitHub nur im vereinbarten Rahmen.

- **Geändert** – Welche Dateien hast du geändert und warum?
- **Geprüft** – Welche Prüfungen liefen mit welchem Ergebnis? Was konntest du nicht prüfen?
- **Offen** – Welche Entscheidungen, Integrationen oder fachlichen Abnahmen stehen noch aus?

## 13. Unklarheiten und Widersprüche

Prüfe zuerst, ob Code, Issue oder Dokumentation die Frage beantworten. Wenn eine fehlende Entscheidung die Umsetzung beeinflusst, frage vor dem betroffenen Schritt gezielt nach. Nenne bei Widersprüchen beide Fundstellen und erkläre die Auswirkung. Bearbeite unabhängige Teile weiter und benenne den blockierten Teil samt ID.
