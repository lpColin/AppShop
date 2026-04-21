import { BrowserRouter, Routes, Route, Link, useLocation } from 'react-router-dom'
import Dashboard from './pages/Dashboard'
import Products from './pages/Products'
import Categories from './pages/Categories'
import Orders from './pages/Orders'
import Settings from './pages/Settings'
import './App.css'

function Sidebar() {
  const location = useLocation()

  const menuItems = [
    { path: '/', label: '数据概览', icon: '📊' },
    { path: '/products', label: '商品管理', icon: '📦' },
    { path: '/categories', label: '分类管理', icon: '🏷️' },
    { path: '/orders', label: '订单管理', icon: '📋' },
    { path: '/settings', label: '店铺设置', icon: '⚙️' }
  ]

  return (
    <div className="sidebar">
      <div className="logo">鲜果坊 管理后台</div>
      <nav>
        {menuItems.map(item => (
          <Link
            key={item.path}
            to={item.path}
            className={location.pathname === item.path ? 'active' : ''}
          >
            <span className="icon">{item.icon}</span>
            {item.label}
          </Link>
        ))}
      </nav>
    </div>
  )
}

function App() {
  return (
    <BrowserRouter>
      <div className="app">
        <Sidebar />
        <main className="content">
          <Routes>
            <Route path="/" element={<Dashboard />} />
            <Route path="/products" element={<Products />} />
            <Route path="/categories" element={<Categories />} />
            <Route path="/orders" element={<Orders />} />
            <Route path="/settings" element={<Settings />} />
          </Routes>
        </main>
      </div>
    </BrowserRouter>
  )
}

export default App
