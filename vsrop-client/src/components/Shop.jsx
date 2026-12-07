import { useEffect, useState } from 'react'

const price = new Intl.NumberFormat('ru-RU', { style: 'currency', currency: 'RUB' })
const pageSize = 8

function groupLines(lines) {
  const groups = new Map()
  for (const line of lines) {
    const current = groups.get(line.productId)
    if (current) current.quantity += line.quantity
    else groups.set(line.productId, { ...line })
  }
  return [...groups.values()]
}

export default function Shop({ token, call }) {
  const [lines, setLines] = useState(null)
  const [products, setProducts] = useState([])
  const [total, setTotal] = useState(0)
  const [page, setPage] = useState(1)
  const [refresh, setRefresh] = useState(0)
  const [loading, setLoading] = useState(true)
  const [busy, setBusy] = useState(false)
  const [catalogError, setCatalogError] = useState('')
  const [cartError, setCartError] = useState('')

  useEffect(() => {
    let active = true
    setLoading(true)
    call('Каталог', '/api/Products?page=' + page + '&pageSize=' + pageSize + '&api-version=1.0').then(r => {
      if (!active) return
      setProducts(r.ok ? r.data : [])
      setTotal(r.totalCount || 0)
      setCatalogError(r.ok ? '' : r.message)
      setLoading(false)
    })
    return () => { active = false }
  }, [page, refresh, call])

  useEffect(() => {
    let active = true
    call('Моя корзина', '/api/cart', { token }).then(r => {
      if (!active) return
      setLines(r.ok ? groupLines(r.data) : null)
      setCartError(r.ok ? '' : r.message)
    })
    return () => { active = false }
  }, [token, refresh, call])

  async function change(productId, quantity) {
    setBusy(true)
    try {
      const result = await call('Количество в корзине', '/api/cart/items/' + productId,
        { token, method: 'PUT', body: { quantity } })
      const cart = await call('Моя корзина', '/api/cart', { token })
      setLines(cart.ok ? groupLines(cart.data) : null)
      setCartError([result.message, cart.message].filter(Boolean).join(' · '))
    } finally {
      setBusy(false)
    }
  }

  const count = lines?.reduce((sum, line) => sum + line.quantity, 0) || 0
  const sum = lines?.reduce((value, line) => value + line.product.price * line.quantity, 0) || 0
  const locked = busy || lines === null
  return (
    <div className="store wide">
      <section className="card">
        <h2>Каталог одежды</h2>
        {loading ? <p>Загрузка каталога…</p> : catalogError ? <p role="alert">{catalogError}</p> :
          products.length === 0 && <p className="muted">В каталоге пока нет товаров.</p>}
        {!loading && products.map(product => {
          const inCart = lines?.find(line => line.productId === product.id)?.quantity || 0
          return <article className="shop-line" key={product.id}>
            <div><strong>{product.productName}</strong>
              <p className="muted">{[product.size, product.color].filter(Boolean).join(' · ')} · В наличии {product.stockQuantity}</p>
            </div>
            <div className="shop-actions"><span>{price.format(product.price)}</span>
              <button disabled={locked || inCart >= product.stockQuantity} onClick={() => change(product.id, inCart + 1)}>
                {product.stockQuantity === 0 ? 'Нет в наличии' : 'В корзину'}
              </button></div>
          </article>
        })}
        {(page > 1 || total > pageSize) && <nav className="shop-actions" aria-label="Страницы каталога">
          <button className="ghost" disabled={loading || page === 1} onClick={() => setPage(page - 1)}>Назад</button>
          <span>{page} / {Math.max(page, Math.ceil(total / pageSize))}</span>
          <button className="ghost" disabled={loading || page * pageSize >= total} onClick={() => setPage(page + 1)}>Далее</button>
        </nav>}
      </section>
      <section className="card" aria-busy={busy}>
        <h2>Моя корзина{count > 0 && ' · ' + count}</h2>
        {cartError && <p role="alert" className="result fail">{cartError}</p>}
        {lines === null && !cartError && <p>Загрузка корзины…</p>}
        {lines?.length === 0 && <p className="muted">Корзина пуста. Добавьте товар из каталога.</p>}
        {lines?.map(({ productId, product, quantity }) => <article className="cart-line" key={productId}>
          <strong>{product.productName}</strong>
          <p className="muted">{[product.size, product.color, price.format(product.price) + ' за шт.'].filter(Boolean).join(' · ')}</p>
          <div className="shop-actions">
            <button className="ghost small" aria-label={'Уменьшить количество: ' + product.productName} disabled={busy} onClick={() => change(productId, quantity - 1)}>−</button>
            <span>{quantity}</span>
            <button className="ghost small" aria-label={'Увеличить количество: ' + product.productName} disabled={busy || quantity >= product.stockQuantity} onClick={() => change(productId, quantity + 1)}>+</button>
            <button className="ghost small" disabled={busy} onClick={() => change(productId, 0)}>Удалить</button>
          </div>
        </article>)}
        {count > 0 && <p className="cart-total"><span>Итого</span><strong>{price.format(sum)}</strong></p>}
        {(cartError || catalogError) && <button className="ghost" disabled={busy} onClick={() => setRefresh(n => n + 1)}>Обновить</button>}
      </section>
    </div>
  )
}
