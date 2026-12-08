import { AuthApi, Companies, Rounds, Investments } from './api.js';
import { getSession, saveSession, isAdmin, canModify } from './auth.js';
import {
  esc, icon, money, formatDate, formatDateTime, toast, openModal, closeModal, confirmDialog,
  bindForm, field, formActions, refresh, navigate, initials, avatarColor, emptyState, progress
} from './ui.js';

const INDUSTRIES = ['IT', 'Fintech', 'Energetika', 'Žemės ūkis', 'Sveikata', 'Prekyba', 'Gamyba', 'Kita'];
const ROUND_NAMES = ['Pre-seed', 'Seed', 'Series A', 'Series B', 'Series C'];
const DAY = 86_400_000;

const sum = (items, key) => items.reduce((total, item) => total + item[key], 0);

const withTotals = (round, investments) => ({ ...round, investments, raised: sum(investments, 'amount') });

async function loadRounds(companyId) {
  const rounds = await Rounds.list(companyId);
  return Promise.all(rounds.map(async round => withTotals(round, await Investments.list(companyId, round.id))));
}

async function loadAll() {
  const companies = await Companies.list();
  return Promise.all(companies.map(async company => {
    const rounds = await loadRounds(company.id);
    return { ...company, rounds, target: sum(rounds, 'targetAmount'), raised: sum(rounds, 'raised') };
  }));
}

function roundStatus(round) {
  const days = Math.ceil((new Date(round.deadline) - Date.now()) / DAY);
  if (round.raised >= round.targetAmount) return { label: 'Surinkta', tone: 'success', text: `Terminas ${formatDate(round.deadline)}` };
  if (days < 0) return { label: 'Baigėsi', tone: 'neutral', text: `Baigėsi ${formatDate(round.deadline)}` };
  return { label: 'Aktyvus', tone: 'active', text: days === 0 ? 'Baigiasi šiandien' : `Liko ${days} d.` };
}

function requireLogin() {
  sessionStorage.setItem('returnTo', location.hash);
  navigate('#/login');
}

function afterLogin() {
  const target = sessionStorage.getItem('returnTo') || '#/';
  sessionStorage.removeItem('returnTo');
  navigate(target);
}

const avatar = (name, size = '') =>
  `<span class="avatar ${size}" style="--avatar:${avatarColor(name)}" aria-hidden="true">${esc(initials(name))}</span>`;

const badge = (text, tone = '') => `<span class="badge ${tone ? `badge-${tone}` : ''}">${esc(text)}</span>`;

const stat = (iconName, label, value, tone) => `
  <div class="stat stat-${tone}">
    <span class="stat-icon">${icon(iconName)}</span>
    <div><span class="stat-value">${value}</span><span class="stat-label">${label}</span></div>
  </div>`;

function breadcrumbs(items) {
  return `
    <nav class="breadcrumbs" aria-label="Naršymo kelias">
      <ol>${items.map(([href, label]) => `<li>${href ? `<a href="${href}">${esc(label)}</a>` : `<span aria-current="page">${esc(label)}</span>`}</li>`).join('')}</ol>
    </nav>`;
}

export const skeleton = () => `
  <div class="page-skeleton" aria-busy="true" aria-label="Kraunama">
    <div class="skeleton sk-title"></div>
    <div class="skeleton sk-text"></div>
    <div class="grid-cards">${'<div class="skeleton sk-card"></div>'.repeat(3)}</div>
  </div>`;

function companyCard(company, index) {
  return `
    <article class="card company-card" style="--i:${index}" data-name="${esc(company.name.toLowerCase())}" data-industry="${esc(company.industry)}">
      <div class="card-top">
        ${avatar(company.name)}
        <div>
          <h3 class="card-title"><a class="stretched-link" href="#/companies/${company.id}">${esc(company.name)}</a></h3>
          ${badge(company.industry)}
        </div>
      </div>
      <p class="card-text">${esc(company.description || 'Aprašymas nepateiktas.')}</p>
      ${progress(company.raised, company.target)}
      <div class="card-meta">
        <span>${icon('layers')} ${company.rounds.length} etap.</span>
        <span>${icon('calendar')} Įkurta ${company.foundedYear}</span>
        <span class="card-more">Plačiau ${icon('chevron-right')}</span>
      </div>
    </article>`;
}

