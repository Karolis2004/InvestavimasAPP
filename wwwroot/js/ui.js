import { ApiError } from './api.js';

const dialog = document.getElementById('modal');
const toastRegion = document.getElementById('toasts');
const moneyFormat = new Intl.NumberFormat('lt-LT', { style: 'currency', currency: 'EUR', minimumFractionDigits: 0, maximumFractionDigits: 2 });
const avatarColors = ['#0f766e', '#1e3a8a', '#b45309', '#6d28d9', '#be123c', '#0369a1'];
let closeTimer;

export function esc(value) {
  const map = { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' };
  return String(value ?? '').replace(/[&<>"']/g, ch => map[ch]);
}

export const icon = name =>
  `<svg class="icon" aria-hidden="true" focusable="false"><use href="img/icons.svg#${name}"></use></svg>`;

export const money = value => moneyFormat.format(value);

export const formatDate = value =>
  new Date(value).toLocaleDateString('lt-LT', { year: 'numeric', month: '2-digit', day: '2-digit' });

export const formatDateTime = value =>
  new Date(value).toLocaleString('lt-LT', { year: 'numeric', month: 'long', day: 'numeric', hour: '2-digit', minute: '2-digit' });

export const refresh = () => window.dispatchEvent(new Event('app:refresh'));

export function navigate(hash) {
  if (location.hash === hash) refresh();
  else location.hash = hash;
}

export function initials(name) {
  return name.split(/\s+/).filter(Boolean).slice(0, 2).map(word => word[0]).join('').toUpperCase();
}

export function avatarColor(text) {
  let hash = 0;
  for (const ch of text) hash = (hash * 31 + ch.codePointAt(0)) % 997;
  return avatarColors[hash % avatarColors.length];
}

export function progress(raised, target, size = '') {
  const percent = target > 0 ? Math.min(100, (raised / target) * 100) : 0;
  const rounded = Math.round(percent);
  return `
    <div class="progress ${size}">
      <div class="progress-labels">
        <span><strong>${money(raised)}</strong> surinkta</span>
        <span>${rounded}% iš ${money(target)}</span>
      </div>
      <div class="progress-track" role="progressbar" aria-valuemin="0" aria-valuemax="100" aria-valuenow="${rounded}" aria-label="Surinkta ${rounded}%">
        <div class="progress-bar" style="--value:${percent}%"></div>
      </div>
    </div>`;
}

export function emptyState(title, text, action = '') {
  return `
    <div class="empty-state">
      <img src="img/empty.svg" alt="" width="160" height="120">
      <h3>${esc(title)}</h3>
      <p>${esc(text)}</p>
      ${action}
    </div>`;
}

export function toast(message, type = 'info') {
  const icons = { success: 'check', error: 'alert', info: 'info' };
  const element = document.createElement('div');
  element.className = `toast toast-${type}`;
  element.setAttribute('role', type === 'error' ? 'alert' : 'status');
  element.innerHTML = `${icon(icons[type])}<span>${esc(message)}</span>`;
  toastRegion.append(element);
  setTimeout(() => {
    element.classList.add('is-leaving');
    element.addEventListener('animationend', () => element.remove(), { once: true });
  }, 3500);
}

export function openModal(title, body, iconName = 'info', options = {}) {
  clearTimeout(closeTimer);
  dialog.classList.remove('is-closing');
  dialog.classList.toggle('modal-wide', Boolean(options.wide));
  dialog.innerHTML = `
    <div class="modal-inner">
      <header class="modal-header">
        <span class="modal-icon ${options.tone ?? ''}">${icon(iconName)}</span>
        <h2 id="modal-title">${esc(title)}</h2>
        <button type="button" class="icon-btn" data-close aria-label="Uždaryti">${icon('x')}</button>
      </header>
      <div class="modal-body">${body}</div>
    </div>`;
  if (!dialog.open) dialog.showModal();
  const first = dialog.querySelector('.modal-body .control, .modal-body .btn');
  first?.focus();
  return dialog;
}

export function closeModal() {
  if (!dialog.open || dialog.classList.contains('is-closing')) return;
  dialog.classList.add('is-closing');
  closeTimer = setTimeout(() => {
    dialog.close();
    dialog.classList.remove('is-closing');
  }, 180);
}

dialog.addEventListener('cancel', event => {
  event.preventDefault();
  closeModal();
});

dialog.addEventListener('click', event => {
  if (event.target === dialog || event.target.closest('[data-close]')) closeModal();
});

export function confirmDialog({ title, text, confirmText = 'Ištrinti' }) {
  return new Promise(resolve => {
    const modal = openModal(title, `
      <p class="confirm-text">${text}</p>
      <div class="form-actions">
        <button type="button" class="btn btn-secondary" data-close>Atšaukti</button>
        <button type="button" class="btn btn-danger" data-confirm>${icon('trash')} ${esc(confirmText)}</button>
      </div>`, 'alert', { tone: 'danger' });
    modal.querySelector('[data-confirm]').addEventListener('click', () => {
      resolve(true);
      closeModal();
    });
    modal.addEventListener('close', () => resolve(false), { once: true });
  });
}

export function field(id, label, control, hint = '') {
  return `
    <div class="field">
      <label for="f-${id}">${label}</label>
      ${control}
      ${hint ? `<small class="field-hint">${hint}</small>` : ''}
      <small class="field-error" id="e-${id}"></small>
    </div>`;
}

export function formActions(submitText = 'Išsaugoti') {
  return `
    <div class="form-actions">
      <button type="button" class="btn btn-secondary" data-close>Atšaukti</button>
      <button type="submit" class="btn btn-primary">${icon('check')} ${esc(submitText)}</button>
    </div>`;
}

function setFieldError(form, name, message) {
  const control = form.elements.namedItem(name);
  const wrapper = control?.closest?.('.field');
  if (!wrapper) return false;
  const error = wrapper.querySelector('.field-error');
  wrapper.classList.add('has-error');
  error.innerHTML = `${icon('alert')}<span>${esc(message)}</span>`;
  control.setAttribute('aria-invalid', 'true');
  control.setAttribute('aria-describedby', error.id);
  return true;
}

function clearErrors(form) {
  form.querySelectorAll('.has-error').forEach(element => element.classList.remove('has-error'));
  form.querySelectorAll('[aria-invalid]').forEach(element => element.removeAttribute('aria-invalid'));
  const alert = form.querySelector('.form-alert');
  if (alert) alert.hidden = true;
}

function validationMessage(control) {
  const v = control.validity;
  if (v.customError) return control.validationMessage;
  if (v.valueMissing) return control.type === 'checkbox' ? 'Pažymėkite šį laukelį.' : 'Šis laukas privalomas.';
  if (v.tooShort) return `Per trumpa: reikia bent ${control.minLength} simbolių.`;
  if (v.tooLong) return `Per ilga: daugiausia ${control.maxLength} simbolių.`;
  if (v.rangeUnderflow) return `Mažiausia leistina reikšmė – ${control.min}.`;
  if (v.rangeOverflow) return `Didžiausia leistina reikšmė – ${control.max}.`;
  if (v.badInput || v.stepMismatch) return 'Įveskite teisingą skaičių.';
  if (v.patternMismatch) return 'Netinkamas formatas.';
  return 'Netinkama reikšmė.';
}

function validateForm(form) {
  let firstInvalid = null;
  for (const control of form.elements) {
    if (!control.name || !control.willValidate || control.checkValidity()) continue;
    setFieldError(form, control.name, validationMessage(control));
    firstInvalid ??= control;
  }
  firstInvalid?.focus();
  return !firstInvalid;
}

function showServerErrors(form, error) {
  let shown = false;
  for (const [key, messages] of Object.entries(error.errors ?? {})) {
    const name = key.replace(/^\$\.?/, '');
    const camel = name.charAt(0).toLowerCase() + name.slice(1);
    if (camel && setFieldError(form, camel, [].concat(messages).join(' '))) shown = true;
  }
  if (shown) return;
  const alert = form.querySelector('.form-alert');
  if (alert) {
    alert.innerHTML = `${icon('alert')}<span>${esc(error.message)}</span>`;
    alert.hidden = false;
  } else {
    toast(error.message, 'error');
  }
}

export function bindForm(form, onSubmit) {
  form.addEventListener('input', event => {
    const wrapper = event.target.closest('.field');
    if (wrapper?.classList.contains('has-error')) {
      wrapper.classList.remove('has-error');
      event.target.removeAttribute('aria-invalid');
    }
  });

  form.addEventListener('submit', async event => {
    event.preventDefault();
    clearErrors(form);
    if (!validateForm(form)) return;

    const button = form.querySelector('[type=submit]');
    button.disabled = true;
    button.classList.add('is-loading');
    try {
      await onSubmit(Object.fromEntries(new FormData(form)));
    } catch (error) {
      showServerErrors(form, error instanceof ApiError ? error : new ApiError(0));
    } finally {
      button.disabled = false;
      button.classList.remove('is-loading');
    }
  });
}
