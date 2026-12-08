import * as views from './views.js';
import { ApiError } from './api.js';
import { getSession, clearSession } from './auth.js';
import { esc, icon, toast, navigate, refresh } from './ui.js';

const app = document.getElementById('app');
const nav = document.getElementById('main-nav');
const navList = document.getElementById('nav-list');
const menuToggle = document.querySelector('.menu-toggle');

const routes = [
  [/^\/$/, views.home],
  [/^\/companies\/(\d+)$/, views.companyPage],
  [/^\/companies\/(\d+)\/rounds\/(\d+)$/, views.roundPage],
  [/^\/portfolio$/, views.portfolio],
  [/^\/login$/, views.login],
  [/^\/register$/, views.register]
];

let renderId = 0;
let currentPath = null;

function renderNav(path) {
  const session = getSession();
  const link = (href, iconName, label, active) =>
    `<li><a class="nav-link" href="${href}" ${active ? 'aria-current="page"' : ''}>${icon(iconName)}<span>${label}</span></a></li>`;

  navList.innerHTML = [
    link('#/', 'building', 'Įmonės', path === '/' || path.startsWith('/companies')),
    session ? link('#/portfolio', 'coins', 'Mano investicijos', path === '/portfolio') : '',
    `<li><button type="button" class="nav-link" data-action="about">${icon('info')}<span>Apie</span></button></li>`,
    session
      ? `<li class="nav-user">
           <span class="user-chip">${icon('user')}<span>${esc(session.userName)}</span><span class="role-badge">${session.role === 'Admin' ? 'Admin' : 'Investuotojas'}</span></span>
         </li>
         <li><button type="button" class="nav-link" data-action="logout" aria-label="Atsijungti">${icon('log-out')}<span class="logout-text">Atsijungti</span></button></li>`
      : `${link('#/login', 'log-in', 'Prisijungti', path === '/login')}
         <li><a class="nav-cta" href="#/register">${icon('user-plus')}<span>Registruotis</span></a></li>`
  ].join('');
}

function setMenu(open) {
  nav.classList.toggle('is-open', open);
  menuToggle.setAttribute('aria-expanded', String(open));
  menuToggle.setAttribute('aria-label', open ? 'Uždaryti meniu' : 'Atidaryti meniu');
}

async function render() {
  const id = ++renderId;
  const path = location.hash.replace(/^#/, '') || '/';
  const isNewPage = path !== currentPath;
  currentPath = path;

  renderNav(path);
  setMenu(false);
  if (isNewPage) {
    app.innerHTML = views.skeleton();
    window.scrollTo({ top: 0, behavior: 'instant' });
  }

  let view = views.notFound;
  let params = [];
  for (const [pattern, handler] of routes) {
    const match = path.match(pattern);
    if (match) {
      view = handler;
      params = match.slice(1).map(Number);
      break;
    }
  }

  let result;
  try {
    result = await view(...params);
  } catch (error) {
    result = error instanceof ApiError && error.status === 404 ? views.notFound() : views.errorView(error);
  }
  if (id !== renderId || !result) return;

  const page = document.createElement('div');
  page.className = 'page';
  page.innerHTML = result.html;
  app.replaceChildren(page);
  document.title = result.title ? `${result.title} – Investavimas` : 'Investavimas – investuok į augančias įmones';
  if (isNewPage) app.focus({ preventScroll: true });
  result.mount?.(page);
}

menuToggle.addEventListener('click', () => setMenu(!nav.classList.contains('is-open')));

document.addEventListener('keydown', event => {
  if (event.key === 'Escape') setMenu(false);
});

document.addEventListener('click', event => {
  if (nav.classList.contains('is-open') && !event.target.closest('.site-header')) setMenu(false);

  const target = event.target.closest('[data-action], [data-scroll], [data-return]');
  if (!target) return;

  if (target.hasAttribute('data-return')) sessionStorage.setItem('returnTo', location.hash);
  if (target.dataset.scroll) document.getElementById(target.dataset.scroll)?.scrollIntoView();

  switch (target.dataset.action) {
    case 'about':
      setMenu(false);
      views.openAbout();
      break;
    case 'logout':
      clearSession();
      toast('Atsijungėte.', 'info');
      navigate('#/');
      break;
    case 'top':
      window.scrollTo({ top: 0 });
      break;
    case 'retry':
      refresh();
      break;
  }
});

window.addEventListener('hashchange', render);
window.addEventListener('app:refresh', render);
window.addEventListener('session-expired', () => {
  toast('Sesija baigėsi. Prisijunkite iš naujo.', 'error');
  renderNav(currentPath ?? '/');
});

document.getElementById('year').textContent = new Date().getFullYear();
render();