export async function home() {
  const companies = await loadAll();
  const industries = [...new Set(companies.map(c => c.industry))].sort((a, b) => a.localeCompare(b, 'lt'));
  const rounds = companies.flatMap(c => c.rounds);
  const activeRounds = rounds.filter(r => roundStatus(r).tone === 'active').length;
  const investmentCount = rounds.reduce((total, r) => total + r.investments.length, 0);
  const admin = isAdmin();

  const html = `
    <section class="hero">
      <div class="hero-text">
        <span class="eyebrow">${icon('target')} Investavimo platforma</span>
        <h1>Investuokite į <em>augančias</em> įmones</h1>
        <p class="lead">Peržiūrėkite įmonių finansavimo etapus, sekite surinktas sumas ir investuokite vos keliais paspaudimais.</p>
        <div class="hero-actions">
          <button type="button" class="btn btn-primary btn-lg" data-scroll="companies">${icon('building')} Peržiūrėti įmones</button>
          <button type="button" class="btn btn-secondary btn-lg" data-action="about">${icon('info')} Kaip tai veikia?</button>
        </div>
      </div>
      <figure class="hero-media">
        <img src="img/hero.svg" alt="Augančių investicijų grafikas" width="560" height="420">
      </figure>
    </section>

    <section class="stats" aria-label="Platformos statistika">
      ${stat('building', 'Įmonės', companies.length, 'teal')}
      ${stat('layers', 'Aktyvūs etapai', activeRounds, 'navy')}
      ${stat('coins', 'Surinkta', money(sum(companies, 'raised')), 'amber')}
      ${stat('users', 'Investicijos', investmentCount, 'teal')}
    </section>

    <section id="companies" class="section">
      <div class="section-head">
        <div>
          <h2>Įmonės</h2>
          <p class="muted">Pasirinkite įmonę ir peržiūrėkite jos finansavimo etapus.</p>
        </div>
        ${admin ? `<button type="button" class="btn btn-primary" data-new-company>${icon('plus')} Nauja įmonė</button>` : ''}
      </div>
      <div class="toolbar">
        <label class="search-field">
          <span class="visually-hidden">Ieškoti įmonės</span>
          ${icon('search')}
          <input id="company-search" class="control" type="search" placeholder="Ieškoti pagal pavadinimą…" autocomplete="off">
        </label>
        <label>
          <span class="visually-hidden">Filtruoti pagal sritį</span>
          <select id="industry-filter" class="control">
            <option value="">Visos sritys</option>
            ${industries.map(i => `<option value="${esc(i)}">${esc(i)}</option>`).join('')}
          </select>
        </label>
      </div>
      <div class="grid-cards">${companies.map(companyCard).join('')}</div>
      <div id="company-empty" hidden>
        ${emptyState(companies.length ? 'Nieko nerasta' : 'Įmonių dar nėra', companies.length ? 'Pabandykite kitą paieškos frazę arba sritį.' : 'Kai administratorius sukurs įmonę, ji atsiras čia.')}
      </div>
    </section>`;

  return {
    html,
    mount(root) {
      const search = root.querySelector('#company-search');
      const filter = root.querySelector('#industry-filter');
      const cards = [...root.querySelectorAll('.company-card')];
      const empty = root.querySelector('#company-empty');
      const apply = () => {
        const query = search.value.trim().toLowerCase();
        let visible = 0;
        for (const card of cards) {
          const show = card.dataset.name.includes(query) && (!filter.value || card.dataset.industry === filter.value);
          card.hidden = !show;
          if (show) visible++;
        }
        empty.hidden = visible > 0;
      };
      search.addEventListener('input', apply);
      filter.addEventListener('change', apply);
      apply();
      root.querySelector('[data-new-company]')?.addEventListener('click', () => openCompanyForm());
    }
  };
}

function roundCard(company, round, index) {
  const status = roundStatus(round);
  return `
    <article class="card round-card" style="--i:${index}">
      <div class="round-card-head">
        <h3 class="card-title"><a class="stretched-link" href="#/companies/${company.id}/rounds/${round.id}">${esc(round.name)}</a></h3>
        ${badge(status.label, status.tone)}
      </div>
      ${progress(round.raised, round.targetAmount)}
      <div class="card-meta">
        <span>${icon('users')} ${round.investments.length} invest.</span>
        <span>${icon('clock')} ${status.text}</span>
      </div>
    </article>`;
}

