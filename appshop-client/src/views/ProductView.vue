<template>
  <div class="product-page">
    <!-- Header -->
    <div class="header">
      <button class="back-btn" @click="$router.back()">
        <span class="back-icon">←</span>
      </button>
      <span class="header-title">商品详情</span>
      <button class="share-btn" @click="handleShare">分享</button>
    </div>

    <div v-if="loading" class="loading">
      <div class="loading-spinner"></div>
      <span>加载中...</span>
    </div>

    <div v-else-if="product" class="content">
      <!-- Image Gallery -->
      <div class="image-gallery">
        <div class="main-image" v-if="productImages.length > 0">
          <img :src="getImageUrl(productImages[currentImageIndex])" :key="currentImageIndex" />
        </div>
        <div class="placeholder-image" v-else>
          <span class="placeholder-icon">📦</span>
        </div>

        <!-- Image Dots -->
        <div class="image-dots" v-if="productImages.length > 1">
          <span
            v-for="(_, index) in productImages"
            :key="index"
            :class="['dot', { active: index === currentImageIndex }]"
            @click="currentImageIndex = index"
          ></span>
        </div>

        <!-- Image Counter -->
        <div class="image-counter" v-if="productImages.length > 1">
          {{ currentImageIndex + 1 }} / {{ productImages.length }}
        </div>
      </div>

      <!-- Info Section -->
      <div class="info-section">
        <!-- Price Card -->
        <div class="price-card">
          <div class="price-main">
            <span class="currency">¥</span>
            <span class="price">{{ product.price }}</span>
            <span v-if="product.originalPrice && product.originalPrice > product.price" class="original-price">
              ¥{{ product.originalPrice }}
            </span>
          </div>
          <div v-if="product.originalPrice && product.originalPrice > product.price" class="discount-tag">
            省 ¥{{ (product.originalPrice - product.price).toFixed(2) }}
          </div>
        </div>

        <!-- Product Name & Tags -->
        <div class="product-header">
          <h1 class="product-name">{{ product.name }}</h1>
          <div class="tags" v-if="product.tags">
            <span v-for="tag in product.tags.split(',')" :key="tag" class="tag">{{ tag }}</span>
          </div>
        </div>

        <!-- Stock Status -->
        <div class="stock-status" :class="{ 'out-of-stock': product.stock === 0 }">
          <span class="stock-icon">{{ product.stock > 0 ? '✅' : '❌' }}</span>
          <span>{{ product.stock > 0 ? `库存 ${product.stock} 件` : '已售罄' }}</span>
        </div>

        <!-- Description -->
        <div class="description" v-if="product.description">
          <p>{{ product.description }}</p>
        </div>
      </div>

      <!-- Delivery Info Card -->
      <div class="delivery-card">
        <div class="delivery-item">
          <span class="delivery-icon">🚚</span>
          <div class="delivery-info">
            <span class="delivery-title">配送服务</span>
            <span class="delivery-desc">预计30分钟内送达</span>
          </div>
        </div>
        <div class="delivery-item">
          <span class="delivery-icon">🏪</span>
          <div class="delivery-info">
            <span class="delivery-title">到店自提</span>
            <span class="delivery-desc">支持到店自提</span>
          </div>
        </div>
      </div>
    </div>

    <div v-else class="not-found">
      <span class="not-found-icon">😢</span>
      <p>商品不存在或已下架</p>
      <button @click="$router.back()">返回首页</button>
    </div>

    <!-- Bottom Action -->
    <div v-if="product && product.stock > 0" class="bottom-action">
      <div class="action-left">
        <button class="btn-cart" @click="handleAddCart">
          <span class="btn-icon">🛒</span>
          <span>加购</span>
          <span v-if="cartQuantity > 0" class="cart-badge">{{ cartQuantity }}</span>
        </button>
      </div>
      <button class="btn-buy" @click="handleBuy">立即购买</button>
    </div>
    <div v-else-if="product" class="bottom-action disabled">
      <button class="btn-sold-out">已售罄</button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { storeToRefs } from 'pinia'
import { useAppStore } from '../stores/merchant'
import { productApi, IMAGE_BASE } from '../api'
import type { Product } from '../stores/types'

function getImageUrl(path: string) {
  if (!path) return ''
  if (path.startsWith('http')) return path
  return IMAGE_BASE + path
}

const route = useRoute()
const router = useRouter()
const store = useAppStore()
const { cartItems } = storeToRefs(store)

const product = ref<Product | null>(null)
const loading = ref(true)
const currentImageIndex = ref(0)

