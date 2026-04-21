<template>
  <div class="home">
    <!-- Merchant Header -->
    <div class="merchant-header" :style="{ backgroundImage: `url(${getImageUrl(merchant?.backgroundImage || '')})` }">
      <div class="header-overlay">
        <div class="merchant-info">
          <img v-if="merchant?.avatar" :src="getImageUrl(merchant.avatar)" class="merchant-avatar" />
          <div class="merchant-text">
            <h1>{{ merchant?.name }}</h1>
            <p class="status">
              <span v-if="merchant?.isOpen" class="open">营业中</span>
              <span v-else class="closed">已打烊</span>
              <span class="hours">{{ merchant?.businessHours }}</span>
            </p>
            <p class="address">{{ merchant?.address }}</p>
          </div>
        </div>
      </div>
    </div>

    <!-- Search Bar -->
    <div class="search-bar">
      <input
        v-model="searchKeyword"
        type="text"
        placeholder="搜索商品..."
        @keyup.enter="handleSearch"
      />
      <button @click="handleSearch">搜索</button>
    </div>

    <!-- Main Content: Category + Products -->
    <div class="main-content">
      <!-- Category Sidebar -->
      <div class="category-sidebar">
        <div
          :class="['category-item', { active: selectedCategoryId === null }]"
          @click="selectCategory(null)"
        >
          全部
        </div>
        <div
          v-for="cat in categories"
          :key="cat.id"
          :class="['category-item', { active: selectedCategoryId === cat.id }]"
          @click="selectCategory(cat.id)"
        >
          {{ cat.name }}
        </div>
      </div>

      <!-- Product List -->
      <div class="product-list">
      <div v-if="loading" class="loading">加载中...</div>
      <div v-else-if="products.length === 0" class="empty">暂无商品</div>
      <div v-else>
        <div v-for="product in products" :key="product.id" class="product-card" @click="goToProduct(product)">
          <img v-if="product.imageUrl" :src="getImageUrl(product.imageUrl)" class="product-image" />
          <div class="product-info">
            <h3>{{ product.name }}</h3>
            <p class="desc">{{ product.description }}</p>
            <div class="tags" v-if="product.tags">
              <span v-for="tag in product.tags.split(',')" :key="tag" class="tag">{{ tag }}</span>
            </div>
            <div class="price-row">
              <span class="price">¥{{ product.price }}</span>
              <span v-if="product.originalPrice" class="original">¥{{ product.originalPrice }}</span>
            </div>
            <div class="stock-info" v-if="product.stock === 0">
              <span class="out-stock">库存不足</span>
            </div>
          </div>
          <div class="product-actions" @click.stop>
            <button class="btn-add-cart" @click="handleAddCart(product)" :disabled="product.stock === 0">
              加购
            </button>
            <button class="btn-buy" @click="handleBuy(product)" :disabled="product.stock === 0">
              立即购买
            </button>
          </div>
        </div>
      </div>
    </div>
    </div>

    <!-- Buy Now Modal -->
    <div v-if="showBuyModal" class="modal-overlay" @click.self="showBuyModal = false">
      <div class="modal-content">
        <button class="modal-close" @click="showBuyModal = false">×</button>
        <div class="modal-product">
          <img v-if="selectedProduct?.imageUrl" :src="getImageUrl(selectedProduct.imageUrl)" />
          <div class="modal-product-info">
            <h3>{{ selectedProduct?.name }}</h3>
            <p class="price">¥{{ selectedProduct?.price }}</p>
          </div>
        </div>
        <div class="quantity-selector">
          <span>数量</span>
          <div class="quantity-control">
            <button @click="buyQuantity > 1 && buyQuantity--">-</button>
            <input v-model.number="buyQuantity" type="number" min="1" />
            <button @click="buyQuantity++">+</button>
          </div>
        </div>
        <div class="subtotal">
          小计: ¥{{ ((selectedProduct?.price || 0) * buyQuantity).toFixed(2) }}
        </div>
        <button class="btn-confirm" @click="confirmBuy">确认购买</button>
      </div>
    </div>

    <!-- Toast -->
    <div v-if="toast.show" class="toast">{{ toast.message }}</div>

    <!-- Bottom Navigation -->
    <nav class="bottom-nav">
      <router-link to="/" class="nav-item">
        <span class="icon">🏠</span>
        <span>首页</span>
      </router-link>
      <router-link to="/cart" class="nav-item">
        <span class="icon">🛒</span>
        <span>购物车</span>
        <span v-if="cartCount > 0" class="badge">{{ cartCount }}</span>
      </router-link>
      <router-link to="/profile" class="nav-item">
        <span class="icon">👤</span>
        <span>我的</span>
      </router-link>
    </nav>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAppStore } from '../stores/merchant'
