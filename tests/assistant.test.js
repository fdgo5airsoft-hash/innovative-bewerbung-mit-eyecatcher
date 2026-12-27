'use strict';
const test = require('node:test');
const assert = require('node:assert/strict');
const { analyze, buildDraft } = require('../agent/assistant.js');
test('IT-Stelle erkennt plausible Belege und schlägt Angebot vor', () => {
  const r = analyze('Customer Success Manager', 'Softwareanbieter, ERP, CRM, Schulung, KI');
  assert.equal(r.sheet, 'angebot');
  assert.ok(r.matches.some(x => x.title === 'KI-Kompetenz'));
  assert.ok(r.matches.some(x => x.title === 'ERP und CRM'));
  assert.ok(r.matches.some(x => x.title === 'Schulung und Onboarding'));
});
test('Pharma und Industrie erhalten passende Vorlagen', () => {
  assert.equal(analyze('Pharma Außendienst', 'Apotheke und Medizin').sheet, 'beipackzettel');
  assert.equal(analyze('Maschinenbau', 'Fertigung und Industrie').sheet, 'typenschild');
});
test('Unklare oder gemischte Branchen erzwingen keine Entscheidung', () => {
  assert.equal(analyze('Mitarbeiter', 'unbekannt').sheet, null);
  assert.equal(analyze('IT', 'Software Pharma').sheet, null);
  assert.equal(analyze('Mitarbeiter', 'unbekannt').matches.length, 0);
});
test('Manuelle Wahl und kein Eyecatcher werden respektiert', () => {
  assert.equal(analyze('Maschinenbau', 'Industrie', 'angebot').sheet, 'angebot');
  assert.equal(analyze('Maschinenbau', 'Industrie', 'none').sheet, null);
});
test('Entwurf übernimmt nur vorhandene Fakten und Eingaben', () => {
  const r = analyze('Customer Success', 'Software und Schulung');
  const draft = buildDraft('Customer Success', 'Beispielfirma', r.matches);
  assert.equal(draft.subject, 'Bewerbung als Customer Success');
  assert.ok(draft.text.includes('Beispielfirma'));
  assert.ok(draft.text.includes('Pharma-Außendienst'));
  assert.ok(!draft.text.includes('SAP'));
  assert.ok(!draft.text.includes('€'));
  assert.ok(draft.text.endsWith('Sascha Brune'));
});
