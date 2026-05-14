import React from 'react'
import { NavLink, Outlet } from 'react-router-dom'

const navItemClass = ({ isActive }) =>
  `rounded-xl px-4 py-3 text-sm font-medium transition ${
    isActive ? 'bg-white text-slate-900 shadow-sm' : 'text-slate-300 hover:bg-white/10 hover:text-white'
  }`

export default function AdminLayout() {
  return (
    <div className="min-h-screen bg-slate-950 text-white">
      <div className="flex min-h-screen flex-col lg:flex-row">
        <aside className="w-full border-b border-white/10 bg-slate-900/90 p-6 lg:w-72 lg:border-b-0 lg:border-r">
          <div>
            <p className="text-xs uppercase tracking-[0.3em] text-slate-400">Admin</p>
            <h2 className="mt-3 text-2xl font-semibold">Commerce Ops</h2>
            <p className="mt-2 text-sm text-slate-400">Store management, reports, users, and orders.</p>
          </div>

          <nav className="mt-8 flex gap-2 overflow-x-auto lg:flex-col lg:overflow-visible">
            <NavLink to="/admin" end className={navItemClass}>
              Dashboard
            </NavLink>
            <NavLink to="/admin/orders" className={navItemClass}>
              Orders
            </NavLink>
            <NavLink to="/admin/users" className={navItemClass}>
              Users
            </NavLink>
            <NavLink to="/admin/reports" className={navItemClass}>
              Reports
            </NavLink>
          </nav>
        </aside>

        <main className="flex-1 bg-gradient-to-br from-slate-50 to-slate-100 px-4 py-6 text-slate-900 lg:px-8">
          <Outlet />
        </main>
      </div>
    </div>
  )
}
