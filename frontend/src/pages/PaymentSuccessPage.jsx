import React from 'react'
import { Link, useLocation } from 'react-router-dom'

export default function PaymentSuccessPage() {
  const location = useLocation()
  const searchParams = new URLSearchParams(location.search)
  const transactionId = searchParams.get('transactionId')

  return (
    <div className="flex min-h-screen items-center justify-center bg-slate-50 px-4">
      <div className="max-w-xl rounded-3xl border border-emerald-200 bg-white p-8 text-center shadow-sm">
        <div className="mx-auto flex h-16 w-16 items-center justify-center rounded-full bg-emerald-100 text-2xl text-emerald-600">
          ✓
        </div>
        <h1 className="mt-5 text-3xl font-semibold text-slate-900">Payment successful</h1>
        <p className="mt-3 text-slate-600">
          Your order payment has been completed.
          {transactionId ? <span className="block mt-2 text-sm text-slate-500">Transaction: {transactionId}</span> : null}
        </p>
        <div className="mt-8 flex justify-center gap-3">
          <Link to="/orders" className="rounded-xl bg-slate-900 px-5 py-3 text-sm font-semibold text-white">
            View orders
          </Link>
          <Link to="/products" className="rounded-xl border border-slate-300 px-5 py-3 text-sm font-semibold text-slate-700">
            Continue shopping
          </Link>
        </div>
      </div>
    </div>
  )
}
