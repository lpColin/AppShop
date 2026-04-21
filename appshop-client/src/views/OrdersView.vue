<template>
  <div class="orders-page">
    <div class="header">
      <button @click="$router.back()">← 返回</button>
      <span>我的订单</span>
      <span></span>
    </div>

    <div class="tabs">
      <button
        v-for="tab in tabs"
        :key="tab.value"
        :class="{ active: currentTab === tab.value }"
        @click="currentTab = tab.value"
      >
        {{ tab.label }}
      </button>
    </div>

    <div class="order-list">
      <div v-if="loading" class="loading">加载中...</div>
      <div v-else-if="filteredOrders.length === 0" class="empty">暂无订单</div>
      <div v-else>
        <div v-for="order in filteredOrders" :key="order.id" class="order-card" @click="goDetail(order)">
          <div class="order-header">
            <span class="order-no">订单号: {{ order.orderNo }}</span>
            <span :class="['status', statusClass(order.status)]">{{ statusText(order.status, order.paymentScreenshot) }}</span>
          </div>
          <div class="order-items">
            <div v-for="item in order.orderItems" :key="item.id" class="order-item">
              <span class="name">{{ item.productName }} x{{ item.quantity }}</span>
              <span class="price">¥{{ item.subTotal.toFixed(2) }}</span>
            </div>
          </div>
          <div class="order-footer">
            <span class="total">合计: ¥{{ order.actualAmount.toFixed(2) }}</span>
            <span class="time">{{ formatTime(order.createdAt) }}</span>
          </div>
          <div v-if="order.status === 0" class="order-actions">
            <button class="btn-cancel" @click.stop="cancelOrder(order)">取消</button>
            <button class="btn-pay" @click.stop="openPayment(order)">去支付</button>
          </div>
        </div>
      </div>
    </div>

    <!-- Payment Modal -->
    <div v-if="showPayment" class="payment-modal">
      <div class="payment-content">
        <div class="payment-header">
          <h2>请扫码支付</h2>
          <button class="close-btn" @click="closePayment">×</button>
        </div>
        <div class="payment-amount">
          <span>应付金额</span>
          <span class="amount">¥{{ selectedOrder?.actualAmount.toFixed(2) }}</span>
        </div>
        <div class="qr-code-section">
          <img v-if="merchant?.paymentQrCode" :src="getImageUrl(merchant.paymentQrCode)" alt="收款码" class="qr-code" />
          <div v-else class="no-qr-code">
            <p>商家暂未设置收款码</p>
            <p>请联系商家获取支付方式</p>
          </div>
        </div>
        <div class="upload-section">
          <p class="upload-tip">请完成支付后，上传支付凭证截图</p>
          <label class="upload-btn">
            <input type="file" accept="image/*" @change="handleScreenshotChange" />
            <span v-if="!screenshotFile">📷 上传支付凭证</span>
            <span v-else>✓ 已选择: {{ screenshotFile.name }}</span>
          </label>
        </div>
        <button class="submit-payment-btn" @click="submitPayment" :disabled="!screenshotFile || submitting">
          {{ submitting ? '提交中...' : '已支付，提交审核' }}
        </button>
        <p class="payment-note">* 商家审核后订单将变为已支付状态</p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAppStore } from '../stores/merchant'
import { IMAGE_BASE, orderApi } from '../api'
import type { Order } from '../stores/types'

function getImageUrl(path: string) {
  if (!path) return ''
  if (path.startsWith('http')) return path
  return IMAGE_BASE + path
}

const router = useRouter()
const store = useAppStore()

const merchant = computed(() => store.merchant)

const tabs = [
  { label: '全部', value: -1 },
  { label: '待支付', value: 0 },
  { label: '待接单', value: 1 },
  { label: '已完成', value: 4 }
]

const currentTab = ref(-1)
const loading = ref(false)
const showPayment = ref(false)
const selectedOrder = ref<Order | null>(null)
const screenshotFile = ref<File | null>(null)
const submitting = ref(false)

const orders = computed(() => store.orders)

const filteredOrders = computed(() => {
  if (currentTab.value === -1) return orders.value
  return orders.value.filter(o => o.status === currentTab.value)
})

function statusText(status: number, paymentScreenshot?: string) {
  if (status === 0) {
    return paymentScreenshot ? '待审核' : '待支付'
  }
  const map: Record<number, string> = {
    1: '已支付',
    2: '已接单',
    3: '配送中',
    4: '已完成',
    5: '已取消'
  }
  return map[status] || '未知'
}

