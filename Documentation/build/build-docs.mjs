// Builds the Nextudy PDF deliverables from the Markdown sources.
//
//   cd Documentation/build && npm install && npm run build
//
// Input : Documentation/source/<Name>.md   (editable sources; images in Documentation/images)
// Output: Documentation/<Name>.pdf
//
// Pipeline: Markdown (marked) -> HTML with numbered headings, numbered figures and Mermaid diagrams
// -> Google Chrome (playwright-core, channel "chrome") -> PDF. The table of contents gets real page
// numbers in a second pass: pass 1 prints invisible markers, pdfjs finds the page of each marker.
// The cover page is printed separately (no header/footer) and merged in front with pdf-lib.
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { chromium } from 'playwright-core';
import { Marked } from 'marked';
import { PDFDocument } from 'pdf-lib';
import * as pdfjs from 'pdfjs-dist/legacy/build/pdf.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const docsDir = path.resolve(here, '..');
const sourceDir = path.join(docsDir, 'source');
const mermaidJs = path.join(here, 'node_modules/mermaid/dist/mermaid.min.js');
const workDir = fs.mkdtempSync(path.join(os.tmpdir(), 'nextudy-docs-'));

const DOCS = process.argv.length > 2 ? process.argv.slice(2) : ['Project_Report', 'User_Manual', 'Developer_Guide'];

function parseFrontMatter(md) {
  const m = md.match(/^---\n([\s\S]*?)\n---\n/);
  if (!m) throw new Error('Missing front matter');
  const meta = { cover: [] };
  let key = null;
  for (const line of m[1].split('\n')) {
    const item = line.match(/^\s+-\s+(.*)$/);
    if (item && key) { meta[key].push(item[1].replace(/^"(.*)"$/, '$1')); continue; }
    const kv = line.match(/^(\w+):\s*(.*)$/);
    if (kv) { key = kv[1]; meta[key] = kv[2] === '' ? [] : kv[2]; }
  }
  return { meta, body: md.slice(m[0].length) };
}

const esc = s => s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
const slug = s => s.toLowerCase().replace(/<[^>]+>/g, '').replace(/&[a-z]+;/g, '').replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '');

function render(body) {
  const toc = [];
  let h2 = 0, h3 = 0, fig = 0;
  const marked = new Marked({ gfm: true });
  marked.use({
    renderer: {
      heading({ tokens, depth }) {
        const text = this.parser.parseInline(tokens);
        if (depth > 3) return `<h${depth}>${text}</h${depth}>\n`;
        let num;
        if (depth === 2) { h2++; h3 = 0; num = `${h2}.`; } else { h3++; num = `${h2}.${h3}`; }
        const id = `s-${num.replace(/\.$/, '').replace(/\./g, '-')}-${slug(text)}`.slice(0, 80);
        const marker = `@@M${toc.length}@@`;
        toc.push({ depth, num, text, id, marker });
        return `<h${depth} id="${id}"><span class="num">${num}</span> ${text}<span class="pm">${marker}</span></h${depth}>\n`;
      },
      code({ text, lang }) {
        if (lang === 'mermaid') {
          const cap = text.match(/^%%\s*caption:\s*(.*)$/m);
          fig++;
          return `<figure class="diagram"><pre class="mermaid">${esc(text.replace(/^%%.*$/gm, '').trim())}</pre>` +
            (cap ? `<figcaption>Figure ${fig}. ${esc(cap[1])}</figcaption>` : '') + `</figure>\n`;
        }
        return `<pre class="code"><code>${esc(text)}</code></pre>\n`;
      },
      image({ href, text }) {
        fig++;
        return `<figure><img src="${href}" alt="${esc(text)}"><figcaption>Figure ${fig}. ${esc(text)}</figcaption></figure>`;
      }
    }
  });
  const html = marked.parse(body);
  return { html, toc };
}

