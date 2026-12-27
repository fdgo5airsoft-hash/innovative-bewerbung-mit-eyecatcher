'use strict';
const docs = {
  angebot: { title: 'Angebot: Praxis und KI für Ihr Team', industry: 'Software & IT', pdf: 'Angebot' },
  typenschild: { title: 'Technisches Datenblatt: Praxis trifft KI', industry: 'Industrie & Mittelstand', pdf: 'Typenschild' },
  beipackzettel: { title: 'Gebrauchsinformation: Sascha Brune', industry: 'Pharma & Gesundheit', pdf: 'Beipackzettel' }
};
const $ = id => document.getElementById(id);
const tabs = Array.from($('tabs').querySelectorAll('[role=tab]'));
const frame = $('doc'), paper = $('paper');
const fit = () => { frame.style.transform = 'scale(' + paper.clientWidth / 794 + ')'; };
if ('ResizeObserver' in window) new ResizeObserver(fit).observe(paper);
window.addEventListener('resize', fit);
fit();
function pick(id, writeHash = true) {
  if (!Object.hasOwn(docs, id)) id = 'angebot';
  for (const tab of tabs) {
    const active = tab.dataset.id === id;
    tab.setAttribute('aria-selected', String(active));
    tab.tabIndex = active ? 0 : -1;
  }
  $('document-panel').setAttribute('aria-labelledby', 'tab-' + id);
  const file = id + '.html';
  if (frame.getAttribute('src') !== file) frame.src = file;
  $('open').href = file;
  $('download').href = '../pdf/' + docs[id].pdf + '_Sascha_Brune.pdf';
  $('doc-name').textContent = docs[id].title;
  $('doc-info').textContent = docs[id].industry + ' · 1 Seite (A4)';
  if (writeHash && location.hash !== '#' + id) {
    try { history.replaceState(null, '', '#' + id); } catch { /* local file environments may restrict history */ }
  }
}
function restoreFromHash() {
  const id = location.hash.slice(1);
  if (Object.hasOwn(docs, id)) pick(id, false);
}
tabs.forEach((tab, i) => {
  tab.addEventListener('click', () => pick(tab.dataset.id));
  tab.addEventListener('keydown', event => {
    const next = { ArrowRight: (i+1)%tabs.length, ArrowLeft: (i+tabs.length-1)%tabs.length, Home: 0, End: tabs.length-1 }[event.key];
    if (next === undefined) return;
    event.preventDefault();
    pick(tabs[next].dataset.id);
    tabs[next].focus();
  });
});
window.addEventListener('hashchange', restoreFromHash);
restoreFromHash();
const chips = [...$('chips').querySelectorAll('button')];
const skills = [...$('skills').querySelectorAll('li')];
function filter() {
  const active = chips.filter(chip => chip.getAttribute('aria-pressed') === 'true').map(chip => chip.dataset.k);
  let count = 0;
  skills.forEach(item => {
    item.hidden = active.length > 0 && !active.some(key => item.dataset.keys.split(' ').includes(key));
    if (!item.hidden) count++;
  });
  $('count').textContent = active.length ? count + ' von ' + skills.length + ' Erfahrungen' : 'Alle ' + skills.length + ' Erfahrungen';
  $('reset').hidden = !active.length;
}
chips.forEach(chip => chip.addEventListener('click', () => {
  chip.setAttribute('aria-pressed', String(chip.getAttribute('aria-pressed') !== 'true'));
  filter();
}));
$('reset').addEventListener('click', () => {
  chips.forEach(chip => chip.setAttribute('aria-pressed', 'false'));
  filter();
  chips[0].focus();
});
