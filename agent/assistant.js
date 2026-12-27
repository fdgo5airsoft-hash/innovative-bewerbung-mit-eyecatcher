'use strict';
// Die Belege stammen aus dem bestehenden Profil im Repository, nicht aus
// einer Analyse der Originalzeugnisse. Kein Score oder künstliche Qualifikation.
const evidence = [
  { title: 'KI-Kompetenz', pattern: /\bki\b|künstliche intelligenz|artificial intelligence|\bai\b|chatgpt|gemini|llm/iu, text: 'Zertifizierter KI-Manager (DEKRA, 11/2026); KI-Tools im Arbeitsalltag.', source: 'Profil / DEKRA-Zertifikat', sentence: 'Als zertifizierter KI-Manager bringe ich aktuelles KI-Wissen und praktische Erfahrung im Einsatz von KI-Werkzeugen mit.' },
  { title: 'Systemeinführung', pattern: /systemeinführung|implementierung|rollout|key[ -]?user|change management|softwareeinführung/iu, text: 'Key User bei einer CRM-Einführung von Projektbeginn an; Einführung einer Telefonanlage.', source: 'A. Pflüger', sentence: 'Bei einer CRM-Einführung habe ich als Key User von Projektbeginn an mitgewirkt.' },
  { title: 'Schulung und Onboarding', pattern: /schulung|training|onboarding|anwendungsbetreuung|enablement/iu, text: 'Pharma-Außendienst nach CRM-Einführung geschult und unterstützt.', source: 'A. Pflüger', sentence: 'Nach der CRM-Einführung habe ich den Pharma-Außendienst geschult und bei der Anwendung unterstützt.' },
  { title: 'ERP und CRM', pattern: /\berp\b|\bcrm\b|dynamics|business central|sage|warenwirtschaft/iu, text: 'Microsoft Dynamics NAV / Business Central, Sage Office Line und CRM aus Anwendersicht.', source: 'Profil / JR Industries / A. Pflüger', sentence: 'Ich kenne ERP- und CRM-Systeme aus der Anwenderpraxis, darunter Dynamics NAV, Business Central und Sage Office Line.' },
  { title: 'Kundenservice und Vertrieb', pattern: /customer success|kundenbetreuung|kundenservice|vertrieb|account management|kundenberatung|auftragsabwicklung|kundenkontakt|serviceberatung/iu, text: 'Über 25 Jahre Berufspraxis, u. a. B2B-Kundenbetreuung und Auftragsabwicklung.', source: 'Werdegang', sentence: 'Meine langjährige Berufspraxis in Kundenbetreuung, Vertrieb und Auftragsabwicklung hilft mir, Kundenbedürfnisse aus dem Alltag heraus zu verstehen.' },
  { title: 'Prozesse und Projekte', pattern: /prozessmanagement|prozessoptimierung|projektkoordination|projektmanagement|ablauforganisation|prozessverantwortung/iu, text: 'Mitarbeit bei der Einführung von Prozessmanagement; Kunden- und Vertriebsprojekte bis 250.000 €.', source: 'A. Pflüger / Flötotto', sentence: 'Ich habe an der Einführung von Prozessmanagement mitgewirkt und Kunden- und Vertriebsprojekte begleitet.' },
  { title: 'Disposition', pattern: /disposition|einsatzplanung|servicetechniker|servicekoordination/iu, text: 'Einsatzplanung für sechs Servicetechniker und Abstimmung mit Industriepartnern.', source: 'van der Ven Dental', sentence: 'Im Dentalbereich war ich für die operative Einsatzplanung von sechs Servicetechnikern zuständig.' },
  { title: 'Internationales Umfeld', pattern: /international|englisch|export|zoll|\benglish\b/iu, text: 'Englisch verhandlungssicher, Erfahrung mit internationalen Kunden, Zoll und Export.', source: 'JR Industries / Flötotto', sentence: 'Ich bringe Erfahrung mit internationalen Kunden, englischer Korrespondenz sowie Zoll und Export mit.' },
  { title: 'Versandorganisation / Teamführung', pattern: /lagerleitung|versandorganisation|versandbereich|lagerstruktur|teamführung|personalführung/iu, text: 'Versandbereich von Grund auf aufgebaut; rund zehn Mitarbeitende geführt.', source: 'Orthim', sentence: 'Bei Orthim habe ich einen Versandbereich von Grund auf aufgebaut und rund zehn Mitarbeitende geführt.' }
];
const sheets = {
  angebot: { title: 'Angebot – Software & IT', pdf: 'Angebot', terms: [/software/iu,/\bsaas\b/iu,/it-dienstleistung/iu,/systemhaus/iu,/softwareanbieter/iu] },
  typenschild: { title: 'Typenschild – Industrie & Mittelstand', pdf: 'Typenschild', terms: [/maschinenbau/iu,/produktion/iu,/fertigung/iu,/industrie/iu,/anlagenbau/iu,/nutzfahrzeug/iu] },
  beipackzettel: { title: 'Beipackzettel – Pharma & Gesundheit', pdf: 'Beipackzettel', terms: [/pharma/iu,/dental/iu,/medizin/iu,/gesundheit/iu,/apotheke/iu,/arzneimittel/iu] }
};
function analyze(role, description, industry = 'auto') {
  const input = role + ' ' + description;
  const matches = evidence.flatMap(item => {
    const found = input.match(item.pattern);
    return found ? [{ ...item, keyword: found[0] }] : [];
  });
  const scores = Object.entries(sheets).map(([id, sheet]) => [id, sheet.terms.filter(regex => regex.test(input)).length]).sort((a,b) => b[1]-a[1]);
  const automatic = scores[0][1] > 0 && scores[0][1] > scores[1][1] ? scores[0][0] : null;
  const sheet = Object.hasOwn(sheets, industry) ? industry : industry === 'auto' ? automatic : null;
  return { matches, sheet, automatic, manual: industry !== 'auto' };
}
function buildDraft(role, company, matches) {
  const title = role.trim(), org = company.trim();
  const sentences = matches.slice(0,3).map(item => item.sentence);
  if (!sentences.length) sentences.push('Ich bringe über 25 Jahre kaufmännische Berufspraxis mit und habe mich zum KI-Manager (DEKRA) weitergebildet.');
  return {
    subject: 'Bewerbung als ' + title,
    text: 'Guten Tag,\n\nIhre Ausschreibung als ' + title + (org ? ' bei ' + org : '') + ' hat mein Interesse geweckt. Besonders interessiert mich, wie ich meine bisherigen Erfahrungen in Ihr Team einbringen kann.\n\n' + sentences.join(' ') + '\n\nGerne erläutere ich Ihnen im persönlichen Gespräch, wie ich Sie in dieser Position unterstützen kann.\n\nMit freundlichen Grüßen\nSascha Brune'
  };
}
if (typeof module !== 'undefined') module.exports = { analyze, buildDraft, sheets, evidence };
if (typeof document !== 'undefined') {
  const $ = id => document.getElementById(id);
  const form = $('job-form');
  function clearOutput() {
    $('output').hidden = true; $('empty').hidden = false; $('matches').replaceChildren();
    $('draft').value = ''; $('subject').value = ''; $('copied').textContent = '';
    $('output').querySelectorAll('input[type=checkbox]').forEach(x => x.checked = false);
  }
  form.addEventListener('reset', clearOutput);
  form.addEventListener('submit', event => {
    event.preventDefault();
    const role = $('role').value.trim(), description = $('description').value.trim();
    if (!role || !description) {
      const field = !role ? $('role') : $('description');
      field.setCustomValidity('Bitte geben Sie einen Text ein.');
      field.reportValidity(); return;
    }
    const result = analyze(role, description, $('industry').value);
    $('output').hidden = false; $('empty').hidden = true;
    $('result-summary').textContent = result.matches.length ? result.matches.length + ' thematische Anknüpfungspunkte erkannt (keine Eignungsbewertung).' : 'Keine eindeutigen Schlüsselwörter erkannt. Bitte Anforderungen manuell abgleichen.';
    $('matches').replaceChildren();
    result.matches.forEach(item => {
      const li = document.createElement('li'), title = document.createElement('strong'), body = document.createElement('div'), source = document.createElement('small');
      title.textContent = item.title; body.textContent = item.text;
      source.textContent = 'Gefunden: „' + item.keyword + '“ · Beleg: ' + item.source;
      li.append(title,body,source); $('matches').append(li);
    });
    $('sheet-link').hidden = $('pdf-link').hidden = !result.sheet;
    if (result.sheet) {
      const sheet = sheets[result.sheet];
      $('recommendation').textContent = sheet.title + (result.manual ? ' (manuell gewählt)' : ' (Vorschlag nach Branchenbegriffen)');
      $('sheet-link').href = '../profilseite/#' + result.sheet;
      $('pdf-link').href = '../pdf/' + sheet.pdf + '_Sascha_Brune.pdf';
    } else {
      $('recommendation').textContent = result.manual ? 'Kein Bewerbungsblatt ausgewählt.' : 'Keine eindeutige Branche erkennbar. Bitte eine Branche auswählen und erneut prüfen.';
    }
    const draft = buildDraft(role, $('company').value, result.matches);
    $('subject').value = draft.subject; $('draft').value = draft.text;
    $('copied').textContent = '';
    $('output').querySelectorAll('input[type=checkbox]').forEach(x => x.checked = false);
  });
  ['role','description'].forEach(id => $(id).addEventListener('input', () => $(id).setCustomValidity('')));
  $('copy').addEventListener('click', async () => {
    const content = $('subject').value + '\n\n' + $('draft').value;
    try {
      await navigator.clipboard.writeText(content);
      $('copied').textContent = 'Betreff und Nachricht kopiert.';
    } catch {
      $('draft').focus(); $('draft').select();
      $('copied').textContent = 'Zwischenablage nicht verfügbar. Bitte markierten Text und Betreff manuell kopieren.';
    }
  });
}