const CSS = `
  @page { size: Letter; }
  html { -webkit-print-color-adjust: exact; print-color-adjust: exact; }
  body { font-family: "Times New Roman", Times, serif; font-size: 11.5pt; line-height: 1.45; color: #000; background: #fff; margin: 0; }
  h1, h2, h3, h4, .cover, th, figcaption, .toc { font-family: Arial, Helvetica, sans-serif; }
  h2 { font-size: 16pt; margin: 26pt 0 8pt; padding-bottom: 3pt; border-bottom: 1px solid #000; break-after: avoid; }
  h3 { font-size: 12.5pt; margin: 16pt 0 6pt; break-after: avoid; }
  h4 { font-size: 11.5pt; margin: 12pt 0 4pt; break-after: avoid; }
  h2 .num, h3 .num { margin-right: 6pt; }
  .pm { font-size: 1px; color: #fff; }
  p { margin: 0 0 7pt; text-align: left; }
  ul, ol { margin: 0 0 8pt; padding-left: 20pt; }
  li { margin-bottom: 2pt; }
  a { color: #000; text-decoration: none; }
  code { font-family: Menlo, Consolas, "Courier New", monospace; font-size: 9pt; }
  pre.code { font-size: 8.6pt; line-height: 1.35; background: #f4f4f4; border: 1px solid #bbb; padding: 6pt 8pt; white-space: pre-wrap; word-break: break-word; margin: 0 0 9pt; }
  pre.code code { font-size: inherit; }
  table { border-collapse: collapse; width: 100%; margin: 4pt 0 11pt; font-size: 9.8pt; line-height: 1.3; }
  thead { display: table-header-group; }
  tr { break-inside: avoid; }
  th, td { border: 1px solid #555; padding: 3.5pt 5pt; vertical-align: top; text-align: left; }
  th { background: #e9e9e9; font-size: 9.4pt; }
  td code { font-size: 8.6pt; word-break: break-word; }
  blockquote { margin: 0 0 9pt; padding: 4pt 10pt; border-left: 3px solid #555; background: #f6f6f6; }
  blockquote p { margin: 0; }
  figure { margin: 8pt 0 13pt; text-align: center; break-inside: avoid; }
  figure img { max-width: 100%; max-height: 6.2in; border: 1px solid #888; }
  figure.diagram svg { max-height: 8in; height: auto; }
  figcaption { font-size: 9.5pt; font-style: italic; margin-top: 4pt; }
  pre.mermaid { background: none; border: 0; margin: 0; font-size: 10pt; }
  hr { border: 0; border-top: 1px solid #999; margin: 12pt 0; }
  .toc h2 { border: 0; margin-top: 0; }
  .toc ol { list-style: none; padding: 0; margin: 0; }
  .toc li { display: flex; align-items: baseline; font-size: 10.5pt; margin: 0 0 3pt; }
  .toc li.d3 { padding-left: 22pt; font-size: 10pt; }
  .toc li.d2 { font-weight: bold; margin-top: 5pt; }
  .toc .t { flex: 0 1 auto; }
  .toc .dots { flex: 1 1 auto; border-bottom: 1px dotted #000; margin: 0 4pt; transform: translateY(-3pt); }
  .toc .p { flex: 0 0 auto; min-width: 16pt; text-align: right; }
  .toc { break-after: page; }
  .cover { box-sizing: border-box; height: 8.9in; overflow: hidden; display: flex; flex-direction: column; justify-content: space-between; text-align: center; padding-top: 0.4in; }
  .cover .inst { font-size: 13pt; line-height: 1.6; }
  .cover h1 { font-size: 30pt; margin: 0 0 10pt; letter-spacing: 0.5pt; }
  .cover .sub { font-size: 16pt; margin-bottom: 26pt; }
  .cover .meta { font-size: 11.5pt; line-height: 1.75; }
  .cover .note { font-size: 9.5pt; color: #333; }
  .placeholder { font-weight: bold; }
`;

function page(inner, title) {
  return `<!DOCTYPE html><html lang="en"><head><meta charset="utf-8"><title>${esc(title)}</title><style>${CSS}</style></head><body>${inner}</body></html>`;
}

function coverHtml(meta) {
  const lines = meta.cover.map(l => `<div>${l}</div>`).join('');
  return `<section class="cover">
    <div class="inst">${(meta.institution || []).map(l => `<div>${l}</div>`).join('')}</div>
    <div><h1>${meta.title}</h1><div class="sub">${meta.subtitle || ''}</div><div class="meta">${lines}</div></div>
    <div class="note">${meta.note || ''}</div>
  </section>`;
}

function tocHtml(toc, pages) {
  const items = toc.map((t, i) => `<li class="d${t.depth}"><span class="t">${t.num} ${t.text.replace(/<a [^>]*>|<\/a>/g, '')}</span><span class="dots"></span><span class="p">${pages ? pages[i] ?? '' : '00'}</span></li>`).join('');
  return `<nav class="toc"><h2>Table of Contents</h2><ol>${items}</ol></nav>`;
}

async function markerPages(pdfBuffer, count) {
  const doc = await pdfjs.getDocument({ data: new Uint8Array(pdfBuffer), useSystemFonts: true, verbosity: 0 }).promise;
  const found = new Array(count);
  for (let p = 1; p <= doc.numPages; p++) {
    const content = await (await doc.getPage(p)).getTextContent();
    const text = content.items.map(i => i.str).join('');
    for (const m of text.matchAll(/@@M(\d+)@@/g)) { const k = +m[1]; if (found[k] === undefined) found[k] = p; }
  }
  return found;
}