// Parse multiple images from product.imageUrls (comma-separated)
const productImages = computed(() => {
  if (!product.value?.imageUrls) return []
  return product.value.imageUrls.split(',').filter(Boolean)
})

// Get current product's quantity in cart
const cartQuantity = computed(() => {
  if (!product.value) return 0
  const items = cartItems.value
  if (!items || items.length === 0) return 0
  const item = items.find(item => item.productId === product.value!.id)
  return item?.quantity || 0
})

async function loadProduct() {
  loading.value = true
  try {
    const id = Number(route.params.id)
    const res = await productApi.get(id)
    product.value = res.data
  } catch (error) {
    product.value = null
  } finally {
    loading.value = false
  }
}

async function handleAddCart() {
  if (!product.value || product.value.stock === 0) return
  await store.addToCart(product.value.id, 1)
  // Show toast instead of alert
  const toast = document.createElement('div')
  toast.className = 'toast-success'
  toast.textContent = '已加入购物车'
  document.body.appendChild(toast)
  setTimeout(() => toast.remove(), 2000)
}

function handleBuy() {
  if (!product.value || product.value.stock === 0) return
  store.addToCart(product.value.id, 1)
  router.push('/checkout')
}

function handleShare() {
  // Copy link to clipboard
  navigator.clipboard.writeText(window.location.href)
  const toast = document.createElement('div')
  toast.className = 'toast-success'
  toast.textContent = '链接已复制'
  document.body.appendChild(toast)
  setTimeout(() => toast.remove(), 2000)
}

onMounted(async () => {
  await Promise.all([
    loadProduct(),
    store.fetchCart()
  ])
})
</script>

<style scoped>
.product-page {
  min-height: 100vh;
  background: #f8f8f8;
  padding-bottom: 80px;
}

/* Header */
.header {
  position: sticky;
  top: 0;
  z-index: 100;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 12px 16px;
  background: white;
  box-shadow: 0 2px 8px rgba(0,0,0,0.06);
}

.back-btn, .share-btn {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  border: none;
  background: #f5f5f5;
  font-size: 18px;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: all 0.2s;
}

.back-btn:hover, .share-btn:hover {
  background: #eee;
}

.header-title {
  font-size: 17px;
  font-weight: 600;
  color: #333;
}

/* Loading */
.loading {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 80px 0;
  color: #999;
}

