import { useEffect, useState } from 'react'

export default function LoginForm({ onLogin }) {
  const [registering, setRegistering] = useState(false)
  const [email, setEmail] = useState('')
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState(null)
  const [busy, setBusy] = useState(false)
  const [waitSeconds, setWaitSeconds] = useState(0)

  useEffect(() => {
    if (waitSeconds <= 0) return
    const timer = setTimeout(() => setWaitSeconds((s) => s - 1), 1000)
    return () => clearTimeout(timer)
  }, [waitSeconds])

  async function submit(e) {
    e.preventDefault()
    setBusy(true)
    const response = await onLogin(username, password, registering ? email : undefined)
    setBusy(false)
    if (response.ok) return
    setError({ status: response.status, message: response.message })
    if (response.status === 429) setWaitSeconds(Number(response.retryAfter ?? 60))
  }

  return (
    <form className="card login" onSubmit={submit}>
      <h2>{registering ? 'Регистрация покупателя' : 'Вход'}</h2>
      {registering && <label>Email<input type="email" autoComplete="email" required maxLength={100} value={email} onChange={(e) => setEmail(e.target.value)} /></label>}
      <label>
        Логин
        <input value={username} onChange={(e) => setUsername(e.target.value)} autoComplete="username" required />
      </label>
      <label>
        Пароль
        <input
          type="password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          minLength={registering ? 6 : undefined}
          autoComplete={registering ? 'new-password' : 'current-password'}
          required
        />
      </label>
      <button type="submit" disabled={busy || (!registering && waitSeconds > 0)}>
        {registering ? 'Зарегистрироваться' : waitSeconds > 0 ? `Подождите ${waitSeconds} с` : 'Войти'}
      </button>
      <button className="ghost" type="button" disabled={busy} onClick={() => { setRegistering(!registering); setError(null) }}>
        {registering ? 'Уже есть аккаунт? Войти' : 'Создать аккаунт'}
      </button>
      {error && (
        <div className="result fail">
          <div className="result-head">
            <span className="status">{error.status}</span> {registering ? 'Регистрация не выполнена' : 'Вход не выполнен'}
          </div>
          <p>{error.message}</p>
        </div>
      )}
    </form>
  )
}
