# Innovative Bewerbung mit Eyecatcher

Bewerbungsunterlagen von Sascha Brune, die aus dem Stapel der Standardbewerbungen herausstechen sollen.
Ausrichtung: KI- und Systemeinführung, Customer Success, ERP-Praxis.

## Inhalt

| Ordner | Was |
|---|---|
| `profilseite/` | Interaktive Profilseite (`index.html`) mit Branchenwahl, „Warum ich Ihr Team bereichere“, Zeugniszitaten, Kompetenzfilter und Werdegang, dazu die drei Eyecatcher-Blätter als HTML. `fonts.css` enthält die Schrift Archivo (SIL Open Font License) eingebettet. |
| `pdf/` | Die drei Blätter als druckfertige A4-PDFs: Beipackzettel (Pharma & Gesundheit), Typenschild (Industrie & Mittelstand), Angebot (Software & IT). |
| `scripts/render-pdfs.js` | Erzeugt die PDFs neu aus den HTML-Blättern. |
| `bewerbungsagent/` | Quelltext der App „Bewerbungsagent“: Stellensuche mit Claude und Websuche, Merkliste, pro Stelle Anschreiben, angepasster Lebenslauf, Bewerbungsmappe als PDF (mit Eyecatcher-Blatt vorn) und E-Mail-Entwurf für Outlook. |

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

## Bewerbungsagent

Die App läuft nur als Claude-Artifact, denn sie nutzt dessen Funktionen: Claude mit Websuche, Speicher pro Person, Datei-Uploads und Downloads. Als lokale Datei geöffnet zeigt sie die Oberfläche, sucht aber nicht.

- Die Datei hier ist eine Kopie des Artifacts vom 27.12.2026. Änderungen werden im Artifact gemacht und danach hierher übernommen.
- In dieser Kopie ist die Straße im Feld `strasse` leer, damit die Wohnadresse nicht öffentlich ist. Im Artifact ist sie gesetzt und steht im Briefkopf der Anschreiben.
- Die App fordert keinen Vollzugriff (`full-access`) an. Er würde die Websuche sperren.
- Die Eyecatcher-PDFs liegen im Artifact unter `eyecatcher/beipackzettel.pdf`, `eyecatcher/typenschild.pdf` und `eyecatcher/angebot.pdf`. Es sind dieselben Dateien wie in `pdf/`.
