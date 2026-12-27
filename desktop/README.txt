BEWERBUNGSAGENT 2027 — KI-STELLENSUCHE — SASCHA BRUNE
Windows 10 / Windows 11

INSTALLATION
1. Die ZIP-Datei vollständig entpacken (nicht direkt im ZIP öffnen).
2. Eine bereits geöffnete alte App schließen. Im entpackten Ordner
   Installieren.cmd doppelt anklicken. Vorhandene Bewerbungsdaten bleiben erhalten.
3. Mit J bestätigen. Die Installation benötigt keine Admin-Rechte.
4. Die App startet und eine Verknüpfung „Bewerbungsagent 2027“
   wird auf dem Desktop und im Startmenü angelegt.

Wenn keine Bewerbungsagent.exe im Paket liegt, baut die Setup-Datei
die native Windows-Anwendung mithilfe des Windows-.NET-Framework-
Compilers (csc.exe). Dazu ist kein Download nötig. Falls der
Compiler auf dem Computer fehlt, bricht das Setup mit Hinweis ab.
Die App ist nicht digital signiert; Windows kann deshalb einen
Sicherheitshinweis anzeigen. Keine Schutzmechanismen deaktivieren.

AUTONOME KI-STELLENSUCHE
Die eigenständige ChatGPT-Suche läuft täglich um 10 Uhr (Europe/Berlin)
in der Cloud – auch wenn der Computer ausgeschaltet ist. Sie prüft
aktuelle Stellenanzeigen, bewertet die Passung zu deinem Profil und
erstellt für geeignete Stellen Bewerbungsentwürfe.

Übernahme in die Desktop-App:
1. Den JSON-Suchbericht aus ChatGPT herunterladen.
2. Im Reiter „KI-Stellensuche“ auf „Suchbericht importieren“ klicken.
3. Alternativ einmal den Download-Ordner zur Überwachung auswählen:
   Solange die App geöffnet ist, übernimmt sie passende
   Stellenangebote-Sascha-JJJJ-MM-TT.json-Dateien automatisch.
   Der ausgewählte Ordner wird lokal gespeichert. Die Überwachung
   lässt sich jederzeit stoppen. Andere Dateien werden nicht gelesen.
4. Eine Stelle auswählen, die Originalanzeige öffnen oder mit dem
   übernommenen Entwurf eine Bewerbung vorbereiten.

Die KI-Recherche ist ein eigener Cloud-Dienst; die Desktop-App lädt
nicht selbstständig auf private ChatGPT-Daten zu. Die Suchberichte
müssen zunächst heruntergeladen werden. Die App speichert Vorschläge
lokal und überschreibt keine bereits vorhandenen Entwürfe/Status.

FUNKTIONEN
• Stellenanzeige einfügen, thematische Anknüpfungspunkte ermitteln.
• Passendes Bewerbungsblatt vorschlagen: Angebot, Typenschild,
  Beipackzettel.
• Persönlichen E-Mail-Entwurf bearbeiten, kopieren und exportieren.
• Entwürfe mit Firma, Stelle, Text und Status speichern.
• Bewerbungsübersicht: Entwurf, Beworben, Gespräch, Absage,
  Zusage, Zurückgezogen. Status werden manuell gesetzt.
• PDF-Blätter öffnen/als Kopie speichern; interaktives Profil öffnen.

DATENSCHUTZ UND GRENZEN
Die lokale Desktop-Analyse ist regelbasiert; die autonome KI-Recherche
läuft separat in ChatGPT. Kein automatischer Bewerbungsversand.
Die Profilinformationen stammen aus den vorhandenen Projektunterlagen;
Originalnachweise und QR-Zieladressen vor Versand prüfen.
Die Anwendung sendet selbst keine Daten ins Internet.
Das interaktive Profil öffnet sich im Standardbrowser.
Gespeicherte Bewerbungen liegen unverschlüsselt im Windows-Benutzerkonto:
%LOCALAPPDATA%\SaschaBrune\Bewerbungsdaten\bewerbungen.xml
Entwürfe werden ausdrücklich gespeichert. Importierte Berichte werden
nach manueller Übernahme oder aktivierter Ordnerüberwachung mit
Status Vorschlag gespeichert.
Keine sensiblen Bewerbungsdaten an öffentliche Stellen hochladen.

DEINSTALLATION
Die Datei Deinstallieren.cmd aus dem Installationsordner starten:
%LOCALAPPDATA%\SaschaBrune\Bewerbungsagent
Die Übersicht bleibt erhalten, damit eine Neuinstallation nichts verliert.
