export const API_URL = import.meta.env.VITE_API_URL

const TOKEN_KEY = 'vsrop.token'

export const tokenStorage = {
  load: () => JSON.parse(localStorage.getItem(TOKEN_KEY) ?? 'null'),
  save: (token) => localStorage.setItem(TOKEN_KEY, JSON.stringify(token)),
  clear: () => localStorage.removeItem(TOKEN_KEY),
}

export function decodeJwt(accessToken) {
  const payload = accessToken.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
  const bytes = Uint8Array.from(atob(payload), (c) => c.charCodeAt(0))
  return JSON.parse(new TextDecoder().decode(bytes))
}

export async function apiRequest(path, { method = 'GET', body, token } = {}) {
  const headers = {}
  if (body !== undefined) headers['Content-Type'] = 'application/json'
  if (token) headers.Authorization = `Bearer ${token}`

  let response
  try {
    response = await fetch(API_URL + path, {
      method,
      headers,
      body: body === undefined ? undefined : JSON.stringify(body),
    })
  } catch {
    return {
      ok: false,
      status: 'Сеть / CORS',
      data: null,
      message: `Браузер заблокировал ответ: origin ${window.location.origin} не разрешён политикой CORS (или API недоступен)`,
    }
  }

  const text = await response.text()
  let data = null
  if (text) {
    try { data = JSON.parse(text) } catch { data = { detail: response.statusText } }
  }
  const retryAfter = response.headers.get('Retry-After')

  return {
    ok: response.ok,
    status: response.status,
    data,
    retryAfter,
    totalCount: Number(response.headers.get('X-Total-Count')),
    message: response.ok ? null : data?.detail ?? data?.title ?? response.statusText,
  }
}

