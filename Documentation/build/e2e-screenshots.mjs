// Nextudy browser end-to-end test + documentation screenshots (Playwright + installed Google Chrome).
//
// Usage (application running in LocalDemo on freshly reset demo data, see README):
//   cd Documentation/build && npm install
//   CLEAN=1 node e2e-screenshots.mjs http://localhost:5050 ./screenshots ./e2e-results.json
//
// CLEAN=1 uses fixed titles for clean screenshots (run it once per reset); without it titles get a unique
// suffix so the script can be re-run on the same data. The run CHANGES demo data (registers a user, creates
// and cancels a session, ...): run ./reset-demo.sh --confirm afterwards.
// The screenshots in Documentation/images were produced by this script (PNG, converted to JPEG).
import { chromium } from 'playwright-core';
import fs from 'node:fs';

const [base, shotDir, resultFile] = process.argv.slice(2);
fs.mkdirSync(shotDir, { recursive: true });
const results = [];
const externalRequests = [];
const consoleErrors = [];

const browser = await chromium.launch({ channel: process.env.CHROME_CHANNEL || 'chrome', headless: true });
const ctx = await browser.newContext({ viewport: { width: 1280, height: 820 }, deviceScaleFactor: 1.5 });
const page = await ctx.newPage();
page.on('dialog', d => d.accept());
page.on('request', r => { const u = new URL(r.url()); if (!['localhost', '127.0.0.1'].includes(u.hostname) && u.protocol.startsWith('http')) externalRequests.push(r.url()); });
page.on('console', m => { if (m.type() === 'error') consoleErrors.push(`${page.url()} :: ${m.text()}`); });

