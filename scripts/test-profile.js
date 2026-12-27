/* Lightweight regression checks for the profile's interactions.
 * Run: node scripts/test-profile.js (no dependencies).
 * This deliberately checks the logic, not the browser layout.
 */
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const root = path.resolve(__dirname, '..', 'profilseite');
const script = fs.readFileSync(path.join(root, 'profile.js'), 'utf8');
const markup = fs.readFileSync(path.join(root, 'index.html'), 'utf8');

class El {
  constructor(dataset = {}) {
    this.dataset = dataset;
    this.attrs = {};
    this.handlers = {};
    this.children = [];
    this.style = {};
    this.hidden = false;
    this.textContent = '';
    this.clientWidth = 350;
    this.src = 'beipackzettel.html';
  }
  set innerHTML(value) {
    this.html = value;
    this.children = [...value.matchAll(/data-(k|i)="([^"]+)"/g)].map(m => new El({[m[1]]:m[2]}));
  }
  get innerHTML() { return this.html || ''; }
  querySelectorAll() { return this.children; }
  querySelector() { return this.children[0]; }
  setAttribute(name, val) { this.attrs[name] = val; }
  addEventListener(name, fn) { this.handlers[name] = fn; }
  closest() { return this; }
  focus() {}
}
const elements = Object.fromEntries([...markup.matchAll(/\bid="([^"]+)"/g)].map(m => [m[1],new El()]));
elements.tabs.children = ['beipackzettel','typenschild','angebot'].map(id => new El({id}));
const location = {hash:'#angebot'};
const history = {replaceState(_a,_b,hash){location.hash=hash;}};
const window = { addEventListener(){} };
vm.runInNewContext(script,{document:{getElementById:id=>elements[id]},window,location,history});
assert.equal(elements['doc-title'].textContent,'Das Angebot');
assert.equal(elements.download.href,'../pdf/Angebot_Sascha_Brune.pdf');
assert.equal(elements['skills'].children.length,13);
assert.equal(elements['pts'].innerHTML.match(/<article/g).length,8);
assert.equal(elements['quotes'].innerHTML.match(/<figure/g).length,7);
assert.equal(elements['day'].innerHTML.match(/<li>/g).length,6);
assert.equal(elements['cv'].innerHTML.match(/<li/g).length,9);
for(const [id,title,pdf] of [['beipackzettel','Der Beipackzettel','Beipackzettel'],['typenschild','Das Typenschild','Typenschild'],['angebot','Das Angebot','Angebot']]){
  elements.tabs.handlers.click({target:elements.tabs.children.find(x=>x.dataset.id===id)});
  assert.equal(elements.doc.src,id+'.html');
  assert.equal(elements['doc-title'].textContent,title);
  assert.equal(elements.open.href,id+'.html');
  assert.equal(elements.download.href,'../pdf/'+pdf+'_Sascha_Brune.pdf');
  assert.equal(location.hash,'#'+id);
  assert.equal(elements.tabs.children.filter(x=>x.attrs['aria-pressed']==='true').length,1);
}
elements.chips.handlers.click({target:elements.chips.children.find(x=>x.dataset.k==='ki')});
assert.equal(elements.skills.children.filter(x=>!x.hidden).length,2);
elements.chips.handlers.click({target:elements.chips.children.find(x=>x.dataset.k==='erp')});
assert.equal(elements.skills.children.filter(x=>!x.hidden).length,6);
elements.reset.handlers.click();
assert.equal(elements.skills.children.filter(x=>!x.hidden).length,13);
assert.equal(elements.reset.hidden,true);
console.log('Profil: Branchenwahl, Direktlink, Dokumentlinks, Filter, Reset und Inhalte erfolgreich geprüft.');