async function printPdf(browser, html, name, { header }) {
  const file = path.join(workDir, `${name}.html`);
  // <base> makes ../images/... resolve relative to Documentation/source, like on GitHub.
  fs.writeFileSync(file, html.replace('<head>', `<head><base href="${pathToFileURL(sourceDir).href}/">`));
  const pg = await browser.newPage();
  await pg.goto(pathToFileURL(file).href, { waitUntil: 'load' });
  if (await pg.locator('pre.mermaid').count()) {
    await pg.addScriptTag({ path: mermaidJs });
    await pg.evaluate(async () => {
      // eslint-disable-next-line no-undef
      mermaid.initialize({ startOnLoad: false, theme: 'neutral', fontFamily: 'Arial, Helvetica, sans-serif', er: { useMaxWidth: true }, flowchart: { useMaxWidth: true } });
      const errors = [];
      for (const el of document.querySelectorAll('pre.mermaid')) {
        // eslint-disable-next-line no-undef
        try { await mermaid.run({ nodes: [el] }); } catch (e) { errors.push((e && (e.message || e.str)) + ' :: ' + el.textContent.slice(0, 80)); }
      }
      // Print diagrams at ~70% of Mermaid's natural size (16px text -> ~11pt), never wider than the text column.
      document.querySelectorAll('figure.diagram svg').forEach(svg => {
        const vb = svg.viewBox.baseVal;
        if (!vb || !vb.width) return;
        svg.removeAttribute('width'); svg.removeAttribute('height');
        svg.style.maxWidth = '100%';
        svg.style.width = Math.min(vb.width * 0.7, 634) + 'px';
        svg.style.height = 'auto';
      });
      return errors;
    }).then(errors => { if (errors.length) throw new Error(`${name}: Mermaid errors:\n` + errors.join('\n')); });
  }
  await pg.evaluate(() => Promise.all([...document.images].map(i => i.complete ? 0 : new Promise(r => { i.onload = i.onerror = r; }))));
  const broken = await pg.evaluate(() => [...document.images].filter(i => !i.naturalWidth).map(i => i.getAttribute('src')));
  if (broken.length) throw new Error(`${name}: missing images: ${broken.join(', ')}`);
  const pdf = await pg.pdf({
    format: 'Letter',
    margin: header ? { top: '0.95in', bottom: '0.9in', left: '0.95in', right: '0.95in' } : { top: '0.9in', bottom: '0.9in', left: '0.95in', right: '0.95in' },
    displayHeaderFooter: !!header,
    headerTemplate: header ? `<div style="font-family:Arial,sans-serif;font-size:8pt;width:100%;padding:0 0.95in;display:flex;justify-content:space-between;color:#000"><span>${esc(header)}</span><span>Nextudy</span></div>` : '<span></span>',
    footerTemplate: header ? `<div style="font-family:Arial,sans-serif;font-size:8.5pt;width:100%;text-align:center;color:#000">Page <span class="pageNumber"></span> of <span class="totalPages"></span></div>` : '<span></span>',
    printBackground: true
  });
  await pg.close();
  return pdf;
}

const browser = await chromium.launch({ channel: process.env.CHROME_CHANNEL || 'chrome', headless: true });
try {
  for (const name of DOCS) {
    const { meta, body } = parseFrontMatter(fs.readFileSync(path.join(sourceDir, `${name}.md`), 'utf8'));
    const { html, toc } = render(body);
    const header = meta.header || meta.title;

    const pass1 = await printPdf(browser, page(tocHtml(toc, null) + html, meta.title), name + '-1', { header });
    const pages = await markerPages(pass1, toc.length);
    const missing = toc.filter((_, i) => pages[i] === undefined).map(t => t.num);
    if (missing.length) console.warn(`  ! ${name}: no page found for sections ${missing.join(', ')}`);
    const bodyPdf = await printPdf(browser, page(tocHtml(toc, pages) + html, meta.title), name + '-2', { header });
    const coverPdf = await printPdf(browser, page(coverHtml(meta), meta.title), name + '-cover', { header: null });

    const out = await PDFDocument.create();
    for (const src of [coverPdf, bodyPdf]) {
      const doc = await PDFDocument.load(src);
      (await out.copyPages(doc, doc.getPageIndices())).forEach(p => out.addPage(p));
    }
    out.setTitle(meta.title.replace(/<[^>]+>/g, ''));
    out.setAuthor('Nextudy project team');
    out.setSubject(meta.subtitle || '');
    out.setCreator('Documentation/build/build-docs.mjs');
    out.setProducer('Google Chrome + pdf-lib');
    const target = path.join(docsDir, `${name}.pdf`);
    fs.writeFileSync(target, await out.save());
    console.log(`✔ ${path.relative(process.cwd(), target)}  (${out.getPageCount()} pages, ${toc.length} numbered sections)`);
  }
} finally {
  await browser.close();
  fs.rmSync(workDir, { recursive: true, force: true });
}