import { IMAGE_BASE } from '../api'
import type { Product } from '../stores/types'

function getImageUrl(path: string) {
  if (!path) return ''
  if (path.startsWith('http')) return path
  return IMAGE_BASE + path
}

const router = useRouter()
const store = useAppStore()

const merchant = computed(() => store.merchant)
const categories = computed(() => store.categories)
const products = computed(() => store.products)
const cartCount = computed(() => store.cartCount)

const loading = ref(false)
const searchKeyword = ref('')
const selectedCategoryId = ref<number | null>(null)

const showBuyModal = ref(false)
const selectedProduct = ref<Product | null>(null)
const buyQuantity = ref(1)

const toast = ref({ show: false, message: '' })

function showToast(message: string) {
  toast.value = { show: true, message }
  setTimeout(() => {
    toast.value.show = false
  }, 2000)
}

async function selectCategory(categoryId: number | null) {
  selectedCategoryId.value = categoryId
  await loadProducts()
}

async function loadProducts() {
  loading.value = true
  try {
    await store.fetchProducts(selectedCategoryId.value || undefined, searchKeyword.value || undefined)
  } finally {
    loading.value = false
  }
}

async function handleSearch() {
  await loadProducts()
}

async function handleAddCart(product: Product) {
  if (product.stock === 0) return
  await store.addToCart(product.id, 1)
  showToast('已加入购物车')
}

function handleBuy(product: Product) {
  if (product.stock === 0) return
  selectedProduct.value = product
  buyQuantity.value = 1
  showBuyModal.value = true
}

function goToProduct(product: Product) {
  router.push(`/product/${product.id}`)
}

async function confirmBuy() {
  if (!selectedProduct.value) return
  showBuyModal.value = false
  await store.addToCart(selectedProduct.value.id, buyQuantity.value)
  router.push('/checkout')
}

onMounted(async () => {
  await store.fetchMerchant()
  await store.fetchCategories()
  await store.fetchProducts()
  await store.fetchCart()
})
</script>

<style scoped>
.home {
  min-height: 100vh;
  background: #f5f5f5;
  padding-bottom: 70px;
  display: flex;
  flex-direction: column;
}

.merchant-header {
  height: 160px;
  background-size: cover;
  background-position: center;
  position: relative;
}

.header-overlay {
  position: absolute;
  inset: 0;
  background: linear-gradient(rgba(0,0,0,0.3), rgba(0,0,0,0.6));
  display: flex;
  align-items: flex-end;
  padding: 20px;
}

.merchant-info {
  display: flex;
  align-items: center;
  color: white;
}

.merchant-avatar {
  width: 60px;
  height: 60px;
  border-radius: 50%;
  border: 2px solid white;
  margin-right: 12px;
}

.merchant-text h1 {
  margin: 0;
  font-size: 18px;
}

.status {
  display: flex;
  align-items: center;
  gap: 8px;
  margin: 4px 0;
  font-size: 13px;
}

