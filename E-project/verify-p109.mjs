// Temporary P1-09 verification script (removed after the checks).
// Verifies the Admin layout isolation, the admin.css page patterns, and the mobile drawer.
const base = 'http://127.0.0.1:9222';
const app = 'http://localhost:5207';
const results = [];
const ok = (name, pass, detail = '') => results.push({ pass: !!pass, name, detail: String(detail) });

async function target() {
  for (let i = 0; i < 60; i++) {
    try {
      const list = await (await fetch(`${base}/json/list`)).json();
      const page = list.find(t => t.type === 'page');
      if (page && page.webSocketDebuggerUrl) return page.webSocketDebuggerUrl;
    } catch { }
    await new Promise(r => setTimeout(r, 500));
  }
  throw new Error('no devtools page target');
}

class Cdp {
  constructor(ws) {
    this.ws = ws; this.id = 0; this.pending = new Map(); this.handlers = new Map();
    ws.addEventListener('message', e => {
      const m = JSON.parse(e.data);
      if (m.id && this.pending.has(m.id)) {
        const { resolve, reject } = this.pending.get(m.id);
        this.pending.delete(m.id);
        m.error ? reject(new Error(JSON.stringify(m.error))) : resolve(m.result);
      } else if (m.method) (this.handlers.get(m.method) || []).forEach(fn => fn(m.params));
    });
  }
  send(method, params = {}) {
    const id = ++this.id;
    this.ws.send(JSON.stringify({ id, method, params }));
    return new Promise((resolve, reject) => this.pending.set(id, { resolve, reject }));
  }
  once(method) {
    return new Promise(res => {
      const list = this.handlers.get(method) || [];
      const fn = p => { list.splice(list.indexOf(fn), 1); res(p); };
      list.push(fn); this.handlers.set(method, list);
    });
  }
  on(method, fn) {
    const list = this.handlers.get(method) || [];
    list.push(fn); this.handlers.set(method, list);
  }
}

const ws = new WebSocket(await target());
await new Promise((res, rej) => { ws.addEventListener('open', res); ws.addEventListener('error', rej); });
const cdp = new Cdp(ws);
await cdp.send('Page.enable');
await cdp.send('Runtime.enable');
await cdp.send('Log.enable');

const consoleErrors = [];
cdp.on('Runtime.consoleAPICalled', p => { if (p.type === 'error') consoleErrors.push(JSON.stringify(p.args)); });
cdp.on('Log.entryAdded', p => { if (p.entry.level === 'error') consoleErrors.push(p.entry.text + ' ' + (p.entry.url || '')); });
cdp.on('Runtime.exceptionThrown', p => consoleErrors.push('exception: ' + ((p.exceptionDetails && p.exceptionDetails.text) || '')));

const sleep = ms => new Promise(r => setTimeout(r, ms));

async function width(w, height = 820) {
  await cdp.send('Emulation.setDeviceMetricsOverride', { width: w, height, deviceScaleFactor: 1, mobile: w < 992 });
  await sleep(150);
}

async function navigate(u) {
  const done = cdp.once('Page.loadEventFired');
  await cdp.send('Page.navigate', { url: u });
  await done;
  await sleep(500);
}

async function js(expression) {
  const r = await cdp.send('Runtime.evaluate', { expression, returnByValue: true, awaitPromise: true });
  if (r.exceptionDetails) throw new Error(JSON.stringify(r.exceptionDetails));
  return r.result.value;
}

const HELPERS = [
  'const px = v => parseFloat(v) || 0;',
  'const cs = (el, p) => getComputedStyle(el).getPropertyValue(p);',
  'const lum = c => { c = c.map(v => v / 255).map(v => v <= 0.03928 ? v / 12.92 : Math.pow((v + 0.055) / 1.055, 2.4));',
  '  return 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]; };',
  'const rgb = s => (s.match(/[0-9.]+/g) || []).slice(0, 3).map(Number);',
  'const contrast = (a, b) => { const l1 = lum(rgb(a)), l2 = lum(rgb(b)); const hi = Math.max(l1, l2), lo = Math.min(l1, l2);',
  '  return (hi + 0.05) / (lo + 0.05); };',
  'const token = n => cs(document.documentElement, n).trim();',
  'const tokenRgb = n => { const d = document.createElement("div"); d.style.color = cs(document.documentElement, n).trim(); document.body.appendChild(d); const c = cs(d, "color"); d.remove(); return c; };'
].join('\n');