function statusClass(status: number) {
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

function formatTime(time: string) {
  return new Date(time).toLocaleString('zh-CN', { month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit' })
}

function goDetail(order: Order) {
  router.push(`/order/${order.orderNo}`)
}

async function cancelOrder(order: Order) {
  if (confirm('确定要取消订单吗？')) {
    await store.cancelOrder(order.id)
    await store.fetchOrders()
  }
}

function openPayment(order: Order) {
  selectedOrder.value = order
  screenshotFile.value = null
  showPayment.value = true
}

function closePayment() {
  showPayment.value = false
  selectedOrder.value = null
  screenshotFile.value = null
}

function handleScreenshotChange(e: Event) {
  const file = (e.target as HTMLInputElement).files?.[0]
  if (file) {
    screenshotFile.value = file
  }
}

async function submitPayment() {
  if (!screenshotFile.value || !selectedOrder.value) return

  submitting.value = true
  try {
    await orderApi.uploadPaymentScreenshot(selectedOrder.value.id, screenshotFile.value)
    showPayment.value = false
    await store.fetchOrders()
  } catch (error) {
    alert('上传失败，请重试')
  } finally {
    submitting.value = false
  }
}

onMounted(async () => {
  loading.value = true
  await store.fetchOrders()
  await store.fetchMerchant()
  loading.value = false
})
</script>

<style scoped>
.orders-page {
  min-height: 100vh;
  background: #f5f5f5;
}

.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 16px;
  background: white;
  position: sticky;
  top: 0;
  z-index: 10;
}

.header button {
  background: none;
  border: none;
  font-size: 16px;
  cursor: pointer;
}

.header span {
  font-size: 16px;
  font-weight: bold;
}

.tabs {
  display: flex;
  background: white;
  padding: 0 12px;
  gap: 8px;
  border-bottom: 1px solid #eee;
}

.tabs button {
  padding: 12px 16px;
  background: none;
  border: none;
  border-bottom: 2px solid transparent;
  font-size: 14px;
  cursor: pointer;
}

.tabs button.active {
  border-bottom-color: #ff6b35;
  color: #ff6b35;
}

.order-list {
  padding: 12px;
}

.order-card {
  background: white;
  border-radius: 12px;
  padding: 16px;
  margin-bottom: 12px;
  cursor: pointer;
}

.order-header {
  display: flex;
  justify-content: space-between;
  margin-bottom: 12px;
}

.order-no {
  font-size: 13px;
  color: #666;
}

.status {
  font-size: 13px;
  padding: 2px 8px;
  border-radius: 4px;
}

.status.pending { background: #fff3e0; color: #ff9800; }
.status.paid { background: #e3f2fd; color: #2196f3; }
.status.accepted { background: #fff8e1; color: #ffc107; }
.status.delivering { background: #e8f5e9; color: #4caf50; }
.status.completed { background: #e8f5e9; color: #4caf50; }
.status.cancelled { background: #f5f5f5; color: #999; }

.order-items {
  border-bottom: 1px solid #f0f0f0;
  padding-bottom: 12px;
  margin-bottom: 12px;
}

.order-item {
  display: flex;
  justify-content: space-between;
  padding: 4px 0;
}

.order-item .name {
  font-size: 14px;
  color: #333;
}

.order-item .price {
  font-size: 14px;
  color: #666;
}

.order-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.total {
  font-size: 15px;
  color: #ff6b35;
  font-weight: bold;
}

.time {
  font-size: 12px;
  color: #999;
}

.order-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  margin-top: 12px;
  padding-top: 12px;
  border-top: 1px solid #f0f0f0;
}

.order-actions button {
  padding: 8px 20px;
  border-radius: 20px;
  font-size: 13px;
  cursor: pointer;
}

.btn-cancel {
  background: white;
  border: 1px solid #ddd;
  color: #666;
}

.btn-pay {
  background: #ff6b35;
  border: none;
  color: white;
}

.loading, .empty {
  text-align: center;
  padding: 60px 20px;
  color: #888;
}

/* Payment Modal */
.payment-modal {
  position: fixed;
  inset: 0;
  background: rgba(0,0,0,0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 100;
}

.payment-content {
  background: white;
  border-radius: 16px;
  padding: 24px;
  width: 320px;
  text-align: center;
}

.payment-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}

.payment-header h2 {
  margin: 0;
  font-size: 18px;
}

.close-btn {
  background: none;
  border: none;
  font-size: 24px;
  color: #999;
  cursor: pointer;
}

.payment-amount {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px;
  background: #f5f5f5;
  border-radius: 8px;
  margin-bottom: 16px;
}

.payment-amount .amount {
  font-size: 24px;
  color: #ff6b35;
  font-weight: bold;
}

.qr-code-section {
  margin-bottom: 16px;
}

.qr-code {
  width: 200px;
  height: 200px;
  border-radius: 8px;
}

.no-qr-code {
  padding: 40px;
  background: #f5f5f5;
  border-radius: 8px;
  color: #888;
}

.upload-section {
  margin-bottom: 16px;
}

.upload-tip {
  font-size: 13px;
  color: #666;
  margin-bottom: 8px;
}

.upload-btn {
  display: block;
  padding: 12px;
  background: #f5f5f5;
  border-radius: 8px;
  cursor: pointer;
  font-size: 14px;
}

.upload-btn input {
  display: none;
}

.upload-btn span {
  color: #ff6b35;
}

.submit-payment-btn {
  width: 100%;
  padding: 14px;
  background: #ff6b35;
  color: white;
  border: none;
  border-radius: 8px;
  font-size: 16px;
  cursor: pointer;
}

.submit-payment-btn:disabled {
  background: #ccc;
}

.payment-note {
  font-size: 12px;
  color: #999;
  margin-top: 12px;
}
</style>