.open { color: #00b894; }
.closed { color: #ccc; }
.hours { color: rgba(255,255,255,0.8); }

.address {
  font-size: 12px;
  color: rgba(255,255,255,0.8);
  margin: 0;
}

.search-bar {
  display: flex;
  padding: 12px;
  background: white;
}

.search-bar input {
  flex: 1;
  padding: 10px 12px;
  border: 1px solid #ddd;
  border-radius: 4px 0 0 4px;
  outline: none;
}

.search-bar button {
  padding: 10px 20px;
  background: #ff6b35;
  color: white;
  border: none;
  border-radius: 0 4px 4px 0;
  cursor: pointer;
}

.main-content {
  display: flex;
  flex: 1;
  overflow: hidden;
}

.category-sidebar {
  width: 80px;
  min-width: 80px;
  background: white;
  overflow-y: auto;
}

.category-item {
  padding: 14px 8px;
  text-align: center;
  font-size: 13px;
  color: #666;
  border-left: 3px solid transparent;
  cursor: pointer;
  transition: all 0.2s;
}

.category-item.active {
  background: #fff3f0;
  color: #ff6b35;
  border-left-color: #ff6b35;
  font-weight: bold;
}

.product-list {
  flex: 1;
  padding: 0 12px;
  overflow-y: auto;
  max-height: calc(100vh - 300px);
}

.product-card {
  background: white;
  border-radius: 8px;
  padding: 12px;
  margin-bottom: 12px;
  display: flex;
  gap: 12px;
  cursor: pointer;
}

.product-image {
  width: 100px;
  height: 100px;
  border-radius: 8px;
  object-fit: cover;
}

.product-info {
  flex: 1;
  min-width: 0;
}

.product-info h3 {
  margin: 0 0 4px;
  font-size: 15px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.desc {
  color: #888;
  font-size: 12px;
  margin: 0 0 6px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.tags {
  display: flex;
  gap: 4px;
  margin-bottom: 6px;
}

.tag {
  font-size: 10px;
  padding: 2px 6px;
  background: #fff3e0;
  color: #ff6b35;
  border-radius: 2px;
}

.price-row {
  display: flex;
  align-items: center;
  gap: 8px;
}

.price {
  color: #ff6b35;
  font-size: 18px;
  font-weight: bold;
}

.original {
  color: #999;
  font-size: 12px;
  text-decoration: line-through;
}

.stock-info {
  margin-top: 4px;
}

.out-stock {
  font-size: 12px;
  color: #e17055;
}

.product-actions {
  display: flex;
  flex-direction: column;
  gap: 8px;
  justify-content: center;
}

.product-actions button {
  padding: 8px 12px;
  border-radius: 4px;
  font-size: 13px;
  cursor: pointer;
  border: none;
}

.btn-add-cart {
  background: white;
  color: #ff6b35;
  border: 1px solid #ff6b35 !important;
}

.btn-buy {
  background: #ff6b35;
  color: white;
}

.product-actions button:disabled {
  background: #ccc;
  color: #888;
  border-color: #ccc !important;
}

.loading, .empty {
  text-align: center;
  padding: 40px;
  color: #888;
}

/* Modal */
.modal-overlay {
  position: fixed;
  inset: 0;
  background: rgba(0,0,0,0.5);
  display: flex;
  align-items: flex-end;
  z-index: 100;
}

.modal-content {
  background: white;
  width: 100%;
  border-radius: 16px 16px 0 0;
  padding: 20px;
  position: relative;
}

.modal-close {
  position: absolute;
  top: 10px;
  right: 10px;
  background: none;
  border: none;
  font-size: 24px;
  color: #888;
  cursor: pointer;
}

.modal-product {
  display: flex;
  gap: 12px;
  margin-bottom: 20px;
}

.modal-product img {
  width: 80px;
  height: 80px;
  border-radius: 8px;
  object-fit: cover;
}

.modal-product-info h3 {
  margin: 0 0 8px;
}

.modal-product-info .price {
  color: #ff6b35;
  font-size: 20px;
  font-weight: bold;
}

.quantity-selector {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}

.quantity-control {
  display: flex;
  align-items: center;
}

.quantity-control button {
  width: 32px;
  height: 32px;
  border: 1px solid #ddd;
  background: white;
  font-size: 18px;
  cursor: pointer;
}

.quantity-control input {
  width: 50px;
  height: 32px;
  border: 1px solid #ddd;
  text-align: center;
  margin: 0 8px;
}

.subtotal {
  text-align: right;
  font-size: 16px;
  margin-bottom: 20px;
  color: #ff6b35;
}

.btn-confirm {
  width: 100%;
  padding: 14px;
  background: #ff6b35;
  color: white;
  border: none;
  border-radius: 8px;
  font-size: 16px;
  cursor: pointer;
}

/* Toast */
.toast {
  position: fixed;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  background: rgba(0,0,0,0.7);
  color: white;
  padding: 12px 24px;
  border-radius: 8px;
  z-index: 200;
}

/* Bottom Nav */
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
  position: relative;
}

.nav-item .icon {
  font-size: 22px;
  margin-bottom: 2px;
}

.nav-item.router-link-active {
  color: #ff6b35;
}

.badge {
  position: absolute;
  top: -4px;
  right: -8px;
  background: #ff6b35;
  color: white;
  font-size: 10px;
  padding: 2px 6px;
  border-radius: 10px;
  min-width: 18px;
  text-align: center;
}
</style>
