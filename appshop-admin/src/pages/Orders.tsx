import { useState, useEffect } from 'react'
import { orderApi, IMAGE_BASE } from '../api'

interface Order {
  id: number
  orderNo: string
  status: number
  deliveryType: number
  totalAmount: number
  deliveryFee: number
  actualAmount: number
  deliveryContactName?: string
  deliveryContactPhone?: string
  deliveryAddress?: string
  pickupName?: string
  pickupPhone?: string
  createdAt: string
  paidAt?: string
  paymentScreenshot?: string
  orderItems?: OrderItem[]
}

interface OrderItem {
  id: number
  productName: string
  quantity: number
  unitPrice: number
  subTotal: number
}

export default function Orders() {
  const [orders, setOrders] = useState<Order[]>([])
  const [selectedOrder, setSelectedOrder] = useState<Order | null>(null)
  const merchantId = 1

  useEffect(() => {
    loadOrders()
  }, [])

  async function loadOrders() {
    try {
      const res = await orderApi.list(merchantId)
      setOrders(res.data)
    } catch (error) {
      console.error('Failed to load orders:', error)
    }
  }

  async function handleAccept(order: Order) {
    await orderApi.accept(order.id)
    loadOrders()
  }

  async function handleComplete(order: Order) {
    await orderApi.complete(order.id)
    loadOrders()
  }

  async function handleDelete(order: Order) {
    if (confirm(`确定要删除订单 ${order.orderNo} 吗？`)) {
      await orderApi.delete(order.id)
      loadOrders()
    }
  }

  async function handleConfirmPayment(order: Order) {
    if (confirm(`确认收到订单 ${order.orderNo} 的支付吗？`)) {
      await orderApi.confirmPayment(order.id)
      loadOrders()
      setSelectedOrder(null)
    }
  }

  async function viewDetail(order: Order) {
    setSelectedOrder(order)
  }

  function getStatusText(status: number, paymentScreenshot?: string) {
    if (status === 0) {
      return paymentScreenshot ? '待审核' : '待支付'
    }
    const map: Record<number, string> = {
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

  function getImageUrl(path: string) {
    if (!path) return ''
    if (path.startsWith('http')) return path
    return IMAGE_BASE + path
  }

  return (
    <div>
      <div className="page-header">
        <h1>订单管理</h1>
      </div>

      <div className="card">
        <table className="table">
          <thead>
            <tr>
              <th>订单号</th>
              <th>配送方式</th>
              <th>金额</th>
              <th>状态</th>
              <th>时间</th>
              <th>操作</th>
            </tr>
          </thead>
          <tbody>
            {orders.map(order => (
              <tr key={order.id}>
                <td>{order.orderNo}</td>
                <td>{order.deliveryType === 0 ? '自提' : '送货'}</td>
                <td>
                  <div>¥{order.actualAmount.toFixed(2)}</div>
                  {order.deliveryFee > 0 && (
                    <div style={{ fontSize: '11px', color: '#888' }}>含配送费¥{order.deliveryFee}</div>
                  )}
                </td>
                <td>
                  <span className={`status ${getStatusClass(order.status)}`}>
                    {getStatusText(order.status, order.paymentScreenshot)}
                  </span>
                </td>
                <td>{new Date(order.createdAt).toLocaleString('zh-CN')}</td>
                <td>
                  <button className="btn btn-secondary" style={{ marginRight: '8px', padding: '6px 12px' }} onClick={() => viewDetail(order)}>
                    详情
                  </button>
                  {order.status === 1 && (
                    <button className="btn btn-primary" style={{ padding: '6px 12px' }} onClick={() => handleAccept(order)}>
                      接单
                    </button>
                  )}
                  {order.status === 2 && (
                    <button className="btn btn-primary" style={{ padding: '6px 12px' }} onClick={() => handleComplete(order)}>
                      完成
                    </button>
                  )}
                  {(order.status === 4 || order.status === 5) && (
                    <button className="btn btn-danger" style={{ marginLeft: '8px', padding: '6px 12px' }} onClick={() => handleDelete(order)}>
                      删除
                    </button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {selectedOrder && (
        <div className="modal-overlay" onClick={() => setSelectedOrder(null)}>
          <div className="modal" onClick={e => e.stopPropagation()} style={{ width: '600px' }}>
            <h2>订单详情</h2>
            <div style={{ marginBottom: '16px' }}>
              <strong>订单号:</strong> {selectedOrder.orderNo}
            </div>
            <div style={{ marginBottom: '16px' }}>
              <strong>配送方式:</strong> {selectedOrder.deliveryType === 0 ? '自提' : '送货上门'}
            </div>
            {selectedOrder.deliveryType === 0 ? (
              <div style={{ marginBottom: '16px' }}>
                <strong>自提信息:</strong>
                <div style={{ color: '#666' }}>
                  提货人: {selectedOrder.pickupName} {selectedOrder.pickupPhone}
                </div>
              </div>
            ) : (
              <div style={{ marginBottom: '16px' }}>
                <strong>收货信息:</strong>
                <div style={{ color: '#666' }}>
                  {selectedOrder.deliveryContactName} {selectedOrder.deliveryContactPhone}<br />
                  {selectedOrder.deliveryAddress}
                </div>
              </div>
            )}
            <div style={{ marginBottom: '16px' }}>
              <strong>商品清单:</strong>
              <table className="table">
                <thead>
                  <tr>
                    <th>商品</th>
                    <th>数量</th>
                    <th>单价</th>
                    <th>小计</th>
                  </tr>
                </thead>
                <tbody>
                  {selectedOrder.orderItems?.map(item => (
                    <tr key={item.id}>
                      <td>{item.productName}</td>
                      <td>x{item.quantity}</td>
                      <td>¥{item.unitPrice}</td>
                      <td>¥{item.subTotal.toFixed(2)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <div style={{ marginBottom: '16px' }}>
              <strong>订单金额:</strong>
              <div>商品总额: ¥{selectedOrder.totalAmount.toFixed(2)}</div>
              <div>配送费: ¥{selectedOrder.deliveryFee.toFixed(2)}</div>
              <div style={{ fontSize: '18px', color: '#ff6b35', fontWeight: 'bold' }}>
                实付: ¥{selectedOrder.actualAmount.toFixed(2)}
              </div>
            </div>
            <div style={{ marginBottom: '16px' }}>
              <strong>下单时间:</strong> {new Date(selectedOrder.createdAt).toLocaleString('zh-CN')}
            </div>
            {selectedOrder.paymentScreenshot && (
              <div style={{ marginBottom: '16px' }}>
                <strong>支付凭证:</strong>
                <div style={{ marginTop: '8px' }}>
                  <img src={getImageUrl(selectedOrder.paymentScreenshot)} alt="支付凭证" style={{ maxWidth: '200px', borderRadius: '8px', border: '1px solid #ddd' }} />
                </div>
              </div>
            )}
            <div className="modal-actions">
              <button className="btn btn-secondary" onClick={() => setSelectedOrder(null)}>关闭</button>
              {selectedOrder.status === 0 && selectedOrder.paymentScreenshot && (
                <button className="btn btn-primary" onClick={() => handleConfirmPayment(selectedOrder)}>
                  确认支付
                </button>
              )}
              {selectedOrder.status === 1 && (
                <button className="btn btn-primary" onClick={() => { handleAccept(selectedOrder); setSelectedOrder(null); }}>
                  接单
                </button>
              )}
              {selectedOrder.status === 2 && (
                <button className="btn btn-primary" onClick={() => { handleComplete(selectedOrder); setSelectedOrder(null); }}>
                  完成
                </button>
              )}
            </div>
          </div>
        </div>
      )}
    </div>
  )
}