export async function companyPage(companyId) {
  const [company, rounds] = await Promise.all([Companies.get(companyId), loadRounds(companyId)]);
  const admin = isAdmin();
  const investmentCount = rounds.reduce((total, r) => total + r.investments.length, 0);

  const html = `
    ${breadcrumbs([['#/', 'Įmonės'], [null, company.name]])}
    <section class="panel">
      <div class="panel-head">
        <div class="company-identity">
          ${avatar(company.name, 'avatar-lg')}
          <div>
            <h1>${esc(company.name)}</h1>
            <div class="meta-row">
              ${badge(company.industry)}
              <span>${icon('calendar')} Įkurta ${company.foundedYear} m.</span>
              <span>${icon('layers')} ${rounds.length} etap.</span>
            </div>
          </div>
        </div>
        ${admin ? `
          <div class="panel-actions">
            <button type="button" class="btn btn-secondary" data-edit-company>${icon('pencil')} Redaguoti</button>
            <button type="button" class="btn btn-danger-outline" data-delete-company>${icon('trash')} Ištrinti</button>
          </div>` : ''}
      </div>
      <p class="panel-text">${esc(company.description || 'Aprašymas nepateiktas.')}</p>
      ${progress(sum(rounds, 'raised'), sum(rounds, 'targetAmount'), 'progress-lg')}
    </section>

    <section class="section">
      <div class="section-head">
        <div>
          <h2>Finansavimo etapai</h2>
          <p class="muted">Pasirinkite etapą, kad pamatytumėte investicijas ir investuotumėte.</p>
        </div>
        ${admin ? `<button type="button" class="btn btn-primary" data-new-round>${icon('plus')} Naujas etapas</button>` : ''}
      </div>
      ${rounds.length
        ? `<div class="grid-cards">${rounds.map((round, index) => roundCard(company, round, index)).join('')}</div>`
        : emptyState('Etapų dar nėra', admin ? 'Sukurkite pirmąjį finansavimo etapą.' : 'Ši įmonė dar nepradėjo rinkti investicijų.')}
    </section>`;

  return {
    html,
    title: company.name,
    mount(root) {
      root.querySelector('[data-edit-company]')?.addEventListener('click', () => openCompanyForm(company));
      root.querySelector('[data-new-round]')?.addEventListener('click', () => openRoundForm(company));
      root.querySelector('[data-delete-company]')?.addEventListener('click', async () => {
        const confirmed = await confirmDialog({
          title: 'Ištrinti įmonę?',
          text: `Įmonė <strong>${esc(company.name)}</strong> bus ištrinta kartu su ${rounds.length} etap. ir ${investmentCount} investicijomis. Šio veiksmo atšaukti negalima.`
        });
        if (!confirmed) return;
        try {
          await Companies.remove(company.id);
          toast('Įmonė ištrinta.', 'success');
          navigate('#/');
        } catch (error) {
          toast(error.message, 'error');
        }
      });
    }
  };
}

function investmentRow(investment, index, session) {
  const own = session && investment.userId === session.userId;
  const editable = canModify(investment);
  return `
    <tr class="${own ? 'is-own' : ''}" style="--i:${index}">
      <td class="cell-investor">
        <div class="investor">
          ${avatar(investment.investorName, 'avatar-sm')}
          <span>${esc(investment.investorName)}</span>
          ${own ? badge('Jūsų', 'own') : ''}
        </div>
      </td>
      <td class="cell-amount num">${money(investment.amount)}</td>
      <td class="cell-date">${formatDate(investment.investedAt)}</td>
      <td class="cell-comment">${investment.comment ? esc(investment.comment) : '<span class="muted">—</span>'}</td>
      <td class="cell-actions">
        <div class="actions-group">
          <button type="button" class="icon-btn" data-view="${investment.id}" aria-label="Peržiūrėti investiciją">${icon('eye')}</button>
          ${editable ? `
            <button type="button" class="icon-btn" data-edit="${investment.id}" aria-label="Redaguoti investiciją">${icon('pencil')}</button>
            <button type="button" class="icon-btn icon-btn-danger" data-delete="${investment.id}" aria-label="Ištrinti investiciją">${icon('trash')}</button>` : ''}
        </div>
      </td>
    </tr>`;
}

