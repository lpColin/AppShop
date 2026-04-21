<template>
  <div class="order-detail-page">
    <div class="header">
      <button @click="$router.back()">← 返回</button>
      <span>订单详情</span>
      <span></span>
    </div>

    <div v-if="order" class="content">
      <div class="status-section">
        <div class="status-icon">{{ statusIcon }}</div>
        <div class="status-text">{{ statusText }}</div>
      </div>

      <div v-if="order.deliveryType === 1" class="section delivery-info">
        <h3>收货信息</h3>
        <p>📞 {{ order.deliveryContactName }} {{ order.deliveryContactPhone }}</p>
        <p>📍 {{ order.deliveryAddress }} {{ order.deliveryDoorNumber }}</p>
      </div>

      <div v-else class="section pickup-info">
        <h3>自提信息</h3>
        <p>📍 {{ merchant?.address }}</p>
        <p>👤 提货人: {{ order.pickupName }} {{ order.pickupPhone }}</p>
      </div>

      <div class="section order-info">
        <h3>订单信息</h3>
        <p>订单号: {{ order.orderNo }}</p>
        <p>下单时间: {{ formatTime(order.createdAt) }}</p>
        <p v-if="order.paidAt">支付时间: {{ formatTime(order.paidAt) }}</p>
      </div>

      <div class="section products">
        <h3>商品清单</h3>
        <div v-for="item in order.orderItems" :key="item.id" class="product-item">
          <img v-if="item.productImage" :src="item.productImage" />
          <div class="product-info">
            <h4>{{ item.productName }}</h4>
            <p>x{{ item.quantity }}</p>
          </div>
          <p class="price">¥{{ item.subTotal.toFixed(2) }}</p>
        </div>
      </div>

      <div class="section amount-section">
        <div class="amount-row">
          <span>商品总金额</span>
          <span>¥{{ order.totalAmount.toFixed(2) }}</span>
        </div>
        <div class="amount-row">
          <span>配送费</span>
          <span>¥{{ order.deliveryFee.toFixed(2) }}</span>
        </div>
        <div class="amount-row total">
          <span>实付金额</span>
          <span>¥{{ order.actualAmount.toFixed(2) }}</span>
        </div>
      </div>

      <div v-if="order.remark" class="section remark">
        <h3>备注</h3>
        <p>{{ order.remark }}</p>
      </div>
    </div>

    <div v-else class="loading">加载中...</div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { orderApi } from '../api'
import { useAppStore } from '../stores/merchant'
import type { Order } from '../stores/types'

const route = useRoute()
const store = useAppStore()

const order = ref<Order | null>(null)
const merchant = computed(() => store.merchant)

const statusIcon = computed(() => {
  const icons: Record<number, string> = {
    0: '⏳',
    1: '✅',
    2: '📦',
    3: '🚚',
    4: '🎉',
    5: '❌'
  }
  return icons[order.value?.status || 0]
})

const statusText = computed(() => {
  const texts: Record<number, string> = {
    0: '待支付',
    1: '已支付，待接单',
    2: '已接单',
    3: '配送中',
    4: '已完成',
    5: '已取消'
  }
  return texts[order.value?.status || 0]
})

function formatTime(time: string) {
  return new Date(time).toLocaleString('zh-CN')
}

async function loadOrder() {
  const orderNo = route.params.no as string
  const res = await orderApi.getByNo(orderNo)
  order.value = res.data
}

onMounted(async () => {
  await store.fetchMerchant()
  await loadOrder()
})
</script>

<style scoped>
.order-detail-page {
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

.content {
  padding: 12px;
}

.status-section {
  background: linear-gradient(135deg, #ff6b35, #ff8f65);
  color: white;
  padding: 24px;
  border-radius: 12px;
  text-align: center;
  margin-bottom: 12px;
}

.status-icon {
  font-size: 40px;
  margin-bottom: 8px;
}

.status-text {
  font-size: 18px;
}

.section {
  background: white;
  border-radius: 12px;
  padding: 16px;
  margin-bottom: 12px;
}

.section h3 {
  margin: 0 0 12px;
  font-size: 15px;
}

.section p {
  margin: 6px 0;
  color: #666;
  font-size: 14px;
}

.product-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 8px 0;
  border-bottom: 1px solid #f0f0f0;
}

.product-item:last-child {
  border-bottom: none;
}

.product-item img {
  width: 50px;
  height: 50px;
  border-radius: 6px;
  object-fit: cover;
}

.product-item .product-info {
  flex: 1;
}

.product-item .product-info h4 {
  margin: 0;
  font-size: 14px;
}

.product-item .product-info p {
  margin: 2px 0 0;
  font-size: 12px;
  color: #999;
}

.product-item .price {
  font-weight: bold;
  color: #333;
}

.amount-section {
  text-align: right;
}

.amount-row {
  display: flex;
  justify-content: flex-end;
  gap: 20px;
  padding: 6px 0;
}

.amount-row.total {
  border-top: 1px solid #eee;
  margin-top: 8px;
  padding-top: 12px;
  font-weight: bold;
  font-size: 16px;
}

.amount-row.total span:last-child {
  color: #ff6b35;
  font-size: 18px;
}

.loading {
  text-align: center;
  padding: 60px;
  color: #888;
}
</style>
