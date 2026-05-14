import React, { useEffect, useState } from 'react'
import api from '../lib/api'

const statCard = (label, value, hint) => (
  <div className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
    <p className="text-sm text-slate-500">{label}</p>
    <h3 className="mt-3 text-3xl font-semibold text-slate-900">{value}</h3>
    {hint ? <p className="mt-2 text-sm text-slate-500">{hint}</p> : null}
  </div>
)

export default function AdminDashboardPage() {
  const [dashboard, setDashboard] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => {
    api
      .get('/admin/dashboard')
      .then((response) => setDashboard(response.data))
      .catch((err) => setError(err.response?.data?.message || 'Unable to load dashboard'))
  }, [])

  return (
    <div className="space-y-6">
      <div>
        <p className="text-sm uppercase tracking-[0.25em] text-slate-500">Admin dashboard</p>
        <h1 className="mt-2 text-3xl font-semibold text-slate-950">Business overview</h1>
      </div>

      {error ? <div className="rounded-xl bg-red-50 px-4 py-3 text-sm text-red-700">{error}</div> : null}

      <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-4">
        {statCard('Total users', dashboard?.totalUsers ?? '--', 'Registered accounts in the system')}
        {statCard('Total orders', dashboard?.totalOrders ?? '--', 'All non-deleted orders')}
        {statCard('Revenue', dashboard ? `$${dashboard.revenue.toFixed(2)}` : '--', 'Gross order revenue')}
        {statCard('Top product', dashboard?.topSellingProducts?.[0]?.productName ?? '--', 'Best-selling item by quantity')}
      </div>

      <div className="grid gap-6 xl:grid-cols-2">
        <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <h2 className="text-lg font-semibold text-slate-900">Top selling products</h2>
          <div className="mt-4 space-y-3">
            {(dashboard?.topSellingProducts || []).map((item) => (
              <div key={item.productId} className="flex items-center justify-between rounded-xl bg-slate-50 px-4 py-3">
                <div>
                  <p className="font-medium text-slate-900">{item.productName}</p>
                  <p className="text-xs text-slate-500">Product #{item.productId}</p>
                </div>
                <div className="text-right text-sm">
                  <p className="font-semibold text-slate-900">{item.quantitySold} sold</p>
                  <p className="text-slate-500">${item.revenue.toFixed(2)}</p>
                </div>
              </div>
            ))}
            {!dashboard?.topSellingProducts?.length ? <p className="text-sm text-slate-500">No sales data yet.</p> : null}
          </div>
        </section>

        <section className="rounded-2xl border border-slate-200 bg-white p-5 shadow-sm">
          <h2 className="text-lg font-semibold text-slate-900">Monthly sales</h2>
          <div className="mt-4 space-y-3">
            {(dashboard?.monthlySales || []).map((item) => (
              <div key={item.month} className="flex items-center justify-between rounded-xl bg-slate-50 px-4 py-3">
                <div>
                  <p className="font-medium text-slate-900">{item.month}</p>
                  <p className="text-xs text-slate-500">{item.orders} orders</p>
                </div>
                <p className="font-semibold text-slate-900">${item.revenue.toFixed(2)}</p>
              </div>
            ))}
            {!dashboard?.monthlySales?.length ? <p className="text-sm text-slate-500">No monthly aggregation available yet.</p> : null}
          </div>
        </section>
      </div>
    </div>
  )
}
