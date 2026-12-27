const docs=[
 {id:'beipackzettel',label:'Pharma & Gesundheit',file:'beipackzettel.html'},
 {id:'typenschild',label:'Industrie & Mittelstand',file:'typenschild.html'},
 {id:'angebot',label:'Software & IT',file:'angebot.html'}
];
const pts=[
 {h:'Ich nehme Kollegen mit, wenn sich etwas ändert.',p:'Bei der Einführung einer neuen CRM-Software war ich Key User von Projektbeginn an und habe danach den Pharma-Außendienst geschult. Bei der neuen Telefonanlage und der Einführung von Prozessmanagement war ich ebenfalls vorn dabei.',s:'Lebenslauf, Homöopathisches Laboratorium A. Pflüger'},
 {h:'Ich übersetze zwischen Alltag und Technik.',p:'25 Jahre lang war ich selbst der Anwender: Dynamics NAV, Business Central, Sage, CRM. Ich weiß, wo Kollegen hängen bleiben, und als KI-Manager auch, wie man es löst.',s:'Lebenslauf, DEKRA-Zertifikat 11/2026'},
 {h:'Ich baue auf, statt nur zu übernehmen.',p:'Bei Orthim habe ich den Versandbereich von Grund auf aufgebaut: Regalsysteme und Lagerstrukturen geplant, Abläufe eingerichtet und rund zehn Mitarbeitende geführt.',s:'Lebenslauf, Orthim GmbH & Co. KG'},
 {h:'Ich bringe Ideen ein, nicht nur Arbeitszeit.',p:'„Bei wechselnden Anforderungen brachte er eigene Ideen konstruktiv ein und trug aktiv zur Umsetzung betrieblicher Abläufe bei.“',s:'Arbeitszeugnis JR Industries GmbH, 2026'},
 {h:'Ich bleibe ruhig, wenn es eng wird.',p:'„Er agierte immer ruhig, überlegt, zielorientiert und in hohem Maße präzise.“ Und: „Auch unter starker Belastung behielt er die Übersicht.“',s:'Arbeitszeugnisse van der Ven Dental 2024, A. Pflüger 2017'},
 {h:'Ich stelle das Team vor mich.',p:'Zwei Arbeitgeber schreiben unabhängig voneinander, dass ich, wenn nötig, persönliche Interessen zurückgestellt habe. Ein dritter nennt meine „immense Einsatzfreude“.',s:'Arbeitszeugnisse van der Ven Dental 2024, A. Pflüger 2017'},
 {h:'Ich lerne, bevor es jemand verlangt.',p:'Nach über 25 Berufsjahren habe ich mich neun Monate lang zum KI-Manager weitergebildet und die DEKRA-Prüfung bestanden. Neue Branchen lerne ich schnell: Arzneimittel, Dental, Designmöbel, Baustoffe, Nutzfahrzeugteile.',s:'Lebenslauf; Arbeitszeugnis JR Industries 2026'},
 {h:'Diese Bewerbung ist selbst ein Beleg.',p:'Die Blätter, diese Seite und meine Stellensuche habe ich mit KI-Werkzeugen selbst gebaut. Genau so würde ich KI auch in Ihrem Team einsetzen: praktisch, geprüft und so, dass Kollegen etwas davon haben.',s:'Sehen Sie selbst: Wählen Sie oben Ihre Branche.',me:1}
];
const quotes=[
 {t:'Er agierte immer ruhig, überlegt, zielorientiert und in hohem Maße präzise.',s:'van der Ven Dental GmbH & Co. KG, 2024',big:1},
 {t:'Er wurde wegen seines freundlichen und ausgeglichenen Wesens allseits sehr geschätzt.',s:'van der Ven Dental GmbH & Co. KG, 2024'},
 {t:'Aufgrund seiner raschen Auffassungsgabe arbeitete er sich schnell in neue Themengebiete ein und überblickte auch komplexere Zusammenhänge sicher.',s:'JR Industries GmbH, 2026'},
 {t:'Er zeigte ein hohes Maß an Eigeninitiative und zeichnete sich durch eine lösungsorientierte und praxisnahe Arbeitsweise aus.',s:'JR Industries GmbH, 2026'},
 {t:'Er arbeitete ausgesprochen kooperativ mit anderen zusammen und war stets zuverlässig.',s:'Flötotto Einrichtungssysteme GmbH, 2022'},
 {t:'Für alle auftretenden Probleme fand er ausnahmslos gute Lösungen.',s:'van der Ven Dental GmbH & Co. KG, 2024'},
 {t:'Sein Verhalten gegenüber Vorgesetzten, Kollegen sowie Kunden und Geschäftspartnern war jederzeit freundlich, verbindlich und professionell.',s:'JR Industries GmbH, 2026'}
];
const tags=[['einf','Systemeinführung & Schulung'],['ki','KI'],['erp','ERP & CRM'],['kunde','Kunden & Service'],['proz','Prozesse & Projekte'],['intl','International']];
const skills=[
 {t:'Key User bei Systemeinführungen',d:'neue CRM-Software von Projektbeginn an, Telefonanlage',k:['einf','erp'],e:'A. Pflüger'},
 {t:'Schulung von Kollegen',d:'Pharma-Außendienst nach der CRM-Einführung geschult und unterstützt',k:['einf'],e:'A. Pflüger'},
 {t:'Zertifizierter KI-Manager',d:'KI-Modelle im Unternehmen, Datenmanagement, Datenschutz und Compliance, KI-Projektmanagement',k:['ki','einf'],e:'DEKRA, 11/2026'},
 {t:'KI-Werkzeuge im Arbeitsalltag',d:'ChatGPT, Claude und Gemini seit über einem Jahr; diese Bewerbung',k:['ki'],e:'Praxis'},
 {t:'Microsoft Dynamics NAV / Business Central',d:'praktische Erfahrung aus Anwendersicht',k:['erp'],e:'ERP'},
 {t:'Sage Office Line',d:'Kunden- und Lieferantenstammdaten, kaufmännische und Produktionsunterlagen',k:['erp'],e:'JR Industries'},
 {t:'CRM-Systeme',d:'Einführung, Pflege und Auswertungen',k:['erp','kunde'],e:'A. Pflüger'},
 {t:'Kunden von der Anfrage bis zur Rechnung',d:'Apotheken, Praxen, Labore, Industrie-, Handels- und Großkunden',k:['kunde'],e:'alle Stationen'},
 {t:'Prozessmanagement eingeführt',d:'Mitarbeit bei der Einführung im Unternehmen',k:['proz','einf'],e:'A. Pflüger'},
 {t:'Versandbereich von Grund auf aufgebaut',d:'Lagerstrukturen geplant, rund zehn Mitarbeitende geführt',k:['proz'],e:'Orthim'},
 {t:'Projekte bis 250.000 €',d:'Kunden- und Vertriebsprojekte im Bildungs- und Objektbereich',k:['proz','kunde'],e:'Flötotto'},
 {t:'Einsatzplanung für sechs Servicetechniker',d:'operative Koordination, Abstimmung mit Industriepartnern',k:['proz','kunde'],e:'van der Ven Dental'},
 {t:'Internationale Kunden und Partner',d:'Englisch verhandlungssicher, Zoll und Export',k:['intl','kunde'],e:'JR Industries, Flötotto'}
];
const day=[
 ['Zuhören','Mit den Leuten sprechen, die täglich damit arbeiten: Wo hakt es wirklich?'],
 ['Auswählen','Ein Werkzeug, ein klarer Anwendungsfall. Kein Großprojekt zum Start.'],
 ['Ausprobieren','Im echten Ablauf, mit echten Vorgängen, Datenschutz geprüft.'],
 ['Schulen','Kurz, praxisnah, am Arbeitsplatz. So, wie ich es beim Außendienst gemacht habe.'],
 ['Begleiten','Fragen im Alltag auffangen. Ich bleibe Ansprechpartner.'],
 ['Verbessern','Was spart Zeit, was nicht? Nachjustieren und den nächsten Fall angehen.']
];
const cv=[
 ['03/2026 – 11/2026','Weiterbildung zum KI-Manager','WBS Training, Zertifikat der DEKRA Certification GmbH',2026.17,2026.9,1],
 ['01/2025 – 02/2026','Kaufmännischer Mitarbeiter','JR Industries GmbH, Zulieferer der Nutzfahrzeugindustrie',2025,2026.17],
 ['10/2022 – 09/2024','Serviceberater','van der Ven Dental GmbH & Co. KG',2022.8,2024.75],
 ['09/2021 – 10/2022','Vertriebsinnendienst Objekt & Handel','Flötotto Einrichtungssysteme GmbH',2021.7,2022.8],
 ['07/2017 – 08/2021','Vertrieb / Disposition Mineralik','Zimmermann-Gruppe',2017.5,2021.6],
 ['08/2006 – 06/2017','Verkauf / Kundenservice','Homöopathisches Laboratorium A. Pflüger',2006.6,2017.5],
 ['2001 – 2006','Lagerleitung / Versandorganisation','Orthim GmbH & Co. KG',2001,2006.5],
 ['07/1998 – 07/2001','Kaufmännischer Angestellter','A. Pflüger GmbH & Co. KG',1998.5,2001.5],
 ['1993 – 1997','Ausbildung Groß- und Außenhandel','Dachdecker-Einkauf eG, Lage',1993.7,1997.2]
];

