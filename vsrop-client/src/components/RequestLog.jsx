function statusClass(status) {
  if (status === 'Сеть / CORS') return 'cors'
  if (status < 300) return 'ok'
  if (status === 429) return 'limit'
  return 'fail'
}

export default function RequestLog({ items }) {
  return (
    <section className="card log">
      <h2>Журнал запросов</h2>
      {items.length === 0 && <p className="muted">Запросов пока не было</p>}
      <ul>
        {items.map((item) => (
          <li key={item.id}>
            <span className="time">{item.time.toLocaleTimeString()}</span>
            <span className={`badge ${statusClass(item.status)}`}>{item.status}</span>
            <span className="method">{item.method}</span>
            <code>{item.path}</code>
            <span className="label">{item.label}</span>
            {item.message && <span className="msg">{item.message}</span>}
          </li>
        ))}
      </ul>
    </section>
  )
}
