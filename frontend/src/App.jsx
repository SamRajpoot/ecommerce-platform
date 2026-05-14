import React from 'react'
import { Routes, Route, Link, Navigate } from 'react-router-dom'
import CheckoutPage from './pages/CheckoutPage'
import PaymentSuccessPage from './pages/PaymentSuccessPage'
import AdminLayout from './components/AdminLayout'
import AdminDashboardPage from './pages/AdminDashboardPage'
import AdminOrdersPage from './pages/AdminOrdersPage'
import AdminUsersPage from './pages/AdminUsersPage'
import AdminReportsPage from './pages/AdminReportsPage'

function Home() {
  return (
    <div className="min-h-[calc(100vh-64px)] bg-slate-50 px-6 py-16">
      <div className="mx-auto max-w-4xl rounded-3xl bg-white p-10 shadow-sm ring-1 ring-slate-200">
        <p className="text-sm uppercase tracking-[0.3em] text-slate-500">Ecommerce Platform</p>
        <h1 className="mt-3 text-4xl font-semibold text-slate-900">Stripe-ready checkout flow</h1>
        <p className="mt-4 max-w-2xl text-lg text-slate-600">
          This scaffold now includes a protected Stripe payment session endpoint in the backend and a React checkout page that confirms card payments with Stripe Elements.
        </p>
        <div className="mt-8 flex gap-3">
          <Link to="/checkout/1" className="rounded-xl bg-slate-900 px-5 py-3 text-sm font-semibold text-white">
            Try checkout demo
          </Link>
          <Link to="/products" className="rounded-xl border border-slate-300 px-5 py-3 text-sm font-semibold text-slate-700">
            Browse products
          </Link>
        </div>
      </div>
    </div>
  )
}
function Products() {
  return <div className="p-6">Products List</div>
}

function Orders() {
  return <div className="p-6">Customer Orders</div>
}

function AdminGateway() {
  return <Navigate to="/admin" replace />
}

export default function App(){
  return (
    <div>
      <nav className="flex items-center justify-between border-b border-slate-200 bg-white px-6 py-4">
        <Link to="/" className="text-lg font-semibold text-slate-900">Ecommerce</Link>
        <div className="flex gap-5 text-sm font-medium text-slate-600">
          <Link to="/">Home</Link>
          <Link to="/products">Products</Link>
          <Link to="/orders">Orders</Link>
          <Link to="/checkout/1">Checkout</Link>
          <Link to="/admin">Admin</Link>
        </div>
      </nav>
      <Routes>
        <Route path="/" element={<Home/>} />
        <Route path="/products" element={<Products/>} />
        <Route path="/orders" element={<Orders/>} />
        <Route path="/checkout/:orderId" element={<CheckoutPage/>} />
        <Route path="/payment-success" element={<PaymentSuccessPage/>} />
        <Route path="/admin" element={<AdminLayout/>}>
          <Route index element={<AdminDashboardPage/>} />
          <Route path="orders" element={<AdminOrdersPage/>} />
          <Route path="users" element={<AdminUsersPage/>} />
          <Route path="reports" element={<AdminReportsPage/>} />
        </Route>
        <Route path="/admin/*" element={<AdminGateway/>} />
      </Routes>
    </div>
  )
}
