import React, { useEffect, useState } from 'react'
import api from '../lib/api'

export default function AdminReportsPage() {
  const [dashboard, setDashboard] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => {
    api.get('/admin/dashboard')
      .then((response) => setDashboard(response.data))
      .catch((err) => setError(err.response?.data?.message || 'Unable to load reports'))
  }, [])

  return (
    <div className="space-y-6">
      <div>
        <p className="text-sm uppercase tracking-[0.25em] text-slate-500">Admin reports</p>
        <h1 className="mt-2 text-3xl font-semibold text-slate-950">Sales and inventory report summary</h1>
      </div>

      {error ? <div className="rounded-xl bg-red-50 px-4 py-3 text-sm text-red-700">{error}</div> : null}

      <div className="grid gap-4 md:grid-cols-3">
        <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <p className="text-sm text-slate-500">Revenue</p>
          <h3 className="mt-2 text-3xl font-semibold text-slate-900">{dashboard ? `$${dashboard.revenue.toFixed(2)}` : '--'}</h3>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <p className="text-sm text-slate-500">Orders</p>
          <h3 className="mt-2 text-3xl font-semibold text-slate-900">{dashboard?.totalOrders ?? '--'}</h3>
        </div>
        <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <p className="text-sm text-slate-500">Users</p>
          <h3 className="mt-2 text-3xl font-semibold text-slate-900">{dashboard?.totalUsers ?? '--'}</h3>
        </div>
      </div>

      <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
        <h2 className="text-lg font-semibold text-slate-900">Monthly sales trend</h2>
        <div className="mt-4 grid gap-3 lg:grid-cols-3">
          {(dashboard?.monthlySales || []).map((item) => (
            <div key={item.month} className="rounded-xl bg-slate-50 p-4">
              <p className="text-sm text-slate-500">{item.month}</p>
              <p className="mt-2 text-2xl font-semibold text-slate-900">${item.revenue.toFixed(2)}</p>
              <p className="mt-1 text-sm text-slate-500">{item.orders} orders</p>
            </div>
          ))}
          {!dashboard?.monthlySales?.length ? <p className="text-sm text-slate-500">No sales aggregation yet.</p> : null}
        </div>
      </section>
    </div>
  )
}