export async function roundPage(companyId, roundId) {
  const [company, rawRound, investments] = await Promise.all([
    Companies.get(companyId),
    Rounds.get(companyId, roundId),
    Investments.list(companyId, roundId)
  ]);
  const round = withTotals(rawRound, investments);
  const session = getSession();
  const admin = isAdmin();
  const status = roundStatus(round);
  const sorted = [...investments].sort((a, b) => new Date(b.investedAt) - new Date(a.investedAt));

  const html = `
    ${breadcrumbs([['#/', 'Įmonės'], [`#/companies/${company.id}`, company.name], [null, round.name]])}
    <section class="panel">
      <div class="panel-head">
        <div>
          <span class="overline">${esc(company.name)}</span>
          <h1 class="title-with-badge">${esc(round.name)} ${badge(status.label, status.tone)}</h1>
        </div>
        <div class="panel-actions">
          ${session
            ? `<button type="button" class="btn btn-primary" data-invest>${icon('coins')} Investuoti</button>`
            : `<a class="btn btn-primary" href="#/login" data-return>${icon('log-in')} Prisijunkite, kad investuotumėte</a>`}
          ${admin ? `
            <button type="button" class="icon-btn" data-edit-round aria-label="Redaguoti etapą">${icon('pencil')}</button>
            <button type="button" class="icon-btn icon-btn-danger" data-delete-round aria-label="Ištrinti etapą">${icon('trash')}</button>` : ''}
        </div>
      </div>
      ${progress(round.raised, round.targetAmount, 'progress-lg')}
      <dl class="kpis">
        <div><dt>Tikslas</dt><dd>${money(round.targetAmount)}</dd></div>
        <div><dt>Liko surinkti</dt><dd>${money(Math.max(0, round.targetAmount - round.raised))}</dd></div>
        <div><dt>Investicijos</dt><dd>${investments.length}</dd></div>
        <div><dt>Terminas</dt><dd>${formatDate(round.deadline)}<small>${status.text}</small></dd></div>
      </dl>
    </section>

    <section class="section">
      <div class="section-head">
        <div>
          <h2>Investicijos</h2>
          <p class="muted">Naujausios viršuje. Paspauskite akies ženklą, kad pamatytumėte detales.</p>
        </div>
      </div>
      ${sorted.length ? `
        <div class="table-wrap">
          <table class="table">
            <thead>
              <tr>
                <th scope="col">Investuotojas</th>
                <th scope="col" class="num">Suma</th>
                <th scope="col">Data</th>
                <th scope="col">Komentaras</th>
                <th scope="col"><span class="visually-hidden">Veiksmai</span></th>
              </tr>
            </thead>
            <tbody>${sorted.map((investment, index) => investmentRow(investment, index, session)).join('')}</tbody>
          </table>
        </div>`
        : emptyState('Investicijų dar nėra', 'Būkite pirmas investuotojas šiame etape.')}
    </section>`;

  return {
    html,
    title: `${round.name} – ${company.name}`,
    mount(root) {
      root.querySelector('[data-invest]')?.addEventListener('click', () => openInvestmentForm(company, round));
      root.querySelector('[data-edit-round]')?.addEventListener('click', () => openRoundForm(company, round));
      root.querySelector('[data-delete-round]')?.addEventListener('click', async () => {
        const confirmed = await confirmDialog({
          title: 'Ištrinti etapą?',
          text: `Etapas <strong>${esc(round.name)}</strong> bus ištrintas kartu su ${investments.length} investicijomis.`
        });
        if (!confirmed) return;
        try {
          await Rounds.remove(company.id, round.id);
          toast('Etapas ištrintas.', 'success');
          navigate(`#/companies/${company.id}`);
        } catch (error) {
          toast(error.message, 'error');
        }
      });

      root.querySelector('.table')?.addEventListener('click', async event => {
        const button = event.target.closest('[data-view], [data-edit], [data-delete]');
        if (!button) return;
        const id = Number(button.dataset.view ?? button.dataset.edit ?? button.dataset.delete);
        const investment = investments.find(i => i.id === id);
        if (button.dataset.view) return showInvestment(company, round, investment);
        if (button.dataset.edit) return openInvestmentForm(company, round, investment);

        const confirmed = await confirmDialog({
          title: 'Ištrinti investiciją?',
          text: `Investicija <strong>${money(investment.amount)}</strong> (${esc(investment.investorName)}) bus ištrinta.`
        });
        if (!confirmed) return;
        try {
          await Investments.remove(company.id, round.id, investment.id);
          toast('Investicija ištrinta.', 'success');
          refresh();
        } catch (error) {
          toast(error.message, 'error');
        }
      });
    }
  };
}

