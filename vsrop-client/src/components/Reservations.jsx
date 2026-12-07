import { useEffect, useState } from 'react'

export default function Reservations({ userId, token, call }) {
  const [products, setProducts] = useState([])
  const [items, setItems] = useState([])
  const [productId, setProductId] = useState('')
  const [quantity, setQuantity] = useState(1)
  const [foreignId, setForeignId] = useState('')
  const [message, setMessage] = useState(null)

  async function loadMine() {
    const response = await call('Мои резервирования', '/api/Reservations/my?PageSize=20', { token })
    if (response.ok) setItems(response.data)
  }

  async function loadProducts() {
    const response = await call('Каталог (без токена)', '/api/Products?PageSize=20&api-version=1.0')
    if (!response.ok) return
    setProducts(response.data)
    setProductId((current) => current || String(response.data[0]?.id ?? ''))
  }

  async function reload() {
    await loadMine()
    await loadProducts()
  }

  useEffect(() => {
    loadProducts()
    loadMine()
  }, [token])

  function report(response, success) {
    setMessage(response.ok ? { ok: true, text: success } : { ok: false, status: response.status, text: response.message })
  }

  async function reserve(e) {
    e.preventDefault()
    const body = { productId: Number(productId), userId, quantity: Number(quantity) }
    const response = await call('Резервирование', '/api/Reservations', { method: 'POST', body, token })
    report(response, 'Товар зарезервирован')
    if (response.ok) reload()
  }

  async function cancel(id, label = 'Отмена резервирования') {
    const response = await call(label, `/api/Reservations/${id}/cancel`, { method: 'POST', token })
    report(response, `Резервирование ${id} отменено`)
    if (response.ok) reload()
  }

  return (
    <section className="card wide">
      <h2>Резервирование товаров</h2>
      <form className="row" onSubmit={reserve}>
        <select value={productId} onChange={(e) => setProductId(e.target.value)}>
          {products.map((p) => (
            <option key={p.id} value={p.id}>
              {p.productName} — {p.price} ₽ (на складе {p.stockQuantity})
            </option>
          ))}
        </select>
        <input type="number" min="1" value={quantity} onChange={(e) => setQuantity(e.target.value)} />
        <button type="submit">Зарезервировать</button>
      </form>

      <form
        className="row"
        onSubmit={(e) => {
          e.preventDefault()
          cancel(foreignId, 'Отмена по id')
        }}
      >
        <input placeholder="id любого резервирования" value={foreignId} onChange={(e) => setForeignId(e.target.value)} required />
        <button type="submit" className="warn">Отменить по id</button>
      </form>

      {message && (
        <div className={`result ${message.ok ? 'ok' : 'fail'}`}>
          {!message.ok && <span className="status">{message.status}</span>} {message.text}
        </div>
      )}

      <table>
        <thead>
          <tr>
            <th>id</th>
            <th>Товар</th>
            <th>Кол-во</th>
            <th>Создано</th>
            <th>Статус</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          {items.map((r) => (
            <tr key={r.id}>
              <td>{r.id}</td>
              <td>{r.product?.productName}</td>
              <td>{r.quantity}</td>
              <td>{new Date(r.reservedAt.endsWith('Z') ? r.reservedAt : r.reservedAt + 'Z').toLocaleString()}</td>
              <td>{r.isActive ? 'активно' : 'отменено'}</td>
              <td>{r.isActive && <button className="small" onClick={() => cancel(r.id)}>Отменить</button>}</td>
            </tr>
          ))}
          {items.length === 0 && (
            <tr>
              <td colSpan="6" className="muted">Резервирований нет</td>
            </tr>
          )}
        </tbody>
      </table>
    </section>
  )
}