.loading-spinner {
  width: 40px;
  height: 40px;
  border: 3px solid #f0f0f0;
  border-top-color: #ff6b35;
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
  margin-bottom: 12px;
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

/* Image Gallery */
.image-gallery {
  position: relative;
  background: white;
}

.main-image {
  width: 100%;
  height: 375px;
  overflow: hidden;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #fafafa;
}

.main-image img {
  width: 100%;
  height: 100%;
  object-fit: cover;
  animation: fadeIn 0.3s ease;
}

@keyframes fadeIn {
  from { opacity: 0.8; }
  to { opacity: 1; }
}

.placeholder-image {
  width: 100%;
  height: 375px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #f5f5f5;
}

.placeholder-icon {
  font-size: 80px;
  opacity: 0.3;
}

.image-dots {
  position: absolute;
  bottom: 16px;
  left: 50%;
  transform: translateX(-50%);
  display: flex;
  gap: 8px;
}

.dot {
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background: rgba(255,255,255,0.5);
  cursor: pointer;
  transition: all 0.2s;
}

.dot.active {
  width: 20px;
  border-radius: 4px;
  background: white;
}

.image-counter {
  position: absolute;
  top: 16px;
  right: 16px;
  background: rgba(0,0,0,0.5);
  color: white;
  padding: 4px 12px;
  border-radius: 12px;
  font-size: 12px;
}

/* Info Section */
.info-section {
  margin: 12px 0;
  padding: 0 16px;
}

/* Price Card */
.price-card {
  background: linear-gradient(135deg, #ff6b35 0%, #ff8f5a 100%);
  border-radius: 12px;
  padding: 16px 20px;
  color: white;
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
  box-shadow: 0 4px 12px rgba(255,107,53,0.3);
}

.price-main {
  display: flex;
  align-items: baseline;
  gap: 4px;
}

.currency {
  font-size: 16px;
  font-weight: 500;
}

.price {
  font-size: 36px;
  font-weight: 700;
  letter-spacing: -1px;
}

.original-price {
  font-size: 14px;
  text-decoration: line-through;
  opacity: 0.7;
  margin-left: 8px;
}

.discount-tag {
  background: rgba(255,255,255,0.2);
  padding: 4px 10px;
  border-radius: 12px;
  font-size: 12px;
  font-weight: 500;
}

/* Product Header */
.product-header {
  background: white;
  border-radius: 12px;
  padding: 16px;
  margin-bottom: 12px;
}

.product-name {
  font-size: 18px;
  font-weight: 600;
  color: #1a1a1a;
  margin: 0 0 12px;
  line-height: 1.4;
}

.tags {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}

.tag {
  font-size: 11px;
  padding: 4px 10px;
  background: #fff3e0;
  color: #ff6b35;
  border-radius: 4px;
  font-weight: 500;
}

/* Stock Status */
.stock-status {
  background: white;
  border-radius: 12px;
  padding: 14px 16px;
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 12px;
  font-size: 14px;
  color: #333;
}

.stock-status.out-of-stock {
  color: #999;
  background: #f9f9f9;
}

.stock-icon {
  font-size: 16px;
}

/* Description */
.description {
  background: white;
  border-radius: 12px;
  padding: 16px;
}

.description p {
  margin: 0;
  font-size: 14px;
  color: #666;
  line-height: 1.7;
}

/* Delivery Card */
.delivery-card {
  margin: 12px 16px;
  background: white;
  border-radius: 12px;
  padding: 4px 0;
}

.delivery-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 14px 16px;
}

.delivery-item:not(:last-child) {
  border-bottom: 1px solid #f5f5f5;
}

.delivery-icon {
  font-size: 20px;
}

.delivery-info {
  display: flex;
  flex-direction: column;
  gap: 2px;
}

.delivery-title {
  font-size: 14px;
  font-weight: 500;
  color: #333;
}

.delivery-desc {
  font-size: 12px;
  color: #999;
}

/* Not Found */
.not-found {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 80px 0;
}

.not-found-icon {
  font-size: 64px;
  margin-bottom: 16px;
}

.not-found p {
  color: #999;
  margin-bottom: 20px;
}

.not-found button {
  padding: 10px 24px;
  background: #ff6b35;
  color: white;
  border: none;
  border-radius: 8px;
  font-size: 14px;
  cursor: pointer;
}

/* Bottom Action */
.bottom-action {
  position: fixed;
  bottom: 0;
  left: 0;
  right: 0;
  height: 70px;
  background: white;
  display: flex;
  gap: 12px;
  padding: 10px 16px;
  padding-bottom: calc(10px + env(safe-area-inset-bottom));
  box-shadow: 0 -2px 10px rgba(0,0,0,0.08);
}

.bottom-action.disabled .btn-sold-out {
  flex: 1;
  height: 50px;
  background: #ccc;
  color: white;
  border: none;
  border-radius: 25px;
  font-size: 16px;
  font-weight: 500;
  cursor: not-allowed;
}

.action-left {
  display: flex;
  gap: 8px;
}

.btn-cart {
  width: 56px;
  height: 50px;
  background: white;
  border: 1.5px solid #ff6b35;
  border-radius: 25px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 2px;
  cursor: pointer;
  transition: all 0.2s;
  position: relative;
}

.btn-cart:active {
  background: #fff3f0;
}

.btn-icon {
  font-size: 18px;
}

.btn-cart > span:not(.cart-badge):last-child {
  font-size: 11px;
  color: #ff6b35;
  font-weight: 500;
}

.cart-badge {
  position: absolute;
  top: -4px;
  right: -4px;
  min-width: 18px;
  height: 18px;
  background: #ff6b35;
  color: white;
  border-radius: 9px;
  font-size: 10px;
  font-weight: 600;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 0 4px;
}

.btn-buy {
  flex: 1;
  height: 50px;
  background: linear-gradient(135deg, #ff6b35 0%, #ff8f5a 100%);
  color: white;
  border: none;
  border-radius: 25px;
  font-size: 16px;
  font-weight: 600;
  cursor: pointer;
  box-shadow: 0 4px 12px rgba(255,107,53,0.35);
  transition: all 0.2s;
}

.btn-buy:active {
  transform: scale(0.98);
}

/* Toast */
:global(.toast-success) {
  position: fixed;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  background: rgba(0,0,0,0.75);
  color: white;
  padding: 12px 24px;
  border-radius: 8px;
  font-size: 14px;
  z-index: 9999;
  animation: toastIn 0.3s ease;
}

@keyframes toastIn {
  from {
    opacity: 0;
    transform: translate(-50%, -50%) scale(0.9);
  }
  to {
    opacity: 1;
    transform: translate(-50%, -50%) scale(1);
  }
}
</style>