function showInvestment(company, round, investment) {
  const session = getSession();
  const share = round.targetAmount > 0 ? (investment.amount / round.targetAmount) * 100 : 0;
  const owner = investment.userId == null
    ? 'Pradiniai duomenys'
    : session?.userId === investment.userId ? 'Jūs' : `Vartotojas #${investment.userId}`;

  openModal('Investicijos informacija', `
    <div class="detail-amount">
      ${money(investment.amount)}
      <span>${share.toFixed(1)}% etapo tikslo</span>
    </div>
    <dl class="detail-list">
      <div><dt>Investuotojas</dt><dd>${esc(investment.investorName)}</dd></div>
      <div><dt>Įmonė</dt><dd>${esc(company.name)}</dd></div>
      <div><dt>Etapas</dt><dd>${esc(round.name)}</dd></div>
      <div><dt>Data</dt><dd>${formatDateTime(investment.investedAt)}</dd></div>
      <div><dt>Savininkas</dt><dd>${esc(owner)}</dd></div>
      <div><dt>Komentaras</dt><dd>${investment.comment ? esc(investment.comment) : '—'}</dd></div>
    </dl>
    <div class="form-actions">
      <button type="button" class="btn btn-secondary" data-close>Uždaryti</button>
    </div>`, 'coins');
}

function openCompanyForm(company) {
  const editing = Boolean(company);
  const industries = editing && !INDUSTRIES.includes(company.industry) ? [company.industry, ...INDUSTRIES] : INDUSTRIES;
  const year = new Date().getFullYear();

  const modal = openModal(editing ? 'Redaguoti įmonę' : 'Nauja įmonė', `
    <form class="form" novalidate>
      <div class="form-alert" role="alert" hidden></div>
      ${field('name', 'Pavadinimas', `<input id="f-name" name="name" class="control" type="text" required minlength="2" maxlength="100" value="${esc(company?.name)}" placeholder="pvz. GreenTech UAB">`)}
      <div class="form-row">
        ${field('industry', 'Sritis', `
          <select id="f-industry" name="industry" class="control" required>
            <option value="">Pasirinkite…</option>
            ${industries.map(i => `<option value="${esc(i)}" ${company?.industry === i ? 'selected' : ''}>${esc(i)}</option>`).join('')}
          </select>`)}
        ${field('foundedYear', 'Įkūrimo metai', `<input id="f-foundedYear" name="foundedYear" class="control" type="number" required min="1800" max="${year}" step="1" value="${company?.foundedYear ?? ''}" placeholder="${year}">`)}
      </div>
      ${field('description', 'Aprašymas', `<textarea id="f-description" name="description" class="control" rows="4" maxlength="1000" placeholder="Kuo užsiima įmonė?">${esc(company?.description)}</textarea>`, 'Neprivaloma, iki 1000 simbolių')}
      ${formActions(editing ? 'Išsaugoti' : 'Sukurti')}
    </form>`, 'building');

  bindForm(modal.querySelector('form'), async data => {
    const body = {
      name: data.name.trim(),
      industry: data.industry,
      foundedYear: Number(data.foundedYear),
      description: data.description.trim() || null
    };
    const saved = editing ? await Companies.update(company.id, body) : await Companies.create(body);
    closeModal();
    toast(editing ? 'Įmonė atnaujinta.' : 'Įmonė sukurta.', 'success');
    if (editing) refresh();
    else navigate(`#/companies/${saved.id}`);
  });
}

