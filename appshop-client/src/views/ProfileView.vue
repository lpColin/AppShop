<template>
  <div class="profile-page">
    <div class="profile-header">
      <div class="avatar">👤</div>
      <div class="info">
        <h2>用户</h2>
        <p>会员ID: 10001</p>
      </div>
    </div>

    <div class="menu-section">
      <div class="order-tabs">
        <div class="tab-item" @click="$router.push('/orders')">
          <span class="count">{{ orderCounts.pending || 0 }}</span>
          <span>待支付</span>
        </div>
        <div class="tab-item" @click="$router.push('/orders?tab=1')">
          <span class="count">{{ orderCounts.paid || 0 }}</span>
          <span>待接单</span>
        </div>
        <div class="tab-item" @click="$router.push('/orders?tab=2')">
          <span class="count">{{ orderCounts.accepted || 0 }}</span>
          <span>已接单</span>
        </div>
        <div class="tab-item" @click="$router.push('/orders?tab=4')">
          <span class="count">{{ orderCounts.completed || 0 }}</span>
          <span>已完成</span>
        </div>
      </div>
    </div>

    <div class="menu-list">
      <router-link to="/orders" class="menu-item">
        <span class="icon">📋</span>
        <span>我的订单</span>
        <span class="arrow">></span>
      </router-link>
      <router-link to="/addresses" class="menu-item">
        <span class="icon">📍</span>
        <span>收货地址管理</span>
        <span class="arrow">></span>
      </router-link>
      <router-link to="/merchant" class="menu-item">
        <span class="icon">ℹ️</span>
        <span>商家信息</span>
        <span class="arrow">></span>
      </router-link>
    </div>

    <nav class="bottom-nav">
      <router-link to="/" class="nav-item">
        <span class="icon">🏠</span>
        <span>首页</span>
      </router-link>
      <router-link to="/cart" class="nav-item">
        <span class="icon">🛒</span>
        <span>购物车</span>
      </router-link>
      <router-link to="/profile" class="nav-item active">
        <span class="icon">👤</span>
        <span>我的</span>
      </router-link>
    </nav>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted } from 'vue'
import { useAppStore } from '../stores/merchant'

const store = useAppStore()
const orders = computed(() => store.orders)

const orderCounts = computed(() => {
  const counts: Record<string, number> = {}
  orders.value.forEach(order => {
    if (order.status === 0) counts.pending = (counts.pending || 0) + 1
    else if (order.status === 1) counts.paid = (counts.paid || 0) + 1
    else if (order.status === 2) counts.accepted = (counts.accepted || 0) + 1
    else if (order.status === 4) counts.completed = (counts.completed || 0) + 1
  })
  return counts
})

onMounted(() => {
  store.fetchOrders()
})
</script>

<style scoped>
.profile-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding-bottom: 70px;
}

.profile-header {
  background: linear-gradient(135deg, #ff6b35, #ff8f65);
  color: white;
  padding: 30px 20px;
  display: flex;
  align-items: center;
  gap: 16px;
}

.avatar {
  width: 60px;
  height: 60px;
  background: rgba(255,255,255,0.2);
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 30px;
}

.info h2 {
  margin: 0 0 4px;
  font-size: 18px;
}

.info p {
  margin: 0;
  font-size: 13px;
  opacity: 0.8;
}

.menu-section {
  background: white;
  margin-bottom: 12px;
}

.order-tabs {
  display: flex;
  padding: 16px 0;
}

.tab-item {
  flex: 1;
  text-align: center;
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.tab-item .count {
  font-size: 18px;
  font-weight: bold;
  color: #ff6b35;
}

.tab-item span:last-child {
  font-size: 12px;
  color: #666;
}

.menu-list {
  background: white;
}

.menu-item {
  display: flex;
  align-items: center;
  padding: 16px;
  text-decoration: none;
  color: #333;
  border-bottom: 1px solid #f0f0f0;
}

.menu-item:last-child {
  border-bottom: none;
}

.menu-item .icon {
  font-size: 20px;
  margin-right: 12px;
}

.menu-item span:nth-child(2) {
  flex: 1;
}

.menu-item .arrow {
  color: #999;
}

.bottom-nav {
  position: fixed;
  bottom: 0;
  left: 0;
  right: 0;
  height: 60px;
  background: white;
  display: flex;
  justify-content: space-around;
  align-items: center;
  border-top: 1px solid #eee;
}

.nav-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  text-decoration: none;
  color: #666;
  font-size: 11px;
}

.nav-item .icon {
  font-size: 22px;
  margin-bottom: 2px;
}

.nav-item.active {
  color: #ff6b35;
}
</style>
