<template>
  <div class="merchant-page">
    <div class="header">
      <button class="back-btn" @click="$router.back()">← 返回</button>
    </div>

    <div v-if="merchant" class="content">
      <div class="merchant-banner">
        <img v-if="merchant.avatar" :src="merchant.avatar" class="avatar" />
        <h1>{{ merchant.name }}</h1>
      </div>

      <div class="info-section">
        <h2>商家信息</h2>
        <div class="info-item">
          <span class="label">联系电话</span>
          <span class="value">{{ merchant.phone }}</span>
        </div>
        <div class="info-item">
          <span class="label">商家地址</span>
          <span class="value">{{ merchant.address }}</span>
        </div>
        <div class="info-item">
          <span class="label">营业时间</span>
          <span class="value">{{ merchant.businessHours }}</span>
        </div>
      </div>

      <div class="info-section" v-if="merchant.deliveryNote">
        <h2>配送说明</h2>
        <p>{{ merchant.deliveryNote }}</p>
      </div>

      <div class="info-section" v-if="merchant.selfPickupNote">
        <h2>自提说明</h2>
        <p>{{ merchant.selfPickupNote }}</p>
      </div>

      <div class="info-section" v-if="merchant.notice">
        <h2>公告</h2>
        <p>{{ merchant.notice }}</p>
      </div>

      <div class="info-section" v-if="merchant.description">
        <h2>商家介绍</h2>
        <p>{{ merchant.description }}</p>
      </div>

      <div class="action-buttons">
        <button class="btn" @click="handleCall">
          <span>📞</span> 拨打电话
        </button>
        <button class="btn" @click="handleNavigate">
          <span>📍</span> 导航到店
        </button>
      </div>
    </div>

    <div v-else class="loading">加载中...</div>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted } from 'vue'
import { useAppStore } from '../stores/merchant'

const store = useAppStore()
const merchant = computed(() => store.merchant)

function handleCall() {
  if (merchant.value?.phone) {
    window.location.href = `tel:${merchant.value.phone}`
  }
}

function handleNavigate() {
  if (merchant.value?.address) {
    window.location.href = `https://maps.google.com/search?${encodeURIComponent(merchant.value.address)}`
  }
}

onMounted(() => {
  if (!merchant.value) {
    store.fetchMerchant()
  }
})
</script>

<style scoped>
.merchant-page {
  min-height: 100vh;
  background: #f5f5f5;
}

.header {
  padding: 12px;
  background: white;
  position: sticky;
  top: 0;
  z-index: 10;
}

.back-btn {
  background: none;
  border: none;
  font-size: 16px;
  color: #333;
  cursor: pointer;
}

.content {
  padding: 16px;
}

.merchant-banner {
  background: white;
  border-radius: 12px;
  padding: 24px;
  text-align: center;
  margin-bottom: 16px;
}

.avatar {
  width: 100px;
  height: 100px;
  border-radius: 50%;
  object-fit: cover;
  margin-bottom: 12px;
}

.merchant-banner h1 {
  margin: 0;
  font-size: 20px;
}

.info-section {
  background: white;
  border-radius: 12px;
  padding: 16px;
  margin-bottom: 16px;
}

.info-section h2 {
  margin: 0 0 12px;
  font-size: 16px;
  color: #333;
}

.info-section p {
  margin: 0;
  color: #666;
  font-size: 14px;
  line-height: 1.6;
}

.info-item {
  display: flex;
  justify-content: space-between;
  padding: 8px 0;
  border-bottom: 1px solid #f0f0f0;
}

.info-item:last-child {
  border-bottom: none;
}

.info-item .label {
  color: #888;
}

.info-item .value {
  color: #333;
}

.action-buttons {
  display: flex;
  gap: 12px;
  margin-top: 24px;
}

.btn {
  flex: 1;
  padding: 14px;
  border: none;
  border-radius: 8px;
  font-size: 14px;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 6px;
}

.btn:first-child {
  background: #ff6b35;
  color: white;
}

.btn:last-child {
  background: #00b894;
  color: white;
}

.loading {
  text-align: center;
  padding: 40px;
  color: #888;
}
</style>
