import { useCallback, useEffect, useState } from 'react'
import { API_URL, apiRequest, decodeJwt, tokenStorage } from './api.js'
import LoginForm from './components/LoginForm.jsx'
import RequestLog from './components/RequestLog.jsx'
import Shop from './components/Shop.jsx'
import Reservations from './components/Reservations.jsx'

export default function App() {
  const [session, setSession] = useState(tokenStorage.load)
  const [profileId, setProfileId] = useState('')
  const [log, setLog] = useState([])
  const [result, setResult] = useState(null)

  const token = session?.accessToken
  const claims = token ? decodeJwt(token) : null

  const call = useCallback(async (label, path, options = {}) => {
    const response = await apiRequest(path, options)
    setLog((items) => [
      { id: crypto.randomUUID(), time: new Date(), label, method: options.method ?? 'GET', path, ...response },
      ...items,
    ])
    return response
  }, [])

  async function authenticate(username, password, email) {
    const registering = email !== undefined
    const response = await call(registering ? 'Регистрация' : 'Вход', registering ? '/api/Auth/register' : '/api/Auth/login', {
      method: 'POST', body: { username, password, email },
    })
    if (response.ok) {
      tokenStorage.save(response.data)
      setSession(response.data)
      setProfileId(String(response.data.userId))
      await show('Мой профиль', '/api/Auth/me', { token: response.data.accessToken })
    }
    return response
  }

  function logout() {
    tokenStorage.clear()
    setSession(null)
    setResult(null)
  }

  async function show(label, path, options) {
    const response = await call(label, path, options)
    setResult({ label, ...response })
  }

  useEffect(() => {
    if (session && new Date(session.expiresAt) < new Date()) logout()
  }, [session])

  return (
    <div className="page">
      <header className="top">
        <div>
          <h1>VSROP · клиент API</h1>
          <p className="muted">
            Фронтенд: <code>{window.location.origin}</code> → API: <code>{API_URL}</code>
          </p>
        </div>
        {session && (
          <div className="who">
            <span className={`role ${session.role === 'Администратор' ? 'admin' : ''}`}>{session.role}</span>
            <b>{session.username}</b>
            <button className="ghost" onClick={logout}>Выйти</button>
          </div>
        )}
      </header>

      {!session ? (
        <LoginForm onLogin={authenticate} />
      ) : (
        <main className="grid">
          <Shop key={token} token={token} call={call} />
          <section className="card">
            <h2>Токен</h2>
            <p className="muted">Сохранён в localStorage, действует до {new Date(session.expiresAt).toLocaleTimeString()}</p>
            <pre className="claims">{JSON.stringify(claims, null, 2)}</pre>
          </section>

          <section className="card">
            <h2>Проверка доступа</h2>
            <div className="buttons">
              <button onClick={() => show('Мой профиль', '/api/Auth/me', { token })}>Мой профиль</button>
              <button onClick={() => show('Все пользователи', '/api/Users?PageSize=5', { token })}>
                Все пользователи <small>только админ</small>
              </button>
              <label>ID профиля<input type="number" min="1" value={profileId} onChange={(e) => setProfileId(e.target.value)} /></label>
              <button disabled={!/^[1-9]\d*$/.test(profileId)} onClick={() => show('Профиль по ID', '/api/Users/' + profileId, { token })}>
                Открыть профиль <small>владелец или администратор</small>
              </button>
              <button className="warn" onClick={() => show('Без токена', '/api/Auth/me')}>Запрос без токена</button>
              <button className="warn" onClick={() => show('Испорченный токен', '/api/Auth/me', { token: token + 'x' })}>
                Испорченный токен
              </button>
            </div>
            {result && <ResultBox result={result} />}
          </section>

          <Reservations userId={session.userId} token={token} call={call} />
        </main>
      )}

      <RequestLog items={log} />
    </div>
  )
}

function ResultBox({ result }) {
  return (
    <div className={`result ${result.ok ? 'ok' : 'fail'}`}>
      <div className="result-head">
        <span className="status">{result.status}</span> {result.label}
      </div>
      {result.ok ? (
        <pre>{JSON.stringify(result.data, null, 2)}</pre>
      ) : (
        <p>{result.message}</p>
      )}
    </div>
  )
}

