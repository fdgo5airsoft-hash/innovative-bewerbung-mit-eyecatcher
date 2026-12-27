# Innovative Bewerbung mit Eyecatcher

Bewerbungsunterlagen von Sascha Brune, die aus dem Stapel der Standardbewerbungen herausstechen sollen.
Ausrichtung: KI- und Systemeinführung, Customer Success, ERP-Praxis.

## Inhalt

| Ordner | Was |
|---|---|
| `profilseite/` | Interaktive, responsive Profilseite (`index.html`) mit Branchenwahl, direktem PDF-Download, Nachweisen, Kompetenzfilter und Werdegang, dazu drei Eyecatcher-Blätter als HTML. `fonts.css` enthält die Schrift Archivo (SIL Open Font License) eingebettet. |
| `pdf/` | Die drei Blätter als druckfertige A4-PDFs: Beipackzettel (Pharma & Gesundheit), Typenschild (Industrie & Mittelstand), Angebot (Software & IT). |
| `agent/` | Lokaler regelbasierter Bewerbungsassistent und Arbeitsanweisung für einen externen KI-Agenten. |
| `scripts/render-pdfs.js` | Erzeugt die PDFs neu aus den HTML-Blättern. |

Die Profilseite läuft online als Claude-Artifact: https://claude.ai/artifact/5JuifVrcQS1iy4EAP1AkPx
Die QR-Codes auf den Blättern führen dorthin.

## Profilseite und Assistent öffnen

Die Profilseite funktioniert ohne Build: `profilseite/index.html` lokal öffnen
oder die Repository-Wurzel über GitHub Pages bereitstellen.
Die öffentliche Zieladresse muss vor Weitergabe geprüft werden. Der bisherige
QR-Code bleibt unverändert.

Der Assistent `agent/index.html` verarbeitet eingefügte Anzeigen im Browser.
Er erkennt Schlüsselwörter, zeigt vorhandene Erfahrungen, empfiehlt ein Blatt
und erstellt einen editierbaren E-Mail-Entwurf. Es handelt sich nicht um ein
LLM-Backend: keine automatische Recherche, keine Speicherung und kein Versand.
Die Anleitung für einen externen Agenten steht in [agent/AGENT.md](agent/AGENT.md).

Lokal testen:

```bash
node --test tests/assistant.test.js
python -m http.server 8000
```

Danach `http://localhost:8000/` für das Profil und
`http://localhost:8000/agent/` für den Assistenten öffnen.

## PDFs neu erzeugen

Voraussetzung: Node.js und Playwright mit Chromium.

```bash
node scripts/render-pdfs.js
```

Jedes Blatt muss auf eine A4-Seite passen; das Skript warnt, wenn ein Blatt zu lang wird.

## Hinweise

- Alle Zitate stammen wörtlich aus den Arbeitszeugnissen. Keine Zitate erfinden oder umformulieren.
- Der Bewerbungsagent setzt Firma, Adresse, Datum und Referenz per pdf-lib in `pdf/Angebot_Sascha_Brune.pdf` ein, an festen Positionen (in pt) im Adressblock und in der Kopfzeile rechts. Wer das Layout des Angebots oben ändert, muss diese Positionen im Bewerbungsagenten anpassen.
- Lebenslauf, Arbeitszeugnisse und Zertifikat liegen bewusst nicht in diesem öffentlichen Repository.



## Windows-Desktop-App

Die native Windows Forms Anwendung liegt in `desktop/`. Die Setup-Datei
installiert sie ohne Administratorrechte im aktuellen Benutzerkonto. Der
Build-Workflow erzeugt ein ZIP mit vorkompilierter EXE, drei PDF-Blättern und
dem interaktiven Profil. Die App arbeitet offline und speichert Bewerbungen
nur lokal nach expliziter Auswahl. Sie recherchiert und versendet nicht
automatisch.
