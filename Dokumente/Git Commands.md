# Git & GitHub Workflow Guide

## Beim Beginn der Arbeit

Vor dem Start solltest du sicherstellen, dass du auf dem aktuellsten Stand bist:

```bash
git switch main
git pull
git branch                  # Zeigt alle Branches und markiert den aktuellen
git branch [branch-name]    # Erstellt einen neuen Branch
git switch -c [branch-name] # Erstellt einen neuen Branch und wechselt direkt dorthin
```

---

## Nach dem Programmieren

Wenn du deine Änderungen gespeichert und getestet hast, lädst du sie hoch:

```bash
git add .                   # Fügt alle geänderten Dateien zum Staging hinzu
git commit -m "Deine Nachricht" # Speichert die Änderungen mit einer Commit-Nachricht
git push                    # Lädt die Commits auf GitHub hoch
git log                     # Zeigt die Commit-History des aktiven Branches
```

---

## Pull Request (PR) Workflow

1. **Erstellen:** Wenn dein Branch fertig ist, öffnest du auf GitHub einen Pull Request (PRQ).
2. **Review:** Mindestens eine andere Person überprüft den Code.
3. **Mergen:** Nach erfolgreicher Review wird der Code in den `main`-Branch gemergt.
4. **Konflikte lösen:** Falls ein Merge-Konflikt entsteht, löst diesen die Person, die den Code geschrieben hat.