const $ = id => document.getElementById(id);
const esc = s => String(s).replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const docDetails = {
  beipackzettel: { title: 'Der Beipackzettel', pdf: 'Beipackzettel' },
  typenschild: { title: 'Das Typenschild', pdf: 'Typenschild' },
  angebot: { title: 'Das Angebot', pdf: 'Angebot' }
};
const frame = $('doc');
const paperFrame = $('paper-frame');
const fit = () => { frame.style.transform = 'scale(' + paperFrame.clientWidth / 794 + ')'; };
if ('ResizeObserver' in window) new ResizeObserver(fit).observe(paperFrame);
window.addEventListener('resize', fit);
fit();

function pick(id, updateUrl = false) {
  const d = docs.find(x => x.id === id) || docs[0];
  const detail = docDetails[d.id];
  $('tabs').querySelectorAll('button').forEach(b => b.setAttribute('aria-pressed', String(b.dataset.id === d.id)));
  if (!frame.src.endsWith(d.file)) frame.src = d.file;
  frame.title = 'Vorschau: ' + detail.title;
  $('open').href = d.file;
  $('download').href = '../pdf/' + detail.pdf + '_Sascha_Brune.pdf';
  $('doc-title').textContent = detail.title;
  $('doc-desc').textContent = 'Für ' + d.label;
  $('doc-number').textContent = '0' + (docs.indexOf(d) + 1) + ' / 03';
  if (updateUrl) history.replaceState(null, '', '#' + d.id);
}
$('tabs').addEventListener('click', e => {
  const b = e.target.closest('button');
  if (b) pick(b.dataset.id, true);
});
window.addEventListener('hashchange', () => {
  const id = location.hash.slice(1);
  if (docs.some(d => d.id === id)) pick(id);
});
pick(location.hash.slice(1));

