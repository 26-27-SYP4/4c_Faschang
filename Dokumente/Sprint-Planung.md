# Vom Sprintziel zu GitHub-Issues

Dieser Leitfaden ergänzt den [Sprintablauf](Sprint%20Ablauf.md). Für die Umsetzung einzelner Aufgaben gilt die [Arbeitsweise](../AGENTS.md). Ein möglicher Startauftrag lautet „Plane mit mir Sprint 3 und zeige mir vor der Veröffentlichung die Aufgabenverteilung.“

## 1. Umfang vorschlagen

1. Prüfe den Stand auf `main`, offene und geschlossene Issues, laufende Branches und Pull Requests sowie die Ergebnisse des letzten Reviews. Trenne bereits integrierte Arbeit von Entwürfen.
2. Wähle mit dem Team ein vorführbares Nutzerziel aus dem [Anforderungsdokument](Anforderungsdokument.md). Ordne ihm die [F-IDs](Anforderungen/Funktionale-Anforderungen.md), [Qualitätsziele](Anforderungen/Qualitaetsanforderungen.md) und die betroffenen Schritte der [Abnahmetests](Anforderungen/Abnahmetests.md) zu. Halte ausdrücklich fest, was später folgt.
3. Gleiche [offene Fragen](Anforderungen/Fragen.md) und [Schnittstellen](Solution-Design.md) ab. Benenne blockierte Teile und benötigte Entscheidungen. Verwende für unabhängige Teile vereinbarte Testdaten.
4. Plane auch technische Vorarbeiten wie Datenquellen, API-Verträge oder Migrationen ein. Kennzeichne, was parallel mit nachgebildeten Schnittstellen entwickelt werden kann und was für die Integration vorliegen muss.

## 2. Sprint und Verteilung abstimmen

Kopiere die [Sprintvorlage](Sprint-Vorlage.md) als Entwurf für `Dokumente/Sprint-<Nummer>.md`. Ersetze die Platzhalter. Nummeriere die Aufgaben je Sprint fortlaufend, etwa `S3-01`. Behalte bestehende F-IDs bei. Nutze eigene Überschriften für die Sprint-IDs, damit Links wie [S2-03](Sprint-2.md#s2-03) direkt zur Aufgabe führen.

Zeige dem Team pro Aufgabe die Sprint-ID, den Anforderungsbezug, das geplante Ergebnis, die zuständige Person, das Über-Issue, vorhandene oder neue Teil-Issues und Vorgänger. Berücksichtige Aufwand, bestehende Zuständigkeiten und gemeinsam bearbeitete Dateien. Gib bei geteilter Arbeit für jede Person den eigenen Teil an. Stimme Umfang und Verteilung vor der Veröffentlichung ab.

## 3. Auf GitHub veröffentlichen

1. Stelle nach Zustimmung sicher, dass der Sprintplan unter den verwendeten Links erreichbar ist. Verlinke in Issues direkt auf den veröffentlichten Abschnitt und die Kriterien. Verwende bei einem noch offenen Dokumentations-PR einen erreichbaren Link und aktualisiere ihn nach dem Merge auf `main`.
2. Suche vor dem Anlegen nach F-ID, Sprint-ID und Inhalt. Prüfe auch geschlossene Issues. Verwende passende Aufgaben weiter, erhalte fremde Beiträge und lege nur fehlende Aufgaben an. Bündle zusammengehörige Arbeit unter einem **Parent Issue** mit Ziel, Umfang und Reviewlink.
3. Nutze für jede Implementierungsaufgabe das [Issue-Formular](../.github/ISSUE_TEMPLATE/implementierung.yml). Bei Erstellung per KI oder API verwende die Feldnamen in derselben Reihenfolge als Markdown-Überschriften. Halte Beschreibungen kurz und verlinke ausführliche Kriterien.
4. Füge die Aufgaben auf GitHub als **Sub-Issues** zum passenden Parent hinzu. Setze bei der abhängigen Aufgabe unter **Relationships → Blocked by** die notwendigen Vorgänger. Kontrolliere die Gegenrichtung **Blocking** beim Vorgänger. Reine Abstimmung zwischen parallel bearbeitbaren Teilen gehört in die Beschreibung.
5. Setze die vereinbarten **Assignees**. Prüfe nach dem Speichern die tatsächlichen Beziehungen und Zuweisungen. Formularfelder und Textverweise allein stellen sie nicht her. Wenn Rechte oder Werkzeuge fehlen, liste die noch fehlenden Verknüpfungen einzeln auf.

## 4. Ergebnis prüfen

- Deckt jede Sprint-ID mindestens ein Issue ab? Sind geteilte Aufgaben überschneidungsfrei und alle technischen Voraussetzungen erfasst?
- Stimmen Links, IDs, Tests, Parent, Zuständigkeiten und Abhängigkeiten mit dem Plan überein? Gibt es doppelte Aufgaben oder Verweise auf sich selbst?
- Entferne in einer Prüfliste gedanklich alle Aufgaben ohne offene Vorgänger und wiederhole das für die übrigen. Bleiben Aufgaben übrig, prüfe sie auf fehlende Vorgänger oder Zyklen. Ändere keine echten Beziehungen für diesen Test.
- Berichte über neue und wiederverwendete Issues, mögliche parallele Starts, offene Punkte und den gemeinsamen Reviewablauf.

## Probelauf mit Sprint 2

Vergleiche [Sprint 2](Sprint-2.md) lesend mit [#37](https://github.com/26-27-SYP4/4c_Faschang/issues/37) und [#38](https://github.com/26-27-SYP4/4c_Faschang/issues/38). Lege dabei keine Issues an.

| Parent | Sprintaufgabe | Issue und Umfang | Vorgänger für die Integration |
| --- | --- | --- | --- |
| #37 | S2-01 | #55 Beispielkatalog | keine |
| #37 | S2-02 | #56 Katalog-API | #55 |
| #37 | S2-03 | #43 Katalog laden und Kategorien einbinden | #56 |
| #37 | S2-03 | #45 Optionsliste anzeigen | #56 |
| #37 | S2-04 | #46 Auswahl verwalten | #43, #45 |
| #38 | S2-05 | #39 Testregeln | #55 |
| #38 | S2-06 | #40 Kombinationen prüfen | #55, #39 |
| #38 | S2-07 | #41 API und Angular verbinden | #46, #40 |
| #38 | S2-08 | #42 Konflikte erklären | #41 |

Erwartet werden acht Sprintaufgaben, neun Teil-Issues und elf Abhängigkeiten. #43 und #45 teilen sich eine Sprint-ID und können mit dem [API-Vertrag](Solution-Design.md#sprint-2-api) parallel beginnen. Bei #41 teilen sich zwei Personen ein Issue. Der [Reviewablauf](Sprint-2.md#reviewablauf) deckt nur einen Teil von UAT-01 ab.