function openRoundForm(company, round) {
  const editing = Boolean(round);
  const today = new Date().toISOString().slice(0, 10);

  const modal = openModal(editing ? 'Redaguoti etapą' : 'Naujas finansavimo etapas', `
    <form class="form" novalidate>
      <p class="form-intro">${icon('building')} ${esc(company.name)}</p>
      <div class="form-alert" role="alert" hidden></div>
      ${field('name', 'Etapo pavadinimas', `
        <input id="f-name" name="name" class="control" type="text" list="round-names" required minlength="2" maxlength="100" value="${esc(round?.name)}" placeholder="pvz. Series A">
        <datalist id="round-names">${ROUND_NAMES.map(n => `<option value="${n}"></option>`).join('')}</datalist>`, 'Pasirinkite iš sąrašo arba įrašykite savo')}
      <div class="form-row">
        ${field('targetAmount', 'Tikslas, €', `<input id="f-targetAmount" name="targetAmount" class="control" type="number" required min="1" max="1000000000" step="1" inputmode="numeric" value="${round?.targetAmount ?? ''}" placeholder="100000">`)}
        ${field('deadline', 'Terminas', `<input id="f-deadline" name="deadline" class="control" type="date" required ${editing ? '' : `min="${today}"`} value="${round ? round.deadline.slice(0, 10) : ''}">`)}
      </div>
      ${formActions(editing ? 'Išsaugoti' : 'Sukurti')}
    </form>`, 'layers');

  bindForm(modal.querySelector('form'), async data => {
    const body = { name: data.name.trim(), targetAmount: Number(data.targetAmount), deadline: `${data.deadline}T00:00:00Z` };
    const saved = editing ? await Rounds.update(company.id, round.id, body) : await Rounds.create(company.id, body);
    closeModal();
    toast(editing ? 'Etapas atnaujintas.' : 'Etapas sukurtas.', 'success');
    if (editing) refresh();
    else navigate(`#/companies/${company.id}/rounds/${saved.id}`);
  });
}

function openInvestmentForm(company, round, investment) {
  const editing = Boolean(investment);
  const session = getSession();
  const sliderMax = Math.max(1000, Math.ceil(round.targetAmount));
  const step = Math.max(1, Math.round(sliderMax / 200));
  const initial = investment?.amount ?? '';
  const comment = investment?.comment ?? '';

  const modal = openModal(editing ? 'Redaguoti investiciją' : 'Nauja investicija', `
    <form class="form" novalidate>
      <p class="form-intro">${icon('building')} ${esc(company.name)} · ${esc(round.name)}</p>
      <div class="form-alert" role="alert" hidden></div>
      ${field('investorName', 'Investuotojo vardas', `<input id="f-investorName" name="investorName" class="control" type="text" required minlength="2" maxlength="100" autocomplete="name" value="${esc(investment?.investorName ?? session?.userName)}">`)}
      ${field('amount', 'Suma, €', `
        <input id="f-amount" name="amount" class="control" type="number" required min="0.01" max="1000000000" step="0.01" inputmode="decimal" value="${initial}" placeholder="1000">
        <input type="range" class="range" min="0" max="${sliderMax}" step="${step}" value="${initial || 0}" aria-label="Sumos slankiklis" data-range>
        <div class="quick-amounts">
          ${[500, 1000, 5000, 10000].map(v => `<button type="button" class="chip" data-amount="${v}">${money(v)}</button>`).join('')}
        </div>`)}
      ${field('comment', 'Komentaras', `<textarea id="f-comment" name="comment" class="control" rows="3" maxlength="500" placeholder="Kodėl investuojate?">${esc(comment)}</textarea>`, `<span data-count>${comment.length}</span>/500 simbolių`)}
      ${editing ? '' : `
        <div class="field">
          <label class="check">
            <input id="f-agree" name="agree" type="checkbox" required>
            <span>Suprantu, kad investavimas susijęs su rizika ir galiu prarasti investuotą sumą.</span>
          </label>
          <small class="field-error" id="e-agree"></small>
        </div>`}
      ${formActions(editing ? 'Išsaugoti' : 'Investuoti')}
    </form>`, 'coins');

  const form = modal.querySelector('form');
  const amount = form.elements.amount;
  const range = form.querySelector('[data-range]');
  const counter = form.querySelector('[data-count]');
  const syncAmount = value => {
    amount.value = value;
    range.value = value;
    amount.dispatchEvent(new Event('input', { bubbles: true }));
  };

  range.addEventListener('input', () => { amount.value = range.value; });
  amount.addEventListener('input', () => { range.value = amount.value || 0; });
  form.querySelectorAll('[data-amount]').forEach(chip => chip.addEventListener('click', () => syncAmount(chip.dataset.amount)));
  form.elements.comment.addEventListener('input', event => { counter.textContent = event.target.value.length; });

  bindForm(form, async data => {
    const body = { investorName: data.investorName.trim(), amount: Number(data.amount), comment: data.comment.trim() || null };
    if (editing) await Investments.update(company.id, round.id, investment.id, body);
    else await Investments.create(company.id, round.id, body);
    closeModal();
    toast(editing ? 'Investicija atnaujinta.' : `Ačiū! Investavote ${money(body.amount)}.`, 'success');
    refresh();
  });
}

