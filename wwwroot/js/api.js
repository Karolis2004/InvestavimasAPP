import { getToken, clearSession } from './auth.js';

const genericMessages = {
  0: 'Nepavyko susisiekti su serveriu.',
  401: 'Reikia prisijungti.',
  403: 'Neturite teisių šiam veiksmui.',
  404: 'Įrašas nerastas.',
  500: 'Serverio klaida. Bandykite vėliau.'
};

const defaultTitles = ['Unauthorized', 'Forbidden', 'Not Found', 'Internal Server Error', 'An error occurred while processing your request.'];

export class ApiError extends Error {
  constructor(status, problem) {
    const title = problem?.title;
    super(title && !defaultTitles.includes(title) ? title : genericMessages[status] ?? `Klaida (${status}).`);
    this.status = status;
    this.errors = problem?.errors ?? {};
  }
}

async function request(path, method = 'GET', body) {
  const headers = { Accept: 'application/json' };
  const token = getToken();
  if (token) headers.Authorization = `Bearer ${token}`;
  if (body !== undefined) headers['Content-Type'] = 'application/json';

  let response;
  try {
    response = await fetch(`api${path}`, {
      method,
      headers,
      body: body === undefined ? undefined : JSON.stringify(body)
    });
  } catch {
    throw new ApiError(0);
  }

  if (response.status === 204) return null;

  const contentType = response.headers.get('content-type') ?? '';
  const data = contentType.includes('json') ? await response.json() : null;

  if (!response.ok) {
    if (response.status === 401 && token) {
      clearSession();
      window.dispatchEvent(new Event('session-expired'));
    }
    throw new ApiError(response.status, data);
  }

  return data;
}

export const AuthApi = {
  login: dto => request('/auth/login', 'POST', dto),
  register: dto => request('/auth/register', 'POST', dto)
};

export const Companies = {
  list: () => request('/companies'),
  get: id => request(`/companies/${id}`),
  create: dto => request('/companies', 'POST', dto),
  update: (id, dto) => request(`/companies/${id}`, 'PUT', dto),
  remove: id => request(`/companies/${id}`, 'DELETE')
};

export const Rounds = {
  list: companyId => request(`/companies/${companyId}/rounds`),
  get: (companyId, roundId) => request(`/companies/${companyId}/rounds/${roundId}`),
  create: (companyId, dto) => request(`/companies/${companyId}/rounds`, 'POST', dto),
  update: (companyId, roundId, dto) => request(`/companies/${companyId}/rounds/${roundId}`, 'PUT', dto),
  remove: (companyId, roundId) => request(`/companies/${companyId}/rounds/${roundId}`, 'DELETE')
};

export const Investments = {
  list: (companyId, roundId) => request(`/companies/${companyId}/rounds/${roundId}/investments`),
  create: (companyId, roundId, dto) => request(`/companies/${companyId}/rounds/${roundId}/investments`, 'POST', dto),
  update: (companyId, roundId, id, dto) => request(`/companies/${companyId}/rounds/${roundId}/investments/${id}`, 'PUT', dto),
  remove: (companyId, roundId, id) => request(`/companies/${companyId}/rounds/${roundId}/investments/${id}`, 'DELETE')
};
