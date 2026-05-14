import React, { useEffect, useMemo, useState } from 'react'
import { Elements } from '@stripe/react-stripe-js'
import { loadStripe } from '@stripe/stripe-js'
import { useNavigate, useParams, Link } from 'react-router-dom'
import api from '../lib/api'
import StripeCheckoutForm from '../components/StripeCheckoutForm'

export default function CheckoutPage() {
  const { orderId } = useParams()
  const navigate = useNavigate()
  const [tokenDraft, setTokenDraft] = useState(localStorage.getItem('accessToken') || '')
  const [session, setSession] = useState(null)
  const [loading, setLoading] = useState(false)
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')

  const stripePromise = useMemo(() => {
    if (!session?.publishableKey) return null
    return loadStripe(session.publishableKey)
  }, [session?.publishableKey])

  useEffect(() => {
    localStorage.setItem('accessToken', tokenDraft.trim())
  }, [tokenDraft])

  const createSession = async () => {
    if (!orderId) {
      setError('Missing order id in route.')
      return
    }

    setLoading(true)
    setError('')
    setMessage('')

    try {
      const response = await api.post(`/payments/create/${orderId}`)
      setSession(response.data)
      setMessage('Stripe payment session created successfully.')
    } catch (requestError) {
      setError(requestError.response?.data?.message || 'Unable to create payment session.')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    if (tokenDraft.trim()) {
      createSession()
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [orderId])

  const handleSuccess = (paymentIntent) => {
    setMessage(`Payment completed successfully. Transaction: ${paymentIntent.id}`)
    setSession((current) => current ? { ...current, status: 'Completed' } : current)
    navigate(`/payment-success?transactionId=${encodeURIComponent(paymentIntent.id)}`)
  }

  return (
    <div className="min-h-screen bg-gradient-to-b from-slate-50 via-white to-slate-100 px-4 py-10 text-slate-900">
      <div className="mx-auto flex max-w-5xl flex-col gap-8 lg:flex-row">
        <section className="flex-1 rounded-3xl border border-slate-200 bg-white p-6 shadow-sm">
          <div className="flex items-center justify-between gap-4">
            <div>
              <p className="text-sm uppercase tracking-[0.25em] text-slate-500">Checkout</p>
              <h1 className="mt-2 text-3xl font-semibold">Secure payment flow</h1>
            </div>
            <Link to="/products" className="text-sm font-medium text-slate-600 hover:text-slate-900">
              Back to products
            </Link>
          </div>

          <div className="mt-6 space-y-4 rounded-2xl bg-slate-50 p-4">
            <label className="block text-sm font-medium text-slate-700">Access Token</label>
            <textarea
              value={tokenDraft}
              onChange={(event) => setTokenDraft(event.target.value)}
              placeholder="Paste a JWT access token here for testing"
              className="min-h-28 w-full rounded-xl border border-slate-300 bg-white px-4 py-3 text-sm outline-none ring-0 placeholder:text-slate-400 focus:border-slate-500"
            />
            <p className="text-xs text-slate-500">
              The payment endpoint is protected. Store your JWT here to authorize the Stripe session call.
            </p>
            <button
              onClick={createSession}
              disabled={loading || !tokenDraft.trim()}
              className="inline-flex items-center justify-center rounded-xl bg-slate-900 px-4 py-3 text-sm font-semibold text-white transition hover:bg-slate-800 disabled:cursor-not-allowed disabled:bg-slate-400"
            >
              {loading ? 'Creating session...' : session ? 'Refresh payment session' : 'Create payment session'}
            </button>
          </div>

          <div className="mt-6 space-y-3">
            {message ? <div className="rounded-xl bg-emerald-50 px-4 py-3 text-sm text-emerald-700">{message}</div> : null}
            {error ? <div className="rounded-xl bg-red-50 px-4 py-3 text-sm text-red-700">{error}</div> : null}
          </div>

          {session && stripePromise ? (
            <div className="mt-6">
              <Elements stripe={stripePromise} options={{ clientSecret: session.clientSecret }}>
                <StripeCheckoutForm
                  clientSecret={session.clientSecret}
                  amount={session.amount}
                  currency={session.currency}
                  onSuccess={handleSuccess}
                />
              </Elements>
            </div>
          ) : null}
        </section>

        <aside className="w-full rounded-3xl border border-slate-200 bg-slate-900 p-6 text-white shadow-lg lg:max-w-md">
          <p className="text-sm uppercase tracking-[0.25em] text-slate-400">Order {orderId}</p>
          <h2 className="mt-3 text-2xl font-semibold">Payment summary</h2>
          <div className="mt-6 space-y-4 text-sm text-slate-300">
            <div className="flex items-center justify-between border-b border-white/10 pb-3">
              <span>Payment intent</span>
              <span className="font-medium text-white">{session?.paymentIntentId || 'Pending'}</span>
            </div>
            <div className="flex items-center justify-between border-b border-white/10 pb-3">
              <span>Amount</span>
              <span className="font-medium text-white">
                {session ? `${session.amount.toFixed(2)} ${session.currency.toUpperCase()}` : '--'}
              </span>
            </div>
            <div className="flex items-center justify-between border-b border-white/10 pb-3">
              <span>Status</span>
              <span className="font-medium text-white">{session?.status || 'Waiting for session'}</span>
            </div>
          </div>

          <div className="mt-8 rounded-2xl bg-white/5 p-4 text-sm leading-6 text-slate-300">
            <p className="font-medium text-white">Flow</p>
            <p className="mt-2">
              1. Authenticate with a JWT. 2. Create a Stripe payment session. 3. Confirm the card payment. 4. Let the webhook update order/payment state.
            </p>
          </div>
        </aside>
      </div>
    </div>
  )
}