$('pts').innerHTML = pts.map(x => `<article class="pt${x.me ? ' me' : ''}"><h3>${esc(x.h)}</h3><p>${esc(x.p)}</p><small>${x.me ? '<a href="#bewerbung">Sehen Sie selbst: Wählen Sie Ihre Branche. ↗</a>' : esc(x.s)}</small></article>`).join('');
$('quotes').innerHTML = quotes.map(q => `<figure class="q${q.big ? ' big' : ''}"><p>${esc(q.t)}</p><figcaption>Arbeitszeugnis · ${esc(q.s)}</figcaption></figure>`).join('');

const on = new Set();
$('chips').innerHTML = tags.map(([k,l]) => `<button type="button" data-k="${k}" aria-pressed="false">${esc(l)}</button>`).join('');
$('skills').innerHTML = skills.map((s,i) => `<li data-i="${i}"><div><b>${esc(s.t)}</b><em>${esc(s.d)}</em></div><span>${esc(s.e)}</span></li>`).join('');
function filt() {
  let n = 0;
  $('skills').querySelectorAll('li').forEach(li => {
    const hit = !on.size || skills[Number(li.dataset.i)].k.some(k => on.has(k));
    li.hidden = !hit;
    if (hit) n++;
  });
  $('count').textContent = on.size ? `${n} von ${skills.length} Erfahrungen passen zu Ihrer Auswahl` : `Alle ${skills.length} Erfahrungen`;
  $('reset').hidden = !on.size;
}
$('chips').addEventListener('click', e => {
  const b = e.target.closest('button');
  if (!b) return;
  const k = b.dataset.k;
  on.has(k) ? on.delete(k) : on.add(k);
  b.setAttribute('aria-pressed', String(on.has(k)));
  filt();
});
$('reset').addEventListener('click', () => {
  on.clear();
  $('chips').querySelectorAll('button').forEach(b => b.setAttribute('aria-pressed','false'));
  $('chips').querySelector('button').focus();
  filt();
});
filt();
$('day').innerHTML = day.map(([t,s]) => `<li><b>${esc(t)}</b><span>${esc(s)}</span></li>`).join('');
$('cv').innerHTML = cv.map(([y,t,o,f,u,k]) => `<li class="${k ? 'k' : ''}"><div class="y">${esc(y)}</div><b>${esc(t)}</b><span>${esc(o)}</span></li>`).join('');
