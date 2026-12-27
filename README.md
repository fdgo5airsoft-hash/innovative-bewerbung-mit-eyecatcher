# Innovative Bewerbung mit Eyecatcher

Bewerbungsunterlagen von Sascha Brune, die aus dem Stapel der Standardbewerbungen herausstechen sollen.
Ausrichtung: KI- und Systemeinführung, Customer Success, ERP-Praxis.

## Inhalt

| Ordner | Was |
|---|---|
| `profilseite/` | Responsive Bewerbungsseite (`index.html`, `profile.css`, `profile.js`) mit Branchenwahl, Dokumentvorschau und PDF-Download, belegten Stärken, Zeugniszitaten, Kompetenzfilter und Werdegang, dazu die drei unveränderten Eyecatcher-Blätter als HTML. `fonts.css` enthält die Schrift Archivo (SIL Open Font License) eingebettet. |
| `pdf/` | Die drei Blätter als druckfertige A4-PDFs: Beipackzettel (Pharma & Gesundheit), Typenschild (Industrie & Mittelstand), Angebot (Software & IT). |
| `scripts/render-pdfs.js` | Erzeugt die PDFs neu aus den HTML-Blättern. |

Die bisherigen PDFs und QR-Codes bleiben unverändert. Die ältere Profilseite ist als Claude-Artifact verlinkt: https://claude.ai/artifact/5JuifVrcQS1iy4EAP1AkPx
Die QR-Codes auf den Blättern führen weiterhin dorthin.

## Neue Profilseite öffnen

Lokal: das Repository herunterladen und `profilseite/index.html` im Browser öffnen. Eine Installation ist nicht nötig.

Für GitHub Pages: unter Settings → Pages die Quelle „Deploy from a branch“, Branch `main`, Ordner `/ (root)` auswählen. Die Startseite im Repository-Wurzelverzeichnis leitet dann auf die Profilseite weiter. Die bisherigen QR-Codes müssen bei Bedarf separat aktualisiert werden.

Die neue Seite verwendet ausschließlich lokale Dateien und keine externen Tracking- oder Schrift-Dienste.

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

