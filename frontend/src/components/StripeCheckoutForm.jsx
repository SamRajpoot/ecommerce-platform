import React, { useState } from 'react'
import { CardElement, useElements, useStripe } from '@stripe/react-stripe-js'

const cardOptions = {
  style: {
    base: {
      color: '#1f2937',
      fontSize: '16px',
      lineHeight: '24px',
      fontFamily: 'Inter, ui-sans-serif, system-ui, sans-serif',
      '::placeholder': {
        color: '#9ca3af',
      },
    },
    invalid: {
      color: '#dc2626',
    },
  },
}

export default function StripeCheckoutForm({ clientSecret, amount, currency = 'usd', onSuccess }) {
  const stripe = useStripe()
  const elements = useElements()
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  const handleSubmit = async (event) => {
    event.preventDefault()
    if (!stripe || !elements) return

    setLoading(true)
    setError('')

    const cardElement = elements.getElement(CardElement)
    const { error: paymentError, paymentIntent } = await stripe.confirmCardPayment(clientSecret, {
      payment_method: {
        card: cardElement,
      },
    })

    if (paymentError) {
      setError(paymentError.message || 'Payment failed')
      setLoading(false)
      return
    }

    if (paymentIntent?.status === 'succeeded') {
      onSuccess(paymentIntent)
    } else {
      setError(`Payment status: ${paymentIntent?.status || 'unknown'}`)
    }

    setLoading(false)
  }

  return (
    <form onSubmit={handleSubmit} className="space-y-4 rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
      <div>
        <h3 className="text-lg font-semibold text-slate-900">Pay securely with Stripe</h3>
        <p className="mt-1 text-sm text-slate-500">
          Final amount: {(amount ?? 0).toFixed(2)} {currency.toUpperCase()}
        </p>
      </div>

      <div className="rounded-xl border border-slate-200 p-4">
        <CardElement options={cardOptions} />
      </div>

      {error ? <div className="rounded-lg bg-red-50 px-4 py-3 text-sm text-red-700">{error}</div> : null}

      <button
        type="submit"
        disabled={!stripe || loading}
        className="inline-flex w-full items-center justify-center rounded-xl bg-slate-900 px-4 py-3 text-sm font-semibold text-white transition hover:bg-slate-800 disabled:cursor-not-allowed disabled:bg-slate-400"
      >
        {loading ? 'Processing payment...' : 'Pay now'}
      </button>
    </form>
  )
}