// --- A. chrome isolation and responsive shell at three widths -----------------
for (const w of [375, 768, 1280]) {
  await width(w);
  await navigate(app + '/Admin/DevAdminProbe');
  const r = await js(`(() => { ${HELPERS}
    const sidebar = document.querySelector('.ga-admin-sidebar');
    const burger = document.querySelector('[data-ga-admin-toggle]');
    const shell = document.querySelector('.ga-admin-shell');
    const content = document.querySelector('.ga-admin-content');
    return {
      overflow: document.documentElement.scrollWidth - window.innerWidth,
      publicNavbar: !!document.querySelector('.ga-header'),
      publicFooter: !!document.querySelector('.ga-footer'),
      adminSidebar: !!sidebar,
      adminFooter: !!document.querySelector('.ga-admin-footer'),
      sidebarPosition: cs(sidebar, 'position'),
      sidebarWidth: px(cs(sidebar, 'width')),
      sidebarBg: cs(sidebar, 'background-color'),
      tokenDark: tokenRgb('--color-surface-dark'),
      sidebarTransform: cs(sidebar, 'transform'),
      burgerDisplay: cs(burger, 'display'),
      scrimDisplay: cs(document.querySelector('.ga-admin-scrim'), 'display'),
      shellMargin: px(cs(shell, 'margin-left')),
      contentMax: px(cs(content, 'max-width')),
      contentPadLeft: px(cs(content, 'padding-left')),
      itemHeight: px(cs(document.querySelector('.ga-admin-sidebar__item'), 'min-height')),
      viewportHeight: window.innerHeight,
      skipClip: cs(document.querySelector('.ga-skip-link'), 'clip-path'),
      dirtyInline: document.querySelectorAll('[style]').length
    };
  })()`);
  const mobile = w < 992;
  ok('[' + w + '] no horizontal overflow', r.overflow <= 0, 'overflow=' + r.overflow);
  ok('[' + w + '] public navbar absent', !r.publicNavbar);
  ok('[' + w + '] public footer absent', !r.publicFooter);
  ok('[' + w + '] admin sidebar + footer present', r.adminSidebar && r.adminFooter);
  ok('[' + w + '] sidebar fixed on --color-surface-dark', r.sidebarPosition === 'fixed' && r.sidebarBg === r.tokenDark, r.sidebarPosition + ' ' + r.sidebarBg + ' vs ' + r.tokenDark);
  ok('[' + w + '] sidebar is 16rem', r.sidebarWidth === 256, r.sidebarWidth + 'px');
  ok('[' + w + '] item tap target >= 44px', r.itemHeight >= 44, r.itemHeight + 'px');
  ok('[' + w + '] no inline styles', r.dirtyInline === 0, String(r.dirtyInline));
  ok('[' + w + '] skip link clipped while idle', r.skipClip.indexOf('inset') >= 0, r.skipClip);
  if (mobile) {
    ok('[' + w + '] drawer is off-canvas', r.sidebarTransform.indexOf('-100') >= 0 || /matrix\(1, 0, 0, 1, -[0-9]/.test(r.sidebarTransform), r.sidebarTransform);
    ok('[' + w + '] burger visible below 992', r.burgerDisplay !== 'none', r.burgerDisplay);
    ok('[' + w + '] shell not offset', r.shellMargin === 0, r.shellMargin + 'px');
    ok('[' + w + '] content padding 16px below 768', r.contentPadLeft === (w < 768 ? 16 : 24), r.contentPadLeft + 'px');
  } else {
    ok('[' + w + '] sidebar on screen', r.sidebarTransform === 'none', r.sidebarTransform);
    ok('[' + w + '] burger hidden', r.burgerDisplay === 'none', r.burgerDisplay);
    ok('[' + w + '] shell offset by the sidebar', r.shellMargin === 256, r.shellMargin + 'px');
    ok('[' + w + '] scrim hidden', r.scrimDisplay === 'none', r.scrimDisplay);
  }
}

// --- A2. the shell fills the viewport on a short page ------------------------
for (const w of [375, 1280]) {
  await width(w);
  await navigate(app + '/Admin/NGOs');
  const f = await js(`(() => {
    const footer = document.querySelector('.ga-admin-footer');
    const shell = document.querySelector('.ga-admin-shell');
    return { bottom: Math.round(footer.getBoundingClientRect().bottom), viewport: window.innerHeight,
      shellHeight: Math.round(shell.getBoundingClientRect().height), docHeight: document.body.scrollHeight };
  })()`);
  ok('[' + w + '] shell fills the viewport and the footer closes it', Math.abs(f.bottom - f.viewport) <= 2 && f.shellHeight >= f.viewport - 1, JSON.stringify(f));
}

// --- B. drawer behaviour at 375px --------------------------------------------
await width(375);
await navigate(app + '/Admin/DevAdminProbe');
const drawer = await js(`(async () => { ${HELPERS}
  const drawer = document.querySelector('.ga-admin-sidebar');
  const burger = document.querySelector('[data-ga-admin-toggle]');
  const scrim = document.querySelector('.ga-admin-scrim');
  const out = {};
  const state = () => ({
    open: drawer.classList.contains('is-open'),
    expanded: burger.getAttribute('aria-expanded'),
    scrimShown: !scrim.hidden && cs(scrim, 'display') !== 'none',
    htmlClass: document.documentElement.classList.contains('ga-admin-drawer-open'),
    overflow: cs(document.documentElement, 'overflow'),
    transform: cs(drawer, 'transform'),
    focusInDrawer: drawer.contains(document.activeElement)
  });
  out.closed = state();
  burger.focus();
  burger.click();
  out.opened = state();
  out.scrimBg = cs(scrim, 'background-color');
  out.scrimToken = token('--color-overlay-soft');
  out.firstFocusable = document.activeElement.className || document.activeElement.tagName;
  await new Promise(r => setTimeout(r, 400));
  out.settledTransform = cs(drawer, 'transform');

  const focusables = [].slice.call(drawer.querySelectorAll('a[href], button:not([disabled])')).filter(el => el.offsetParent !== null);
  focusables[focusables.length - 1].focus();
  document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Tab', bubbles: true, cancelable: true }));
  out.wrapForward = document.activeElement === focusables[0];
  focusables[0].focus();
  document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Tab', shiftKey: true, bubbles: true, cancelable: true }));
  out.wrapBackward = document.activeElement === focusables[focusables.length - 1];

  document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape', bubbles: true, cancelable: true }));
  out.afterEsc = state();
  out.focusBackOnBurger = document.activeElement === burger;

  burger.click();
  out.reopened = state().open;
  scrim.dispatchEvent(new MouseEvent('click', { bubbles: true }));
  out.afterScrimTap = state();

  burger.click();
  const link = drawer.querySelector('a[href="/Admin/NGOs"]');
  link.addEventListener('click', e => e.preventDefault(), { capture: true, once: true });
  link.click();
  out.afterLinkTap = state();
  return out;
})()`);
ok('drawer closed initially', !drawer.closed.open && drawer.closed.expanded === 'false' && !drawer.closed.scrimShown);
ok('burger opens the drawer', drawer.opened.open && drawer.opened.expanded === 'true' && drawer.opened.scrimShown);
ok('drawer slides in', drawer.settledTransform === 'none', drawer.settledTransform);
ok('scrim uses --color-overlay-soft', drawer.scrimBg === drawer.scrimToken, drawer.scrimBg + ' vs ' + drawer.scrimToken);
ok('background scroll locked while open', drawer.opened.htmlClass && drawer.opened.overflow === 'hidden', drawer.opened.htmlClass + ' ' + drawer.opened.overflow);
ok('focus moves into the drawer', drawer.opened.focusInDrawer, drawer.firstFocusable);
ok('focus trapped: Tab wraps forward', drawer.wrapForward);
ok('focus trapped: Shift+Tab wraps backward', drawer.wrapBackward);
ok('Esc closes the drawer', !drawer.afterEsc.open && drawer.afterEsc.expanded === 'false' && !drawer.afterEsc.scrimShown);
ok('Esc returns focus to the trigger', drawer.focusBackOnBurger);
ok('outside tap closes the drawer', drawer.reopened && !drawer.afterScrimTap.open && !drawer.afterScrimTap.scrimShown);
ok('link tap closes the drawer', !drawer.afterLinkTap.open);

// --- C. table, form, and action bar at 375px ---------------------------------
const mobileTable = await js(`(() => { ${HELPERS}
  const table = document.querySelector('.ga-admin-table');
  const row = table.querySelector('tbody tr');
  const cell = row.querySelector('td');
  const head = table.querySelector('thead');
  const card = document.querySelector('.ga-admin-table-card');
  const bar = document.querySelector('.ga-admin-actionbar');
  const buttons = bar.querySelectorAll('.ga-btn');
  return {
    tableDisplay: cs(table, 'display'), rowDisplay: cs(row, 'display'), cellDisplay: cs(cell, 'display'),
    headDisplay: cs(head, 'display'), label: getComputedStyle(cell, '::before').content,
    cardBorder: cs(card, 'border-top-width'), rowBg: cs(row, 'background-color'), rowRadius: cs(row, 'border-radius'),
    barPosition: cs(bar, 'position'), barBottom: cs(bar, 'bottom'), barBg: cs(bar, 'background-color'),
    buttonWidths: [Math.round(buttons[0].getBoundingClientRect().width), Math.round(buttons[1].getBoundingClientRect().width)],
    barLeft: Math.round(bar.getBoundingClientRect().left),
    barRight: Math.round(bar.getBoundingClientRect().right),
    contentInnerLeft: Math.round(document.querySelector('.ga-admin-content').getBoundingClientRect().left + px(cs(document.querySelector('.ga-admin-content'), 'padding-left'))),
    contentInnerRight: Math.round(document.querySelector('.ga-admin-content').getBoundingClientRect().right - px(cs(document.querySelector('.ga-admin-content'), 'padding-right'))),
    formColumns: getComputedStyle(document.querySelector('.ga-admin-form-grid')).gridTemplateColumns,
    preview: Math.round(document.querySelector('.ga-admin-image-field__preview').getBoundingClientRect().width)
  };
})()`);
ok('[375] table becomes cards', mobileTable.tableDisplay === 'block' && mobileTable.rowDisplay === 'block' && mobileTable.cellDisplay === 'flex', mobileTable.tableDisplay + ' ' + mobileTable.cellDisplay);
ok('[375] header row hidden and cells labelled from data-label', mobileTable.headDisplay === 'none' && mobileTable.label.indexOf('Name') >= 0, mobileTable.label);
ok('[375] each row is a card', mobileTable.cardBorder === '0px' && mobileTable.rowBg !== 'rgba(0, 0, 0, 0)', mobileTable.cardBorder + ' ' + mobileTable.rowBg);
ok('[375] form is one column', mobileTable.formColumns.indexOf(' ') < 0, mobileTable.formColumns);
ok('[375] image preview at --size-avatar (64px)', mobileTable.preview === 64, mobileTable.preview + 'px');
ok('[375] action bar is sticky to the bottom', mobileTable.barPosition === 'sticky' && mobileTable.barBottom === '0px', mobileTable.barPosition + ' ' + mobileTable.barBottom);
ok('[375] action bar spans the content width', mobileTable.barLeft === mobileTable.contentInnerLeft && mobileTable.barRight === mobileTable.contentInnerRight, mobileTable.barLeft + '..' + mobileTable.barRight + ' vs ' + mobileTable.contentInnerLeft + '..' + mobileTable.contentInnerRight);
ok('[375] action bar buttons are equal and stretch', Math.abs(mobileTable.buttonWidths[0] - mobileTable.buttonWidths[1]) <= 1 && mobileTable.buttonWidths[0] > 100, JSON.stringify(mobileTable.buttonWidths));

const sticky = await js(`(async () => {
  const sleep = ms => new Promise(r => setTimeout(r, ms));
  const bar = document.querySelector('.ga-admin-actionbar');
  const form = document.querySelector('.ga-admin-form');
  const out = {};
  out.docHeight = document.body.scrollHeight;
  out.viewport = window.innerHeight;
  window.scrollTo(0, Math.round(form.getBoundingClientRect().top) + window.scrollY - 40);
  await sleep(120);
  out.scrollYMid = Math.round(window.scrollY);
  out.barBottomMid = Math.round(bar.getBoundingClientRect().bottom);
  window.scrollTo(0, document.body.scrollHeight);
  await sleep(120);
  out.scrollYEnd = Math.round(window.scrollY);
  out.barBottomEnd = Math.round(bar.getBoundingClientRect().bottom);
  window.scrollTo(0, 0);
  return out;
})()`);
ok('[375] action bar rides the viewport bottom mid-form', sticky.scrollYMid > 0 && Math.abs(sticky.barBottomMid - sticky.viewport) <= 2, JSON.stringify(sticky));
ok('[375] action bar is visible at the end of the page', sticky.scrollYEnd > 0 && Math.abs(sticky.barBottomEnd - sticky.viewport) <= 2, JSON.stringify(sticky));

// --- D. desktop checks at 1280px ---------------------------------------------
await width(1280);
await navigate(app + '/Admin/DevAdminProbe');
const desk = await js(`(() => { ${HELPERS}
  const table = document.querySelector('.ga-admin-table');
  const cell = table.querySelector('tbody td');
  const head = table.querySelector('thead th');
  const sidebar = document.querySelector('.ga-admin-sidebar');
  const content = document.querySelector('.ga-admin-content');
  const topbar = document.querySelector('.ga-admin-topbar');
  const brand = document.querySelector('.ga-admin-sidebar__brand');
  const demo = document.querySelector('a.ga-admin-sidebar__item');
  return {
    tableDisplay: cs(table, 'display'), cellDisplay: cs(cell, 'display'),
    headPosition: cs(head, 'position'), headBg: cs(head, 'background-color'), headToken: tokenRgb('--color-bg'),
    topbarHeight: Math.round(topbar.getBoundingClientRect().height),
    topbarBg: cs(topbar, 'background-color'), topbarToken: tokenRgb('--color-surface'),
    itemColor: cs(demo, 'color'), mutedToken: tokenRgb('--color-on-dark-muted'),
    contrastMuted: contrast(cs(demo, 'color'), cs(sidebar, 'background-color')),
    brandColor: cs(brand, 'color'), onDarkToken: tokenRgb('--color-on-dark'),
    contentMax: px(cs(content, 'max-width')), contentPad: px(cs(content, 'padding-left')),
    formColumns: getComputedStyle(document.querySelector('.ga-admin-form-grid')).gridTemplateColumns.split(' ').length,
    detailsOpen: document.querySelector('.ga-admin-user').open,
    breadcrumbMargin: cs(document.querySelector('.ga-breadcrumb'), 'margin-bottom')
  };
})()`);
ok('[1280] table is a table', desk.tableDisplay === 'table' && desk.cellDisplay === 'table-cell', desk.tableDisplay + ' ' + desk.cellDisplay);
ok('[1280] header row sticky on --color-bg', desk.headPosition === 'sticky' && desk.headBg === desk.headToken, desk.headPosition + ' ' + desk.headBg);
ok('[1280] top bar on --color-surface and >= 48px', desk.topbarBg === desk.topbarToken && desk.topbarHeight >= 48, desk.topbarHeight + 'px');
ok('[1280] content max width 1280px', desk.contentMax === 1280, desk.contentMax + 'px');
ok('[1280] form is two columns', desk.formColumns === 2, String(desk.formColumns));
ok('[1280] sidebar item colour is --color-on-dark-muted', desk.itemColor === desk.mutedToken, desk.itemColor + ' vs ' + desk.mutedToken);
ok('[1280] sidebar muted text passes AA', desk.contrastMuted >= 4.5, desk.contrastMuted.toFixed(2));
ok('[1280] brand is --color-on-dark', desk.brandColor === desk.onDarkToken, desk.brandColor);
ok('[1280] user menu closed by default', desk.detailsOpen === false);
ok('[1280] breadcrumb margin reset inside the top bar', desk.breadcrumbMargin === '0px', desk.breadcrumbMargin);

const menu = await js(`(() => {
  const details = document.querySelector('.ga-admin-user');
  details.querySelector('summary').click();
  const links = [].slice.call(details.querySelectorAll('.ga-admin-user__link')).map(a => a.getAttribute('href') || (a.form && a.form.getAttribute('action')));
  const box = details.querySelector('.ga-admin-user__menu').getBoundingClientRect();
  const trigger = details.querySelector('summary').getBoundingClientRect();
  return { open: details.open, links: links, right: Math.round(box.right - trigger.right) };
})()`);
ok('[1280] user menu offers View website and Logout on the public site', menu.open && menu.links.length === 2 && menu.links[0] === '/' && menu.links[1] === '/Account/Logout', JSON.stringify(menu.links));
ok('[1280] user menu is right aligned to its trigger', Math.abs(menu.right) <= 1, 'offset=' + menu.right);

const badge = await js(`(() => { ${HELPERS}
  const b = document.querySelector('.ga-admin-sidebar__badge');
  return b ? { bg: cs(b, 'background-color'), color: cs(b, 'color'), radius: cs(b, 'border-radius'),
    text: b.textContent.replace(/\\s+/g, ' ').trim(), onDark: tokenRgb('--color-on-dark'), primary: tokenRgb('--color-primary') } : null;
})()`);
ok('[1280] query badge is a pill on --color-primary with "3 new queries"', badge && badge.bg === badge.primary && badge.color === badge.onDark && badge.radius === '999px' && badge.text === '3 new queries', JSON.stringify(badge));

// --- E. current module on /Admin/NGOs ----------------------------------------
await navigate(app + '/Admin/NGOs');
const current = await js(`(() => { ${HELPERS}
  const items = [].slice.call(document.querySelectorAll('.ga-admin-sidebar__item'));
  const active = items.filter(a => a.getAttribute('aria-current') === 'page');
  const item = active[0];
  const badge = document.querySelector('.ga-admin-sidebar__badge');
  return {
    count: active.length, href: item && item.getAttribute('href'),
    bg: item && cs(item, 'background-color'), bgToken: tokenRgb('--color-primary'),
    color: item && cs(item, 'color'), onDarkToken: tokenRgb('--color-on-dark'),
    weight: item && cs(item, 'font-weight'),
    contrast: item ? contrast(cs(item, 'color'), cs(item, 'background-color')) : 0,
    badge: badge ? { bg: cs(badge, 'background-color'), color: cs(badge, 'color'), radius: cs(badge, 'border-radius'),
      text: badge.textContent.replace(/\s+/g, ' ').trim() } : null
  };
})()`);
ok('exactly one current item on /Admin/NGOs', current.count === 1 && current.href === '/Admin/NGOs', JSON.stringify(current.count));
ok('current item uses --color-primary and --color-on-dark', current.bg === current.bgToken && current.color === current.onDarkToken, current.bg + ' ' + current.color);
ok('current item passes AA and is semibold-weight', current.contrast >= 4.5 && current.weight === '500', current.contrast.toFixed(2) + ' w=' + current.weight);
ok('query badge stays hidden when no count is supplied', current.badge === null, JSON.stringify(current.badge));

// --- F. keyboard focus and console health ------------------------------------
// The focus ring is :focus-visible only, so focus is moved with real Tab presses.
async function pressTab(shift, times) {
  for (let i = 0; i < (times || 1); i++) {
    const params = { windowsVirtualKeyCode: 9, nativeVirtualKeyCode: 9, key: 'Tab', code: 'Tab', modifiers: shift ? 8 : 0 };
    await cdp.send('Input.dispatchKeyEvent', Object.assign({ type: 'rawKeyDown' }, params));
    await cdp.send('Input.dispatchKeyEvent', Object.assign({ type: 'keyUp' }, params));
    await sleep(70);
  }
}

const activeStyle = `(() => {
  const el = document.activeElement;
  const s = getComputedStyle(el);
  return { cls: el.className, tag: el.tagName, clip: s.clipPath, height: Math.round(el.getBoundingClientRect().height),
    outlineColor: s.outlineColor, outlineWidth: s.outlineWidth, outlineStyle: s.outlineStyle };
})()`;

await width(1280);
await navigate(app + '/Admin/DevAdminProbe');
await js(`(() => { window.getSelection().removeAllRanges(); document.activeElement.blur(); window.focus(); })()`);
await pressTab(false, 1);
const skip = await js(activeStyle);
ok('first Tab reaches the skip link', skip.cls.indexOf('ga-skip-link') >= 0, JSON.stringify(skip));
ok('skip link is revealed on keyboard focus', skip.clip === 'none' && skip.height > 1, JSON.stringify(skip));

let darkRing = null;
const focusColor = await js(`(() => { const d = document.createElement('div'); d.style.color = getComputedStyle(document.documentElement).getPropertyValue('--color-focus').trim(); document.body.appendChild(d); const c = getComputedStyle(d).color; d.remove(); return c; })()`);
for (let i = 0; i < 26 && !darkRing; i++) {
  await pressTab(false, 1);
  const info = await js(activeStyle);
  if (info.cls.indexOf('ga-admin-sidebar__item') >= 0) darkRing = info;
}
ok('sidebar items get the dark-surface focus ring', darkRing && darkRing.outlineColor === 'rgb(255, 255, 255)' && darkRing.outlineWidth === '3px' && darkRing.outlineStyle === 'solid', JSON.stringify(darkRing));

// --- G. at 375px the closed drawer is not tabbable and the burger is the second stop
await width(375);
await navigate(app + '/Admin/DevAdminProbe');
const closedDrawer = await js(`(() => {
  const drawer = document.querySelector('.ga-admin-sidebar');
  const link = drawer.querySelector('a[href]');
  link.focus();
  return { visibility: getComputedStyle(drawer).visibility, focusable: document.activeElement === link,
    firstSidebarStop: document.activeElement.className };
})()`);
ok('closed drawer is hidden and not focusable', closedDrawer.visibility === 'hidden' && !closedDrawer.focusable, JSON.stringify(closedDrawer));

await js(`(() => { document.activeElement.blur(); window.focus(); })()`);
await pressTab(false, 2);
const burgerRing = await js(activeStyle);
ok('burger is the second tab stop once the drawer is closed', burgerRing.cls.indexOf('ga-admin-burger') >= 0, JSON.stringify(burgerRing));
ok('burger gets the shared 3px focus ring', burgerRing.outlineWidth === '3px' && burgerRing.outlineStyle === 'solid' && burgerRing.outlineColor === focusColor, JSON.stringify(burgerRing) + ' vs ' + focusColor);

await cdp.send('Input.dispatchKeyEvent', { type: 'rawKeyDown', windowsVirtualKeyCode: 13, nativeVirtualKeyCode: 13, key: 'Enter', code: 'Enter' });
await cdp.send('Input.dispatchKeyEvent', { type: 'char', text: '\r', key: 'Enter', code: 'Enter' });
await cdp.send('Input.dispatchKeyEvent', { type: 'keyUp', windowsVirtualKeyCode: 13, nativeVirtualKeyCode: 13, key: 'Enter', code: 'Enter' });
await sleep(300);
const afterEnter = await js(`(() => ({ open: document.querySelector('.ga-admin-sidebar').classList.contains('is-open'), scrim: document.querySelector('.ga-admin-scrim').hidden, expanded: document.querySelector('[data-ga-admin-toggle]').getAttribute('aria-expanded') }))()`);
ok('the burger opens the drawer from the keyboard', afterEnter.open && !afterEnter.scrim && afterEnter.expanded === 'true', JSON.stringify(afterEnter));

// The keyboard pass above follows the sidebar and drawer; a clean run must log nothing.
consoleErrors.length = 0;
await width(1280);
await navigate(app + '/Admin/DevAdminProbe');
await js(`(() => { document.querySelector('[data-ga-admin-toggle]').click(); document.querySelector('.ga-admin-user summary').click(); return true; })()`);
await sleep(300);
await navigate(app + '/Admin/NGOs');
ok('no console or CSP errors', consoleErrors.length === 0, consoleErrors.slice(0, 3).join(' | '));

// --- report ------------------------------------------------------------------
const failed = results.filter(r => !r.pass);
for (const r of results) console.log((r.pass ? 'PASS  ' : 'FAIL  ') + r.name + (r.pass ? '' : '  -> ' + r.detail));
console.log('');
console.log((results.length - failed.length) + '/' + results.length + ' passed');
process.exit(failed.length ? 1 : 0);