export async function portfolio() {
  const session = getSession();
  if (!session) {
    requireLogin();
    return null;
  }

  const companies = await loadAll();
  const mine = companies
    .flatMap(company => company.rounds.flatMap(round => round.investments
      .filter(investment => investment.userId === session.userId)
      .map(investment => ({ ...investment, company, round }))))
    .sort((a, b) => new Date(b.investedAt) - new Date(a.investedAt));
  const companyCount = new Set(mine.map(i => i.company.id)).size;

  const html = `
    <section class="page-head">
      <span class="overline">Sveiki, ${esc(session.userName)}</span>
      <h1>Mano investicijos</h1>
    </section>
    <section class="stats stats-3" aria-label="Mano investicijų suvestinė">
      ${stat('coins', 'Investuota iš viso', money(sum(mine, 'amount')), 'amber')}
      ${stat('trending-up', 'Investicijos', mine.length, 'teal')}
      ${stat('building', 'Įmonės', companyCount, 'navy')}
    </section>
    <section class="section">
      ${mine.length ? `
        <div class="portfolio-list">
          ${mine.map((item, index) => `
            <article class="card portfolio-item" style="--i:${index}">
              ${avatar(item.company.name)}
              <div class="portfolio-info">
                <h3 class="card-title"><a class="stretched-link" href="#/companies/${item.company.id}/rounds/${item.round.id}">${esc(item.company.name)}</a></h3>
                <p class="muted">${esc(item.round.name)} · ${formatDate(item.investedAt)}</p>
              </div>
              <div class="portfolio-amount">
                ${money(item.amount)}
                <span>${((item.amount / item.round.targetAmount) * 100).toFixed(1)}% etapo</span>
              </div>
            </article>`).join('')}
        </div>`
        : emptyState('Dar neinvestavote', 'Pasirinkite įmonę ir investuokite į jos finansavimo etapą.', `<a class="btn btn-primary" href="#/">${icon('building')} Peržiūrėti įmones</a>`)}
    </section>`;

  return { html, title: 'Mano investicijos' };
}

function passwordToggle() {
  return `
    <label class="check check-inline">
      <input type="checkbox" data-toggle-password>
      <span>Rodyti slaptažodį</span>
    </label>`;
}

function mountPasswordToggle(form) {
  form.querySelector('[data-toggle-password]').addEventListener('change', event => {
    form.querySelectorAll('[data-password]').forEach(input => { input.type = event.target.checked ? 'text' : 'password'; });
  });
}

export async function login() {
  if (getSession()) {
    navigate('#/');
    return null;
  }

  const html = `
    <section class="auth">
      <div class="panel auth-card">
        <span class="auth-icon">${icon('log-in')}</span>
        <h1>Prisijungimas</h1>
        <p class="auth-sub">Prisijunkite, kad galėtumėte investuoti.</p>
        <form class="form" novalidate>
          <div class="form-alert" role="alert" hidden></div>
          ${field('userName', 'Vartotojo vardas', `<input id="f-userName" name="userName" class="control" type="text" required autocomplete="username">`)}
          ${field('password', 'Slaptažodis', `<input id="f-password" name="password" class="control" type="password" required autocomplete="current-password" data-password>`)}
          ${passwordToggle()}
          <button type="submit" class="btn btn-primary btn-lg btn-block">${icon('log-in')} Prisijungti</button>
        </form>
        <p class="auth-switch">Neturite paskyros? <a href="#/register">Registruokitės</a></p>
      </div>
    </section>`;

  return {
    html,
    title: 'Prisijungimas',
    mount(root) {
      const form = root.querySelector('form');
      mountPasswordToggle(form);
      bindForm(form, async data => {
        const result = await AuthApi.login({ userName: data.userName.trim(), password: data.password });
        saveSession(result.accessToken);
        toast(`Sveiki sugrįžę, ${result.user.userName}!`, 'success');
        afterLogin();
      });
    }
  };
}

