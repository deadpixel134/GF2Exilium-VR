// Render the accompanying controller-data.json to HTML, then capture at 1760 × 1120.
// The source drawing is the original Meta Quest 3 Touch Plus hardware illustration.
import { readFile, mkdir, writeFile } from 'node:fs/promises';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
const out = process.argv[2] || join(here, 'rendered-html');
const pages = JSON.parse(await readFile(process.argv[3] || join(here,'controller-data.json'), 'utf8'));
const art = (await readFile(process.argv[4] || join(here,'meta-quest3-touch-plus.png'))).toString('base64');
const esc = s => s.replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;');
await mkdir(out, {recursive:true});

function hand(side, name, cards) {
  const tiles = cards.map(([key,...lines]) => `<section><h3>${esc(key)}</h3>${lines.map(line=>`<p>${esc(line)}</p>`).join('')}</section>`).join('');
  return `<article class="${side}"><h2><b>${side}</b> ${esc(name)}</h2>${tiles}</article>`;
}
for (const [name, p] of Object.entries(pages)) {
  const html = `<!doctype html><html lang="${p.lang}"><meta charset="utf-8">
  <title>${esc(p.name)} · ${esc(p.title)}</title><style>
  *{box-sizing:border-box;margin:0}body{width:1760px;height:1120px;background:#f4f7fb;color:#142d44;
  font:26px/1.35 "Segoe UI","Malgun Gothic","Yu Gothic","Microsoft YaHei",sans-serif}
  header{display:flex;align-items:center;justify-content:space-between;background:#102c43;color:#fff;padding:0 48px;height:138px}
  h1{font-size:44px;line-height:1.4;letter-spacing:-.6px}h1 span{font-weight:500;color:#c7ebf5}header p{font-size:25px;color:#dfecf5;margin-top:10px}
  header strong{font-size:24px;white-space:nowrap;letter-spacing:1px;color:#baddf2}
  main{position:relative;display:grid;grid-template-columns:458px 1fr 458px;gap:18px;padding:22px 40px 16px}
  .L{--ink:#006687;--edge:#0086ac}.R{--ink:#964004;--edge:#d47119}
  h2{display:flex;align-items:center;gap:14px;color:var(--ink);font-size:32px;height:56px}
  h2 b{display:grid;place-items:center;background:var(--ink);color:white;width:46px;height:46px;border-radius:50%;font-size:26px}
  .R h2{flex-direction:row-reverse}
  section{display:flex;flex-direction:column;justify-content:center;min-height:0;height:168px;margin-top:14px;border:1px solid #d5dfea;
  border-radius:14px;background:white;border-left:7px solid var(--edge);padding:12px 19px}
  h3{font-size:28px;line-height:1.25;font-weight:700;color:var(--ink);margin-bottom:8px}
  section p{font-size:25px;line-height:1.32}section p+p{margin-top:3px}
  [lang=ko] section{word-break:keep-all}figure{position:relative;display:flex;flex-direction:column;align-items:center;justify-content:center}
  img{display:block;width:100%;max-height:630px;object-fit:contain;mix-blend-mode:multiply}
  figcaption{display:flex;justify-content:space-between;width:88%;font-weight:700;font-size:25px;margin-bottom:16px}
  figcaption span{color:#006687}figcaption span+span{color:#964004}
  footer{margin:0 42px;padding:15px 5px 0;border-top:2px solid #cbd9e5;color:#263f56;line-height:1.42;font-size:25px}
  small{display:block;margin-top:8px;color:#52677b;font-size:19px;letter-spacing:.25px}
  </style><body><header><div><h1>${esc(p.name)} <span> / ${esc(p.title)}</span></h1><p>${esc(p.sub)}</p></div><strong>Meta Quest 3 · Touch Plus</strong></header>
  <main>${hand('L', p.left, p.L)}<figure><figcaption><span>X &nbsp; Y</span><span>A &nbsp; B</span></figcaption><img alt="Touch Plus" src="data:image/png;base64,${art}"></figure>${hand('R',p.right,p.R)}</main>
  <footer>${p.tips.map(line=>`<p>${esc(line)}</p>`).join('')}<small>Meta Quest Hardware Art 1.8 &nbsp;·&nbsp; developers.meta.com/vr/downloads/package/oculus-controller-art/</small></footer></body></html>`;
  await writeFile(join(out, name+'.html'),html,'utf8');
}
