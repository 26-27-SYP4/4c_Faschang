# Funktionale Anforderungen

**Zugehöriger Arbeitsauftrag:** [#2 – Funktionale Anforderungen ausarbeiten](../Anforderungsdokument.md#arbeitsauftrag-2--funktionale-anforderungen-ausarbeiten)

Jede Anforderung beschreibt ein beobachtbares Verhalten. Wo Geschäftsregeln noch fehlen, ist die Anforderung als offen markiert und erfindet keine Regel.

## F-01 – Konfigurationsoptionen anzeigen

- **Beschreibung:** Der Konfigurator bietet die verfügbaren Auswahlmöglichkeiten für Grundkorpus, Seitenwände, Dach und Zubehör an.
- **Priorität:** Muss (Vorschlag)
- **Status:** Bestätigt durch das Product Goal; konkreter Katalog offen
- **Akzeptanzkriterien:** Alle vom Admin freigegebenen Optionen werden in der passenden Kategorie mit ihrer verständlichen Bezeichnung angezeigt. Nicht verfügbare Optionen können nicht ausgewählt werden.
- **Offen:** Vollständiger Optionskatalog und erforderliche Detailangaben.

## F-02 – Gültige Kombinationen berücksichtigen

- **Beschreibung:** Der Konfigurator verhindert oder kennzeichnet Kombinationen, die laut den bestätigten Geschäftsregeln nicht zulässig sind.
- **Priorität:** Muss (Vorschlag)
- **Status:** Offen
- **Akzeptanzkriterien:** Nach Festlegung der Kombinationsregeln werden erlaubte und nicht erlaubte Beispielkombinationen dokumentiert und gegen das konfigurierte Verhalten geprüft.
- **Offen:** Es ist noch nicht bekannt, ob und welche Kombinationen ausgeschlossen werden müssen.

## F-03 – Vorschau aktualisieren

- **Beschreibung:** Die visuelle Vorschau stellt die ausgewählte Ofenausführung dar und aktualisiert sich bei einer Auswahländerung.
- **Priorität:** Muss (Vorschlag)
- **Status:** Bestätigt durch das Product Goal
- **Akzeptanzkriterien:** Nach Änderung einer Komponente zeigt die Vorschau die gewählte Ausführung; die angezeigten Bestandteile stimmen mit der Zusammenfassung überein.
- **Offen:** Welche Komponenten visuell dargestellt werden können und welche Bilder/Modelle bereitgestellt werden.

## F-04 – Preis berechnen und anzeigen

- **Beschreibung:** Der Konfigurator berechnet den angezeigten Gesamtpreis anhand der hinterlegten Preise der ausgewählten Bestandteile.
- **Priorität:** Muss (Vorschlag)
- **Status:** Berechnung bestätigt; Preisregeln teilweise offen
- **Akzeptanzkriterien:** Für jede freigegebene Beispielkonfiguration entspricht der angezeigte Betrag der Summe nach den bestätigten Preisregeln. Eine Änderung der Auswahl aktualisiert den Preis.
- **Offen:** Länder- und kundenspezifische Preise und Steuern, Währung, Rundung, Lieferkosten und allfällige weitere Zuschläge. Bis zur Klärung darf kein Preis als verbindliches Angebot bezeichnet werden.

## F-05 – Konfiguration zusammenfassen

- **Beschreibung:** Vor dem Absenden zeigt die Webapp eine Zusammenfassung der ausgewählten Ausführung und des berechneten Preises.
- **Priorität:** Soll (Vorschlag)
- **Status:** Bestätigt durch das Product Goal
- **Akzeptanzkriterien:** Die Zusammenfassung enthält alle ausgewählten Komponenten und den im Konfigurator angezeigten Gesamtpreis. Änderungen vor dem Absenden sind möglich.

## F-06 – Anfrage erfassen und speichern

- **Beschreibung:** Ein Kunde kann seine Konfiguration mit den vereinbarten Kontaktdaten als Anfrage übermitteln. Die Anfrage wird gespeichert und ist für die zuständige Admin-/Vertriebsrolle sichtbar.
- **Priorität:** Muss (Vorschlag)
- **Status:** Grundablauf bestätigt; Formulardetails offen
- **Akzeptanzkriterien:** Eine gültige Anfrage wird einmal gespeichert, erhält eine eindeutige Kennung und erscheint mit Konfiguration und Kontaktdaten in der Admin-Ansicht. Bei fehlenden Pflichtangaben wird erklärt, was ergänzt werden muss.
- **Offen:** Pflichtfelder, Gastanfragen, Bestätigung an den Kunden und konkretes Anfrage-Statusmodell.

## F-07 – PDF-Konfigurationsübersicht erzeugen

- **Beschreibung:** Für eine übermittelte Anfrage wird eine PDF-Konfigurationsübersicht erzeugt, die als Grundlage für Beratung und manuelle Übernahme nach AMS-ERP dient.
- **Priorität:** Muss (Vorschlag)
- **Status:** Erzeugung und Zweck bestätigt; Inhalt offen
- **Akzeptanzkriterien:** Für eine gespeicherte Anfrage kann eine PDF-Datei abgerufen werden; die darin enthaltenen Konfigurations- und Preisdaten stimmen mit der gespeicherten Anfrage zum Absendezeitpunkt überein.
- **Offen:** Verbindliche Felder, Layout, Gültigkeit der Preisangabe und ob Kunden das PDF selbst herunterladen.
- **Abgrenzung:** Das PDF ist kein offizielles Angebot. Die offizielle Angebotserstellung erfolgt in AMS-ERP.

## F-08 – Historische Anfragewerte erhalten

- **Beschreibung:** Eine gespeicherte Anfrage behält die zum Absendezeitpunkt verwendete Konfiguration und Preisberechnung, auch wenn Admins Optionen oder Preise später ändern.
- **Priorität:** Muss (Vorschlag)
- **Status:** Vorgeschlagen im Backlog; fachliche Bestätigung erforderlich
- **Akzeptanzkriterien:** Eine vor einer Preisänderung gespeicherte Beispielanfrage zeigt nach der Änderung weiterhin ihre ursprünglichen Werte; eine neue Anfrage verwendet die aktualisierten Werte.
- **Offen:** Ob der gespeicherte Preis als unverbindliche Momentaufnahme oder mit weiterer fachlicher Bedeutung gilt.

## F-09 – Kundenkonto und eigene Anfragen

- **Beschreibung:** Angemeldete Kunden können ihre eigenen Anfragen einsehen. Kunden dürfen nicht auf Anfragen anderer Kunden zugreifen.
- **Priorität:** Soll (Vorschlag)
- **Status:** Kundenkonto und Zugriff auf eigene Anfragen im Product Goal genannt
- **Akzeptanzkriterien:** Ein Kunde sieht seine gespeicherten Anfragen; ein Zugriff auf die Anfrage eines anderen Kunden wird verweigert.
- **Offen:** Ob ein Konto zum Absenden zwingend erforderlich ist, Registrierung, Passwortzurücksetzung und Kontolöschung.

## F-10 – Optionen und Preise administrieren

- **Beschreibung:** Berechtigte Admins können verfügbare Konfigurationsoptionen und deren Preise ohne Codeänderung pflegen.
- **Priorität:** Muss (Vorschlag)
- **Status:** Bestätigt durch das Product Goal
- **Akzeptanzkriterien:** Eine Änderung an einer aktiven Option oder ihrem Preis wird nach dem Speichern im Konfigurator verwendet. Historische Anfragen bleiben entsprechend F-08 nachvollziehbar.
- **Offen:** Welche Felder, Freigaben, Änderungsprotokolle und Archivierungsregeln erforderlich sind.

## F-11 – Anfragen administrieren und bearbeiten

- **Beschreibung:** Admins/Vertrieb können alle eingegangenen Anfragen einsehen und im vereinbarten Umfang bearbeiten.
- **Priorität:** Muss (Vorschlag)
- **Status:** Grundfunktion bestätigt; Bearbeitungsumfang offen
- **Akzeptanzkriterien:** Eine neue Anfrage erscheint in der Admin-Ansicht mit ihren gespeicherten Angaben. Nur berechtigte Admins können die Verwaltungsfunktionen nutzen.
- **Offen:** Zulässige Bearbeitungen, Statuswerte, interne Notizen, Zuweisung und Kennzeichnung der manuellen ERP-Übernahme.

## F-12 – Rollen und Berechtigungen durchsetzen

- **Beschreibung:** Die Webapp unterscheidet Kunden- und Admin-/Vertriebsberechtigungen.
- **Priorität:** Muss (Vorschlag)
- **Status:** Bestätigt durch das Product Goal
- **Akzeptanzkriterien:** Kunden können ausschließlich eigene Anfragen einsehen; Verwaltungsfunktionen sind nur für berechtigte Admins verfügbar.

## F-13 – In bestehende Homepage einbinden

- **Beschreibung:** Der Konfigurator wird in die bestehende Firmenhomepage eingebunden.
- **Priorität:** Soll (Vorschlag)
- **Status:** Produktziel nennt die Einbindung; technische Ausführung offen
- **Akzeptanzkriterien:** Nach Festlegung der Einbindungsart ist der Konfigurator über die vereinbarte Stelle der Homepage erreichbar und seine Kernabläufe funktionieren.
- **Offen:** Hosting, Domain/Unterpfad, Navigation und technische Integrationsform.
