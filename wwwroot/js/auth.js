const STORAGE_KEY = 'investavimas.token';

function decodePayload(token) {
  try {
    const part = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
    const bytes = Uint8Array.from(atob(part), ch => ch.charCodeAt(0));
    return JSON.parse(new TextDecoder().decode(bytes));
  } catch {
    return null;
  }
}

export function getSession() {
  const token = localStorage.getItem(STORAGE_KEY);
  if (!token) return null;

  const payload = decodePayload(token);
  if (!payload || payload.exp * 1000 <= Date.now()) {
    localStorage.removeItem(STORAGE_KEY);
    return null;
  }

  return {
    token,
    userId: Number(payload.sub),
    userName: payload.name,
    role: payload.role
  };
}

export const getToken = () => getSession()?.token ?? null;

export const saveSession = token => localStorage.setItem(STORAGE_KEY, token);

export const clearSession = () => localStorage.removeItem(STORAGE_KEY);

export const isAdmin = () => getSession()?.role === 'Admin';

export function canModify(investment) {
  const session = getSession();
  if (!session) return false;
  return session.role === 'Admin' || (investment.userId != null && investment.userId === session.userId);
}
