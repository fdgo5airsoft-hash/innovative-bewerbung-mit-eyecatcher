// Erzeugt die drei A4-Blätter als PDF aus den HTML-Dateien in profilseite/.
// Aufruf aus dem Repository-Ordner: node scripts/render-pdfs.js  (braucht Playwright mit Chromium)
const path = require('path');
const { chromium } = require('playwright');
const root = path.resolve(__dirname, '..');
const sheets = [['beipackzettel', 'Beipackzettel'], ['typenschild', 'Typenschild'], ['angebot', 'Angebot']];
(async () => {
  const browser = await chromium.launch();
  const page = await browser.newPage({ viewport: { width: 900, height: 1200 } });
  for (const [file, name] of sheets) {
    await page.goto('file://' + path.join(root, 'profilseite', file + '.html'));
    await page.evaluate(() => document.fonts.ready);
    const h = await page.$eval('.sheet', e => e.scrollHeight);
    if (h > 1125) console.warn(`${file}: ${h}px hoch, passt evtl. nicht auf eine A4-Seite (1123px)`);
    await page.emulateMedia({ media: 'print' });
    await page.pdf({ path: path.join(root, 'pdf', `${name}_Sascha_Brune.pdf`), format: 'A4', printBackground: true, preferCSSPageSize: true });
    await page.emulateMedia({ media: 'screen' });
    console.log('pdf/' + name + '_Sascha_Brune.pdf');
  }
  await browser.close();
})();
