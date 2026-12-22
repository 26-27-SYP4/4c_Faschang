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

Lies vor jeder Implementierung und jedem Code-Review die [Coding Standards](Dokumente/Coding-Standards.md). Wende sie auf neue und geänderte Dateien an und prüfe im Review auch die Zuordnung der Tests.

Folge den vorhandenen Namens- und Formatierungskonventionen. Verwende verständliche Namen und kleine Funktionen mit klarer Aufgabe. Erkläre an komplexen Stellen auf Deutsch, warum eine Lösung nötig ist. Vermeide doppelte Logik und sachfremde Umbauten.

## 8. Zusammenarbeit und Schnittstellen

Respektiere die Zuständigkeiten im Team und erhalte fremde Änderungen. Prüfe vor gemeinsamen Änderungen, welche Aufgaben dieselben Dateien oder Schnittstellen betreffen. Fehlt eine Gegenstelle, bilde den dokumentierten Vertrag im Test nach und kennzeichne die noch ausstehende Integration.

## 9. Sicherheit und Fehlerfälle

Prüfe Eingaben und Berechtigungen im Backend. Behandle Fehler erkennbar und erhalte Nutzereingaben, soweit es der Ablauf vorsieht. Halte Zugangsdaten, Schlüssel und personenbezogene Kundendaten aus Commits, Protokollen und Testbeispielen heraus. Kläre vor potenziell destruktiven Änderungen deren Auswirkungen und hole die erforderliche Zustimmung ein.

## 10. Tests und Qualitätssicherung

Schreibe oder erweitere für jede neue oder geänderte Funktion im selben Pull Request automatisierte Tests. Leite Erfolgs-, Grenz- und Fehlerfälle aus den Akzeptanzkriterien und den vereinbarten Beispielen ab. Ergänze bei Fehlerbehebungen einen Regressionstest, der den Fehler vor der Korrektur reproduziert.

Führe für die betroffenen Anwendungsteile die Schritte aus [Build und Test](README.md#build-und-test) und der [CI](.github/workflows/ci.yml) lokal aus. Prüfe in der Testausgabe, ob die neuen Tests tatsächlich mitlaufen. Stelle sicher, dass GitHub Actions sie beim Pull Request ebenfalls ausführt. Melde fehlende Testprojekte, übersprungene Tests oder fehlende CI-Nachweise ausdrücklich. Ein grüner Build allein belegt keine Testausführung.

Untersuche fehlgeschlagene Prüfungen, behebe die Ursache im beauftragten Bereich und teste erneut. Deaktiviere oder entschärfe keine Tests, um einen grünen Status zu erzielen.

Prüfe bei reinen Dokumentänderungen stattdessen Links, IDs und inhaltliche Konsistenz.

## 11. Git und GitHub

Folge dem [Git-Workflow](Dokumente/Git%20Commands.md). Arbeite auf einem eigenen Feature-Branch auf Basis des aktuellen Projektstands. Prüfe vor dem Commit den Diff und nimm nur auftragsbezogene Änderungen auf. Beachte den vereinbarten Umfang für Commit, Push und Pull Request.

Prüfe nach jedem Push zu einem offenen Pull Request die GitHub Actions für den neuesten Commit. Ein Merge in `main` setzt voraus, dass alle erforderlichen Checks grün sind und mindestens ein anderes Teammitglied die Änderungen geprüft und freigegeben hat. Weise auf fehlende oder laufende Prüfungen hin.

## 12. Dokumentation und Abschlussbericht

Aktualisiere die betroffene Dokumentation. Bereite für jedes bearbeitete Issue automatisch eine kurze Beschreibung nach der [PR-Vorlage](.github/pull_request_template.md) vor. Verlinke die Kriterien und gib dem Reviewer konkrete Prüfschritte mit erwarteten Ergebnissen. Trenne lokale Testergebnisse vom Status auf GitHub.

Verwende den Text beim Erstellen des Pull Requests und aktualisiere ihn bei weiteren Änderungen. Erhalte dabei die Beiträge anderer Personen. Falls die Veröffentlichung nicht beauftragt ist, stelle den Entwurf im Chat bereit.

Schließe jede bearbeitete Aufgabe mit drei Punkten pro ID ab.

- **Geändert** – Welche Dateien hast du geändert und warum?
- **Geprüft** – Welche Prüfungen liefen mit welchem Ergebnis? Was konntest du nicht prüfen?
- **Offen** – Welche Entscheidungen, Integrationen oder fachlichen Abnahmen stehen noch aus?

## 13. Unklarheiten und Widersprüche

Prüfe zuerst, ob Code, Issue oder Dokumentation die Frage beantworten. Wenn eine fehlende Entscheidung die Umsetzung beeinflusst, frage vor dem betroffenen Schritt gezielt nach. Nenne bei Widersprüchen beide Fundstellen und erkläre die Auswirkung. Bearbeite unabhängige Teile weiter und benenne den blockierten Teil samt ID.

## 14. Sprintplanung und Issue-Erstellung

Ermittle bei einer Sprintaufgabe vor dem Implementierungsplan aus dem Issue-Link oder der Aufgaben-ID die zugehörige Datei `Dokumente/Sprint-<Nummer>.md`. Lies sie vollständig einschließlich Testdaten und Reviewablauf. Nenne Datei, Aufgaben-ID und Abhängigkeiten. Bei mehreren Issues zur selben ID gilt der vereinbarte Teilumfang des beauftragten Issues. Kläre fehlende oder widersprüchliche Zuordnungen gemäß Abschnitt 13. Die höchste Sprintnummer allein bestimmt keine Zuordnung.

Folge bei einem neuen Sprint der [Sprintplanung](Dokumente/Sprint-Planung.md). Schlage Ziel, Umfang, Abhängigkeiten und Zuständigkeiten vor. Veröffentliche erst nach Zustimmung und im vereinbarten Umfang. Nutze für manuelle und automatisch erstellte Aufgaben dieselben [Issue-Felder](.github/ISSUE_TEMPLATE/implementierung.yml). Prüfe anschließend die tatsächlichen GitHub-Beziehungen und Zuweisungen.

## 15. Automatische Sicherheitsprüfungen

- **CodeQL** – Prüfe bei jedem Pull Request und Code-Review die verfügbaren Sicherheitsprüfungen für den neuesten Commit. Vergleiche neue CodeQL-Warnungen mit den Änderungen. Halte im Prüfbericht fest, welche Scans abgeschlossen sind, noch laufen oder nicht einsehbar sind.
- **Dependabot** – Prüfe bei Paketänderungen die betroffenen Warnungen und Versionsänderungen. Teste auch automatische Sicherheitsupdates und lasse sie vor dem Merge wie andere Änderungen prüfen.
- **Secret Scanning und Push Protection** – Prüfe vor dem Commit den Diff auf Zugangsdaten und API-Schlüssel. Umgehe keine Push-Sperre. Entferne erkannte Geheimnisse aus den betroffenen lokalen Commits vor dem Push. Melde bereits offengelegte Zugangsdaten sofort vertraulich zur Sperrung und Erneuerung. Gib die Werte weder im Chat noch auf GitHub wieder.
- **Umgang mit Befunden** – Behebe bei der Umsetzung neue Sicherheitsprobleme im beauftragten Bereich und prüfe die Korrektur. Melde bei einem reinen Review die Befunde ohne Codeänderungen. Unterdrücke oder schließe Warnungen nur nach Abstimmung und mit dokumentierter Begründung.
