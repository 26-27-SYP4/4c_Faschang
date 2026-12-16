# Arbeitsweise im Holzbackofen-Konfigurator

Bei Implementierungsaufträgen genügt eine eindeutige Aufgaben-ID, zum Beispiel „Setze S2-04 um“.

1. Lies [Ziel und Rollen](Dokumente/Anforderungsdokument.md). Für S2-01 bis S2-08 steht der genaue Arbeitsumfang in [Sprint 2](Dokumente/Sprint-2.md). Bei einer einzelnen F-ID gilt der entsprechende Abschnitt der [funktionalen Anforderungen](Dokumente/Anforderungen/Funktionale-Anforderungen.md). Eine referenzierte Abhängigkeit ist kein zusätzlicher Auftrag.
2. Prüfe vorhandenen Code, Schnittstellen im [Solution Design](Dokumente/Solution-Design.md), passende [Qualitätsanforderungen](Dokumente/Anforderungen/Qualitaetsanforderungen.md) und die verknüpften [Tests](Dokumente/Anforderungen/Abnahmetests.md). Nutze den vorhandenen Stack und die Versionen im Repository.
3. Prüfe die [offenen Fragen](Dokumente/Anforderungen/Fragen.md) für Team und Kunde. Für Tests gelten die ausdrücklich genannten Beispiele. Wo eine fachliche Entscheidung fehlt, bearbeite die unabhängigen Teile und benenne die noch blockierte Funktion samt ID. Frage nur nach einer Entscheidung, die den beauftragten Teil tatsächlich blockiert.
4. Ändere nur den beauftragten Bereich und seine Tests. Verwende bei fehlender Gegenstelle im Test eine Nachbildung des dokumentierten Vertrags. Ersetze keine fremden Änderungen. Melde einen Vertragswiderspruch mit beiden Fundstellen, bevor du davon abhängiges Verhalten festlegst.
5. Prüfe den Erfolgsfall und die betroffenen Grenz- oder Fehlerfälle. Führe für geänderte Anwendungsteile die passenden Schritte aus [Build und Test](README.md#build-und-test) und [CI](.github/workflows/ci.yml) aus. Ein erfolgreicher Build ohne ausgeführte Tests ist kein Testnachweis.
6. Berichte je ID kurz über Änderungen, tatsächlich ausgeführte Prüfungen, Ergebnisse und ausstehende Integration oder Fachabnahme. Bei reinen Dokumentänderungen prüfe stattdessen Links, IDs und Konsistenz. Halte GitHub-Beschreibungen kurz und verlinke die Kriterien.
