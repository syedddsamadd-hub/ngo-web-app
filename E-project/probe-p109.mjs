const base = 'http://127.0.0.1:9222';
const app = 'http://localhost:5207';
const list = await (await fetch(`${base}/json/list`)).json();
const page = list.find(t => t.type === 'page');
const ws = new WebSocket(page.webSocketDebuggerUrl);
let id = 0; const pending = new Map();
ws.onmessage = e => { const m = JSON.parse(e.data); if (m.id && pending.has(m.id)) { pending.get(m.id)(m); pending.delete(m.id); } };
const send = (method, params = {}) => new Promise(r => { const i = ++id; pending.set(i, r); ws.send(JSON.stringify({ id: i, method, params })); });
await new Promise(r => ws.onopen = r);
await send('Runtime.enable');
await send('Page.enable');
const sleep = ms => new Promise(r => setTimeout(r, ms));
const ev = async expression => {
  const r = await send('Runtime.evaluate', { expression, returnByValue: true, awaitPromise: true });
  if (r.result.exceptionDetails) throw new Error(JSON.stringify(r.result.exceptionDetails));
  return r.result.result.value;
};
const nav = async u => { const done = new Promise(res => { const h = m => { if (m.method === 'Page.loadEventFired') res(); }; ws.addEventListener('message', e => { const m = JSON.parse(e.data); if (m.method === 'Page.loadEventFired') res(); }); }); await send('Page.navigate', { url: u }); await done; await sleep(600); };

await send('Emulation.setDeviceMetricsOverride', { width: 375, height: 820, deviceScaleFactor: 1, mobile: true });
await nav(app + '/Admin/DevAdminProbe');

console.log('--- sticky action bar, mid-scroll ---');
console.log(await ev(`(async () => {
  const sleep = ms => new Promise(r => setTimeout(r, ms));
  const bar = document.querySelector('.ga-admin-actionbar');
  const form = document.querySelector('.ga-admin-form');
  const out = {};
  out.docHeight = document.body.scrollHeight;
  out.barTop = Math.round(bar.getBoundingClientRect().top);
  out.formTop = Math.round(form.getBoundingClientRect().top);
  out.viewport = window.innerHeight;
  window.scrollTo(0, out.formTop - 50);
  await sleep(100);
  out.scrollYMid = window.scrollY;
  out.barBottomMid = Math.round(bar.getBoundingClientRect().bottom);
  window.scrollTo(0, document.body.scrollHeight);
  await sleep(100);
  out.scrollYEnd = window.scrollY;
  out.maxScroll = document.documentElement.scrollHeight - window.innerHeight;
  out.barBottomEnd = Math.round(bar.getBoundingClientRect().bottom);
  out.containingBlocks = (() => { const names = []; let el = bar.parentElement; while (el) { const s = getComputedStyle(el); if (s.overflow !== 'visible' || s.transform !== 'none' || s.filter !== 'none') names.push(el.className + ':' + s.overflow + '/' + s.transform); el = el.parentElement; } return names; })();
  window.scrollTo(0, 0);
  return out;
})()`));

console.log('--- drawer transform after the transition ---');
console.log(await ev(`(async () => {
  const sleep = ms => new Promise(r => setTimeout(r, ms));
  const drawer = document.querySelector('.ga-admin-sidebar');
  const burger = document.querySelector('[data-ga-admin-toggle]');
  burger.click();
  const immediate = getComputedStyle(drawer).transform;
  await sleep(500);
  const settled = getComputedStyle(drawer).transform;
  drawer.querySelector('a').click();
  return { immediate, settled, openAfter: drawer.classList.contains('is-open') };
})()`));

console.log('--- action bar and content geometry at 375 ---');
console.log(await ev(`(() => {
  const bar = document.querySelector('.ga-admin-actionbar');
  const content = document.querySelector('.ga-admin-content');
  const cs = getComputedStyle(content);
  return { barLeft: Math.round(bar.getBoundingClientRect().left), barRight: Math.round(bar.getBoundingClientRect().right),
    contentLeft: Math.round(content.getBoundingClientRect().left), contentRight: Math.round(content.getBoundingClientRect().right),
    padLeft: cs.paddingLeft, padRight: cs.paddingRight,
    buttons: [...bar.querySelectorAll('.ga-btn')].map(b => Math.round(b.getBoundingClientRect().width)) };
})()`));
