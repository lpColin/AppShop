import { useState, useEffect } from 'react'
import { orderApi, productApi } from '../api'

interface Order {
  id: number
  orderNo: string
  status: number
  actualAmount: number
  createdAt: string
}

interface Product {
  id: number
  name: string
  stock: number
}

export default function Dashboard() {
  const [orders, setOrders] = useState<Order[]>([])
  const [products, setProducts] = useState<Product[]>([])
  const merchantId = 1

  useEffect(() => {
    loadData()
  }, [])

  async function loadData() {
    try {
      const [ordersRes, productsRes] = await Promise.all([
        orderApi.list(merchantId),
        productApi.list(merchantId)
      ])
      setOrders(ordersRes.data)
      setProducts(productsRes.data)
    } catch (error) {
      console.error('Failed to load data:', error)
    }
  }

  const pendingOrders = orders.filter(o => o.status === 0).length
  const paidOrders = orders.filter(o => o.status === 1).length
  const completedOrders = orders.filter(o => o.status === 4).length
  const totalRevenue = orders.filter(o => o.status === 4).reduce((sum, o) => sum + o.actualAmount, 0)
  const lowStockProducts = products.filter(p => p.stock < 10).length

  return (
    <div>
      <div className="page-header">
        <h1>数据概览</h1>
      </div>

      <div className="stats-grid">
        <div className="stat-card">
          <div className="label">待支付订单</div>
          <div className="value">{pendingOrders}</div>
        </div>
        <div className="stat-card">
          <div className="label">待接单订单</div>
          <div className="value">{paidOrders}</div>
        </div>
        <div className="stat-card">
          <div className="label">已完成订单</div>
          <div className="value">{completedOrders}</div>
        </div>
        <div className="stat-card">
          <div className="label">总销售额</div>
          <div className="value">¥{totalRevenue.toFixed(2)}</div>
        </div>
      </div>

      <div className="card">
        <h2>待处理事项</h2>
        <ul style={{ margin: 0, padding: '0 0 0 20px', color: '#666' }}>
          <li>待支付订单: {pendingOrders} 单</li>
          <li>待接单订单: {paidOrders} 单</li>
          <li>库存不足商品: {lowStockProducts} 个</li>
        </ul>
      </div>

      <div className="card">
        <h2>最近订单</h2>
        <table className="table">
          <thead>
            <tr>
              <th>订单号</th>
              <th>金额</th>
              <th>状态</th>
              <th>时间</th>
            </tr>
          </thead>
          <tbody>
            {orders.slice(0, 5).map(order => (
              <tr key={order.id}>
                <td>{order.orderNo}</td>
                <td>¥{order.actualAmount.toFixed(2)}</td>
                <td>
                  <span className={`status ${getStatusClass(order.status)}`}>
                    {getStatusText(order.status)}
                  </span>
                </td>
                <td>{new Date(order.createdAt).toLocaleString('zh-CN')}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}

function getStatusText(status: number) {
  const map: Record<number, string> = {
    0: '待支付',
    1: '待接单',
    2: '已接单',
    3: '配送中',
    4: '已完成',
    5: '已取消'
  }
  return map[status] || '未知'
}

function getStatusClass(status: number) {
  const map: Record<number, string> = {
    0: 'pending',
    1: 'paid',
    2: 'accepted',
    3: 'delivering',
    4: 'completed',
    5: 'cancelled'
  }
  return map[status] || ''
}
