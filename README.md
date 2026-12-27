# Innovative Bewerbung mit Eyecatcher

Bewerbungsunterlagen von Sascha Brune, die aus dem Stapel der Standardbewerbungen herausstechen sollen.
Ausrichtung: KI- und Systemeinführung, Customer Success, ERP-Praxis.

## Inhalt

| Ordner | Was |
|---|---|
| `profilseite/` | Interaktive Profilseite (`index.html`) mit Branchenwahl, „Warum ich Ihr Team bereichere“, Zeugniszitaten, Kompetenzfilter und Werdegang, dazu die drei Eyecatcher-Blätter als HTML. `fonts.css` enthält die Schrift Archivo (SIL Open Font License) eingebettet. |
| `pdf/` | Die drei Blätter als druckfertige A4-PDFs: Beipackzettel (Pharma & Gesundheit), Typenschild (Industrie & Mittelstand), Angebot (Software & IT). |
| `scripts/render-pdfs.js` | Erzeugt die PDFs neu aus den HTML-Blättern. |

Die Profilseite läuft online als Claude-Artifact: https://claude.ai/artifact/5JuifVrcQS1iy4EAP1AkPx
Die QR-Codes auf den Blättern führen dorthin.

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

