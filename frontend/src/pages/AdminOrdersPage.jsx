import React, { useEffect, useMemo, useState } from 'react'
import api from '../lib/api'

const statusOptions = ['Pending', 'Confirmed', 'Processing', 'Shipped', 'Delivered', 'Cancelled']

export default function AdminOrdersPage() {
  const [orders, setOrders] = useState([])
  const [selectedOrderId, setSelectedOrderId] = useState('')
  const [status, setStatus] = useState('Processing')
  const [note, setNote] = useState('')
  const [history, setHistory] = useState([])
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')

  const selectedOrder = useMemo(
    () => orders.find((order) => String(order.id) === String(selectedOrderId)),
    [orders, selectedOrderId]
  )

  const loadOrders = () => {
    api.get('/admin/orders').then((response) => {
      setOrders(response.data)
      if (!selectedOrderId && response.data?.length) {
        setSelectedOrderId(response.data[0].id)
      }
    }).catch((err) => setError(err.response?.data?.message || 'Unable to load orders'))
  }

  const loadHistory = (orderId) => {
    if (!orderId) return
    api.get(`/orders/${orderId}/history`).then((response) => setHistory(response.data)).catch(() => setHistory([]))
  }

  useEffect(() => {
    loadOrders()
  }, [])

  useEffect(() => {
    loadHistory(selectedOrderId)
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [selectedOrderId])

  const updateStatus = async () => {
    if (!selectedOrderId) return
    setError('')
    setMessage('')
    try {
      await api.put(`/admin/orders/${selectedOrderId}/status`, { status, note })
      setMessage('Order status updated successfully.')
      loadOrders()
      loadHistory(selectedOrderId)
    } catch (err) {
      setError(err.response?.data?.message || 'Unable to update order status')
    }
  }

  return (
    <div className="space-y-6">
      <div>
        <p className="text-sm uppercase tracking-[0.25em] text-slate-500">Admin orders</p>
        <h1 className="mt-2 text-3xl font-semibold text-slate-950">Order management</h1>
      </div>

      {error ? <div className="rounded-xl bg-red-50 px-4 py-3 text-sm text-red-700">{error}</div> : null}
      {message ? <div className="rounded-xl bg-emerald-50 px-4 py-3 text-sm text-emerald-700">{message}</div> : null}

      <div className="grid gap-6 xl:grid-cols-[1.5fr_1fr]">
        <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <h2 className="text-lg font-semibold text-slate-900">Orders</h2>
          <div className="mt-4 space-y-3">
            {orders.map((order) => (
              <button
                key={order.id}
                onClick={() => setSelectedOrderId(order.id)}
                className={`w-full rounded-xl border px-4 py-4 text-left transition ${String(selectedOrderId) === String(order.id) ? 'border-slate-900 bg-slate-900 text-white' : 'border-slate-200 bg-slate-50 text-slate-900 hover:bg-slate-100'}`}
              >
                <div className="flex items-center justify-between gap-4">
                  <div>
                    <p className="font-semibold">{order.orderNumber}</p>
                    <p className="text-sm opacity-80">{order.customerName || order.customerEmail}</p>
                  </div>
                  <div className="text-right">
                    <p className="font-semibold">${order.totalAmount.toFixed(2)}</p>
                    <p className="text-sm opacity-80">{order.status}</p>
                  </div>
                </div>
              </button>
            ))}
            {!orders.length ? <p className="text-sm text-slate-500">No orders available.</p> : null}
          </div>
        </section>

        <section className="space-y-6">
          <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
            <h2 className="text-lg font-semibold text-slate-900">Update status</h2>
            <div className="mt-4 space-y-4">
              <div>
                <label className="mb-1 block text-sm font-medium text-slate-700">Selected order</label>
                <p className="rounded-xl bg-slate-50 px-4 py-3 text-sm text-slate-600">{selectedOrder?.orderNumber || 'Choose an order'}</p>
              </div>
              <div>
                <label className="mb-1 block text-sm font-medium text-slate-700">Status</label>
                <select value={status} onChange={(e) => setStatus(e.target.value)} className="w-full rounded-xl border border-slate-300 px-4 py-3 text-sm">
                  {statusOptions.map((option) => <option key={option} value={option}>{option}</option>)}
                </select>
              </div>
              <div>
                <label className="mb-1 block text-sm font-medium text-slate-700">Note</label>
                <textarea value={note} onChange={(e) => setNote(e.target.value)} className="min-h-28 w-full rounded-xl border border-slate-300 px-4 py-3 text-sm" placeholder="Add a fulfillment or support note" />
              </div>
              <button onClick={updateStatus} className="w-full rounded-xl bg-slate-900 px-4 py-3 text-sm font-semibold text-white">Save status</button>
            </div>
          </div>

          <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
            <h2 className="text-lg font-semibold text-slate-900">Status history</h2>
            <div className="mt-4 space-y-3">
              {history.map((item) => (
                <div key={item.id} className="rounded-xl bg-slate-50 px-4 py-3">
                  <div className="flex items-center justify-between gap-4">
                    <p className="font-semibold text-slate-900">{item.status}</p>
                    <p className="text-xs text-slate-500">{new Date(item.changedAt).toLocaleString()}</p>
                  </div>
                  <p className="mt-1 text-sm text-slate-600">{item.note || 'No note provided'}</p>
                  <p className="mt-1 text-xs text-slate-500">By {item.changedByName || 'System'}</p>
                </div>
              ))}
              {!history.length ? <p className="text-sm text-slate-500">History will appear after an order is created or updated.</p> : null}
            </div>
          </div>
        </section>
      </div>
    </div>
  )
}