export async function register() {
  if (getSession()) {
    navigate('#/');
    return null;
  }

  const html = `
    <section class="auth">
      <div class="panel auth-card">
        <span class="auth-icon">${icon('user-plus')}</span>
        <h1>Registracija</h1>
        <p class="auth-sub">Sukurkite investuotojo paskyrą.</p>
        <form class="form" novalidate>
          <div class="form-alert" role="alert" hidden></div>
          ${field('userName', 'Vartotojo vardas', `<input id="f-userName" name="userName" class="control" type="text" required minlength="3" maxlength="50" pattern="[a-zA-Z0-9_.\\-]+" autocomplete="username">`, 'Raidės, skaičiai, „_“, „.“ arba „-“, 3–50 simbolių')}
          ${field('password', 'Slaptažodis', `<input id="f-password" name="password" class="control" type="password" required minlength="8" maxlength="100" autocomplete="new-password" data-password>`, 'Bent 8 simboliai')}
          ${field('confirm', 'Pakartokite slaptažodį', `<input id="f-confirm" name="confirm" class="control" type="password" required autocomplete="new-password" data-password>`)}
          ${passwordToggle()}
          <div class="field">
            <label class="check">
              <input id="f-terms" name="terms" type="checkbox" required>
              <span>Sutinku su platformos naudojimo taisyklėmis.</span>
            </label>
            <small class="field-error" id="e-terms"></small>
          </div>
          <button type="submit" class="btn btn-primary btn-lg btn-block">${icon('user-plus')} Registruotis</button>
        </form>
        <p class="auth-switch">Jau turite paskyrą? <a href="#/login">Prisijunkite</a></p>
      </div>
    </section>`;

  return {
    html,
    title: 'Registracija',
    mount(root) {
      const form = root.querySelector('form');
      const { password, confirm } = form.elements;
      const checkMatch = () => confirm.setCustomValidity(confirm.value && confirm.value !== password.value ? 'Slaptažodžiai nesutampa.' : '');
      password.addEventListener('input', checkMatch);
      confirm.addEventListener('input', checkMatch);
      mountPasswordToggle(form);
      bindForm(form, async data => {
        const result = await AuthApi.register({ userName: data.userName.trim(), password: data.password });
        saveSession(result.accessToken);
        toast(`Sveiki, ${result.user.userName}! Paskyra sukurta.`, 'success');
        afterLogin();
      });
    }
  };
}

export function notFound() {
  return {
    title: 'Puslapis nerastas',
    html: `
      <section class="not-found">
        <span class="not-found-code">404</span>
        <h1>Puslapis nerastas</h1>
        <p class="muted">Tokio puslapio nėra arba įrašas buvo ištrintas.</p>
        <a class="btn btn-primary" href="#/">${icon('arrow-left')} Į pradžią</a>
      </section>`
  };
}

export function errorView(error) {
  return {
    title: 'Klaida',
    html: `
      <section class="not-found">
        <span class="not-found-code">!</span>
        <h1>Nepavyko įkelti duomenų</h1>
        <p class="muted">${esc(error.message)}</p>
        <button type="button" class="btn btn-primary" data-action="retry">${icon('refresh')} Bandyti dar kartą</button>
      </section>`
  };
}

export function openAbout() {
  const session = getSession();
  openModal('Kaip veikia Investavimas?', `
    <img class="modal-image" src="img/hero.svg" alt="Augančių investicijų grafikas" width="560" height="420">
    <ol class="steps">
      <li>
        <span class="step-icon">${icon('search')}</span>
        <h3>1. Pasirinkite įmonę</h3>
        <p>Peržiūrėkite įmones, jų sritį ir finansavimo etapus.</p>
      </li>
      <li>
        <span class="step-icon">${icon('coins')}</span>
        <h3>2. Investuokite</h3>
        <p>Prisijunkite kaip investuotojas ir nurodykite sumą.</p>
      </li>
      <li>
        <span class="step-icon">${icon('trending-up')}</span>
        <h3>3. Sekite progresą</h3>
        <p>Matykite, kiek surinkta ir kiek liko iki tikslo.</p>
      </li>
    </ol>
    <h3 class="roles-title">Kas ką gali daryti?</h3>
    <ul class="roles">
      <li>${icon('eye')}<span><strong>Svečias</strong> – peržiūri įmones, etapus ir investicijas.</span></li>
      <li>${icon('coins')}<span><strong>Investuotojas</strong> – investuoja, keičia ir trina tik savo investicijas.</span></li>
      <li>${icon('shield')}<span><strong>Administratorius</strong> – valdo įmones, etapus ir visas investicijas.</span></li>
    </ul>
    <div class="form-actions">
      ${session ? '' : `<a class="btn btn-primary" href="#/register" data-close>${icon('user-plus')} Registruotis</a>`}
      <button type="button" class="btn btn-secondary" data-close>Supratau</button>
    </div>`, 'info', { wide: true });
}