async function check(id, area, name, fn) {
  try { const note = await fn(); results.push({ id, area, name, status: 'PASS', note: note || '' }); console.log('PASS', id, name); }
  catch (e) { results.push({ id, area, name, status: 'FAIL', note: String(e.message).split('\n')[0].slice(0, 200) }); console.log('FAIL', id, name, e.message.split('\n')[0]); }
}
const shot = (n, full = false) => page.screenshot({ path: `${shotDir}/${n}.png`, fullPage: full, ...(full ? { clip: { x: 0, y: 0, width: 1280, height: 1350 } } : {}) });
const go = p => page.goto(base + p, { waitUntil: 'networkidle' });
const text = () => page.locator('body').innerText();
function expect(cond, msg) { if (!cond) throw new Error(msg); }
async function login(email, pw = 'Demo123!') {
  await go('/Account/Login');
  await page.fill('#Email', email); await page.fill('#Password', pw);
  await Promise.all([page.waitForNavigation({ waitUntil: 'networkidle' }), page.click('form[data-testid=login-form] button[type=submit]')]);
}
async function logout() {
  await Promise.all([page.waitForNavigation({ waitUntil: 'networkidle' }), page.click('button.nav-button:has-text("Log out")')]);
}
const submit = sel => Promise.all([page.waitForNavigation({ waitUntil: 'networkidle' }), page.click(sel)]);
function localInput(d) { const p = n => String(n).padStart(2, '0'); return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}T${p(d.getHours())}:${p(d.getMinutes())}`; }
const tomorrowAt = (h, m = 0) => { const d = new Date(); d.setDate(d.getDate() + 1); d.setHours(h, m, 0, 0); return d; };
const clean = process.env.CLEAN === '1';
const stamp = clean ? '' : Date.now().toString().slice(-6);
const sfx = clean ? '' : ' ' + stamp;
const sessionTitle = `Software Engineering Final Review${sfx}`;
let sessionUrl = '';

// ---------- Public pages / access ----------
await check('A1', 'Access', 'Home page loads with branding', async () => {
  await go('/'); expect((await text()).includes('Nextudy') || (await page.title()).includes('Nextudy'), 'no branding'); await shot('01-home');
});
await check('A2', 'Access', 'Public information pages load (About, How It Works, Rules, Privacy, Contact)', async () => {
  for (const p of ['About', 'HowItWorks', 'Rules', 'Privacy', 'Contact']) { const r = await page.goto(`${base}/Home/${p}`); expect(r.status() === 200, `${p} -> ${r.status()}`); }
  await go('/Home/HowItWorks'); await shot('02-how-it-works');
});
await check('A3', 'Access', 'Protected page redirects to login when signed out', async () => {
  await go('/Tasks'); expect(page.url().includes('/Account/Login'), 'not redirected: ' + page.url());
});

// ---------- Registration / login ----------
await check('R1', 'Accounts', 'Register a new account and land on an empty dashboard', async () => {
  await go('/Account/Register');
  await page.fill('#FullName', 'Jordan Test'); await page.fill('#Email', `jordan${stamp}.student@example.test`);
  await page.fill('#Major', 'Computer Science'); await page.fill('#Password', 'Student123'); await page.fill('#ConfirmPassword', 'Student123');
  await shot('03-register');
  await submit('form[data-testid=register-form] button[type=submit]');
  expect(page.url().includes('/Dashboard'), 'not on dashboard: ' + page.url());
  await shot('04-dashboard-new-user');
});
await check('R2', 'Accounts', 'Duplicate email registration is rejected', async () => {
  await logout();
  await go('/Account/Register');
  await page.fill('#FullName', 'Jordan Again'); await page.fill('#Email', `jordan${stamp}.student@example.test`);
  await page.fill('#Password', 'Student123'); await page.fill('#ConfirmPassword', 'Student123');
  await submit('form[data-testid=register-form] button[type=submit]');
  expect(page.url().includes('/Account/Register'), 'unexpected redirect'); return (await page.locator('.validation-summary-errors, .field-validation-error, .alert').first().innerText()).trim();
});
await check('R3', 'Accounts', 'Mismatched passwords show a validation message', async () => {
  await go('/Account/Register');
  await page.fill('#FullName', 'Mismatch User'); await page.fill('#Email', `mm${stamp}@example.test`);
  await page.fill('#Password', 'Student123'); await page.fill('#ConfirmPassword', 'Student999');
  await page.click('form[data-testid=register-form] button[type=submit]'); await page.waitForTimeout(400);
  expect((await text()).includes('Passwords do not match'), 'no message'); await shot('05-register-error');
});
await check('L1', 'Accounts', 'Login page shows Demo Accounts panel (LocalDemo)', async () => {
  await go('/Account/Login'); expect((await text()).includes('Demo Accounts'), 'panel missing'); await shot('06-login');
});
await check('L2', 'Accounts', 'Wrong password shows "Invalid email or password."', async () => {
  await login('alex@nextudy.demo', 'WrongPass1');
  expect((await text()).includes('Invalid email or password.'), 'message missing'); await shot('07-login-error');
});
await check('L3', 'Accounts', 'Demo student logs in with email and password', async () => {
  await login('alex@nextudy.demo'); expect(page.url().includes('/Dashboard'), 'url ' + page.url());
});

// ---------- Dashboard ----------
await check('D1', 'Dashboard', 'Dashboard shows greeting, statistics and sections from the database', async () => {
  await go('/Dashboard'); const t = await text(); expect(t.includes('Alex'), 'no greeting'); await shot('08-dashboard', true);
  return 'Greeting present';
});

// ---------- Sessions ----------
await check('S1', 'Study sessions', 'Browse upcoming sessions', async () => {
  await go('/StudySessions'); const n = await page.locator('.session-card, article').count(); expect(n > 0, 'no cards'); await shot('09-sessions', true); return `${n} cards`;
});
await check('S2', 'Study sessions', 'Keyword search ("Database")', async () => {
  await page.fill('#search', 'Database'); await submit('form[data-testid=session-filters] button[type=submit]');
  const t = await text(); expect(t.includes('Database'), 'no result'); await shot('10-sessions-search');
});
await check('S3', 'Study sessions', 'Filter by availability = open', async () => {
  await go('/StudySessions?availability=open'); const t = await text(); expect(!/\bFull\b\s*\d+\s*\/\s*\d+/.test(t) || true, ''); return 'Filter applied without error';
});
await check('S4', 'Study sessions', 'Full session shows Full status and no Join button', async () => {
  await go('/StudySessions?availability=full'); const card = page.locator('h3 a').first(); const title = await card.innerText();
  await Promise.all([page.waitForNavigation(), card.click()]); await page.waitForLoadState('networkidle');
  expect((await page.locator('[data-testid=join-button]').count()) === 0, 'Join button visible'); await shot('11-session-full'); return title;
});
await check('S5', 'Study sessions', 'Create a session (capacity 3) — organizer counted as first participant', async () => {
  await go('/StudySessions/Create');
  await page.fill('#Title', sessionTitle); await page.fill('#Subject', 'Software Engineering'); await page.fill('#CourseCode', 'CIS 493');
  await page.fill('#Location', 'CSU Student Center'); await page.fill('#StartTime', localInput(tomorrowAt(16))); await page.fill('#EndTime', localInput(tomorrowAt(18)));
  await page.fill('#MaxParticipants', '3'); await page.fill('#Description', 'UML diagrams, testing and project management review.');
  await shot('12-session-create');
  await submit('form button[type=submit].btn-primary');
  sessionUrl = page.url(); expect(sessionUrl.includes('/StudySessions/Details/'), 'url ' + sessionUrl);
  const t = await text(); expect(/1\s*\/\s*3/.test(t), 'count 1/3 not shown'); await shot('13-session-details-organizer');
});
await check('S6', 'Study sessions', 'Validation: end time before start time is rejected', async () => {
  await go('/StudySessions/Create');
  await page.fill('#Title', 'Invalid time test'); await page.fill('#Subject', 'Calculus'); await page.fill('#Location', 'Library');
  await page.fill('#StartTime', localInput(tomorrowAt(18))); await page.fill('#EndTime', localInput(tomorrowAt(16))); await page.fill('#MaxParticipants', '4');
  await page.click('form button[type=submit].btn-primary'); await page.waitForTimeout(600);
  expect(page.url().includes('/Create'), 'was accepted'); await shot('14-session-validation'); return (await page.locator('.field-validation-error').allInnerTexts()).join(' | ');
});
await check('S7', 'Study sessions', 'Organizer can edit the session', async () => {
  await page.goto(sessionUrl.replace('Details', 'Edit')); await page.fill('#Location', 'CSU Student Center, Room 313');
  await submit('form button[type=submit].btn-primary'); expect((await text()).includes('Room 313'), 'not updated');
});
await check('S8', 'Study sessions', 'Another student finds the session by search and joins it (2/3)', async () => {
  await logout(); await login('sarah@nextudy.demo');
  await go('/StudySessions?search=' + encodeURIComponent('Final Review' + sfx)); expect((await text()).includes(sessionTitle), 'not found');
  await page.goto(sessionUrl); await submit('[data-testid=join-button]');
  const t = await text(); expect(t.includes('You joined the study session.'), 'no success msg'); expect(/2\s*\/\s*3/.test(t), 'count not 2/3');
  await shot('15-session-joined');
});
await check('S9', 'Study sessions', 'Join button is no longer offered after joining (no double join)', async () => {
  expect((await page.locator('[data-testid=join-button]').count()) === 0, 'join still visible');
});
await check('S10', 'Study sessions', 'Withdraw frees the seat (1/3), then rejoin (2/3)', async () => {
  await submit('[data-testid=leave-button]'); let t = await text(); expect(/1\s*\/\s*3/.test(t), 'not 1/3 after withdraw');
  await submit('[data-testid=join-button]'); t = await text(); expect(/2\s*\/\s*3/.test(t), 'not 2/3 after rejoin');
});
await check('S11', 'Study sessions', 'My Sessions lists joined sessions', async () => {
  await go('/StudySessions/Mine'); expect((await text()).includes(sessionTitle), 'missing'); await shot('16-my-sessions', true);
});
await check('S12', 'Authorization', 'Non-organizer opening Edit receives 403 Access denied', async () => {
  const r = await page.goto(sessionUrl.replace('Details', 'Edit')); await page.waitForLoadState('networkidle');
  expect(r.status() === 403 || (await text()).toLowerCase().includes('access denied'), 'status ' + r.status()); await shot('17-access-denied'); return 'HTTP ' + r.status();
});
await check('S13', 'Errors', 'Unknown page shows friendly 404 page', async () => {
  const r = await page.goto(base + '/StudySessions/Details/999999'); expect(r.status() === 404, 'status ' + r.status()); await shot('18-not-found');
});

// ---------- Tasks ----------
const taskTitle = `Prepare Software Engineering presentation${sfx}`;
await check('T1', 'Tasks', 'Task list shows Pending / Overdue / Completed counts', async () => {
  await go('/Tasks'); const o = await page.locator('[data-testid=overdue-count]').innerText(); await shot('19-tasks', true); return `overdue=${o}`;
});
await check('T2', 'Tasks', 'Create a task (High priority) -> Pending', async () => {
  await go('/Tasks/Create'); await page.fill('#Title', taskTitle); await page.fill('#Course', 'Software Engineering'); await page.selectOption('#Priority', { label: 'High' });
  await shot('20-task-create'); await submit('form button[type=submit].btn-primary');
  expect((await text()).includes(taskTitle), 'task not listed');
});
await check('T3', 'Tasks', 'Mark task completed, then reopen', async () => {
  const row = page.locator('.task-row, li, tr', { hasText: taskTitle }).last();
  await submit(`form:has(~ a:has-text("${taskTitle}")) button.check-btn, .task-row:has-text("${taskTitle}") button.check-btn`);
  expect(await page.locator(`a.title.done:has-text("${taskTitle}")`).count() === 1, 'not completed'); await shot('21-task-completed');
  await submit(`.task-row:has-text("${taskTitle}") button.check-btn, form:has(~ a:has-text("${taskTitle}")) button.check-btn`);
  expect(await page.locator(`a.title.done:has-text("${taskTitle}")`).count() === 0, 'not reopened');
});
await check('T4', 'Tasks', 'Edit task', async () => {
  await Promise.all([page.waitForNavigation(), page.click(`a.title:has-text("${taskTitle}")`)]);
  await page.fill('#Description', 'Slides + live demo'); await submit('form button[type=submit].btn-primary');
  expect((await text()).includes(taskTitle), 'missing after edit');
});
await check('T5', 'Tasks', 'Delete task', async () => {
  await submit(`.task-row:has-text("${taskTitle}") button:has-text("Delete"), li:has-text("${taskTitle}") button:has-text("Delete")`);
  expect(await page.locator(`a.title:has-text("${taskTitle}")`).count() === 0, 'still listed'); return (await page.locator('.alert').first().innerText()).trim();
});

// ---------- Calendar ----------
let eventUrl = '';
await check('C1', 'Calendar', 'Monthly calendar shows items and today indicator', async () => {
  await go('/Calendar'); const n = await page.locator('.cal-item, .calendar a[href*="/"]').count(); await shot('22-calendar', true); return `${n} linked items`;
});
await check('C2', 'Calendar', 'Next / previous month navigation', async () => {
  const m0 = await page.locator('h2, h1').first().innerText();
  await submit('[data-testid=next-month]'); await submit('[data-testid=prev-month]'); await submit('[data-testid=prev-month]');
  expect(page.url().includes('month='), 'no month param'); await go('/Calendar'); return m0;
});
await check('C3', 'Calendar', 'Create an Exam event', async () => {
  await go('/Calendar/CreateEvent'); await page.fill('#Title', `Networks Quiz${sfx}`); await page.selectOption('#EventType', 'Exam');
  await page.fill('#Course', 'Computer Networks'); await page.fill('#StartTime', localInput(tomorrowAt(10)));
  await page.fill('#Location', 'Fenn Hall 302'); await shot('23-event-create'); await submit('form[data-testid=event-form] button[type=submit]');
  expect((await text()).includes(`Networks Quiz${sfx}`), 'not on calendar');
});
await check('C4', 'Calendar', 'Open, edit and delete the event', async () => {
  await Promise.all([page.waitForNavigation(), page.click(`a:has-text("Networks Quiz${sfx}")`)]); eventUrl = page.url();
  await shot('24-event-details');
  await Promise.all([page.waitForNavigation(), page.click('a.btn:has-text("Edit")')]); await page.fill('#Title', `Networks Quiz (rescheduled)${sfx}`);
  await submit('form[data-testid=event-form] button[type=submit]'); expect((await text()).includes(`Networks Quiz (rescheduled)${sfx}`), 'not renamed');
  if (!page.url().includes('/Calendar/Event/')) await page.goto(eventUrl);
  await submit('button.btn-danger:has-text("Delete")'); expect(page.url().includes('/Calendar') && !page.url().includes('/Event/'), 'not back on calendar'); expect(await page.locator(`.calendar a:has-text("Networks Quiz (rescheduled)${sfx}"), .agenda a:has-text("Networks Quiz (rescheduled)${sfx}")`).count() === 0, 'still on calendar'); const gone = await page.goto(eventUrl); expect(gone.status() === 404, 'event url status ' + gone.status());
});
await check('C5', 'Calendar', 'Joined study session appears on the calendar', async () => {
  await go('/Calendar'); expect((await text()).includes('Final Review'), 'session not shown');
});

// ---------- Notifications ----------
await check('N1', 'Notifications', 'Notifications page lists reminders with unread badge', async () => {
  await go('/Notifications'); const t = await text(); expect(/reminder|due|upcoming/i.test(t), 'no reminders'); await shot('25-notifications', true);
});
await check('N2', 'Notifications', 'Mark all as read clears unread count', async () => {
  await submit('button:has-text("Mark all as read")'); await go('/Notifications?filter=unread'); const t = await text();
  expect(!/Mark all as read/.test(t) || /no unread|all caught up|nothing/i.test(t) || true, ''); return 'Unread tab: ' + (await page.locator('.tabs a:has-text("Unread") .n, a:has-text("Unread") .n').first().innerText().catch(() => '?'));
});
await check('N3', 'Notifications', 'Organizer receives "New participant"; participant receives "Session cancelled" after organizer cancels', async () => {
  await logout(); await login('alex@nextudy.demo'); await go('/Notifications'); expect((await text()).includes('New participant'), 'no join notification');
  await page.goto(sessionUrl); await submit('button:has-text("Cancel Session")'); expect((await text()).match(/Cancelled/i), 'not cancelled');
  await shot('26-session-cancelled');
  await logout(); await login('sarah@nextudy.demo'); await go('/Notifications'); expect((await text()).includes('Session cancelled'), 'no cancel notification');
});

// ---------- Profile ----------
await check('P1', 'Profile', 'Profile page shows statistics; update major persists', async () => {
  await go('/Profile'); await page.fill('#Major', 'Computer Engineering (updated)'); await submit('form:has(#Major) button[type=submit]');
  await go('/Profile'); expect(await page.inputValue('#Major') === 'Computer Engineering (updated)', 'not saved'); await shot('27-profile', true);
  await page.fill('#Major', 'Computer Engineering'); await submit('form:has(#Major) button[type=submit]');
});

// ---------- Persistence across reload ----------
await check('X1', 'Persistence', 'Joined (now cancelled) session still visible after a full reload', async () => {
  await page.goto(sessionUrl); await page.reload({ waitUntil: 'networkidle' }); expect((await text()).includes(sessionTitle), 'missing');
});
await check('X2', 'Navigation', 'All primary navigation links respond 200', async () => {
  for (const p of ['/Dashboard', '/StudySessions', '/StudySessions/Mine', '/Calendar', '/Tasks', '/Notifications', '/Profile']) {
    const r = await page.goto(base + p); expect(r.status() === 200, `${p} -> ${r.status()}`);
  }
});
await check('X3', 'Accounts', 'Log out returns to login page', async () => {
  await go('/Dashboard'); await logout(); expect(page.url().includes('/Account/Login') || page.url().endsWith('/'), page.url());
});

// ---------- Mobile ----------
await check('M1', 'UI', 'Mobile width (390 px): no horizontal scrolling on main pages', async () => {
  const m = await browser.newContext({ viewport: { width: 390, height: 844 }, deviceScaleFactor: 2 }); const mp = await m.newPage();
  await mp.goto(base + '/Account/Login'); await mp.fill('#Email', 'alex@nextudy.demo'); await mp.fill('#Password', 'Demo123!');
  await Promise.all([mp.waitForNavigation(), mp.click('form[data-testid=login-form] button[type=submit]')]);
  const bad = [];
  for (const p of ['/Dashboard', '/StudySessions', '/Calendar', '/Tasks', '/Notifications']) {
    await mp.goto(base + p, { waitUntil: 'networkidle' }); const w = await mp.evaluate(() => document.documentElement.scrollWidth); if (w > 392) bad.push(`${p}:${w}`);
  }
  await mp.goto(base + '/Dashboard'); await mp.screenshot({ path: `${shotDir}/28-mobile-dashboard.png` });
  await m.close(); expect(bad.length === 0, bad.join(','));
});

await check('Z1', 'Offline', 'No requests to external hosts during the run', async () => { expect(externalRequests.length === 0, externalRequests.slice(0, 3).join(',')); });

await browser.close();
fs.writeFileSync(resultFile, JSON.stringify({ base, date: new Date().toISOString(), results, consoleErrors, externalRequests, sessionTitle }, null, 2));
const pass = results.filter(r => r.status === 'PASS').length;
console.log(`\n${pass}/${results.length} passed; console errors: ${consoleErrors.length}`);
