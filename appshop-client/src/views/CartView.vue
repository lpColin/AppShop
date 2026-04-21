<template>
  <div class="cart-page">
    <div class="header">
      <span>购物车</span>
      <button v-if="cartItems.length > 0" class="edit-btn" @click="isEditing = !isEditing">
        {{ isEditing ? '完成' : '编辑' }}
      </button>
    </div>

    <div v-if="cartItems.length === 0" class="empty">
      <div class="empty-icon">🛒</div>
      <p>购物车是空的</p>
      <button @click="$router.push('/')">去逛逛</button>
    </div>

    <div v-else class="cart-list">
      <div v-for="item in cartItems" :key="item.id" class="cart-item">
        <div class="item-check">
          <input
            type="checkbox"
            :checked="selectedItems.includes(item.id)"
            @change="toggleSelect(item.id)"
          />
        </div>
        <img v-if="item.productImageUrl" :src="getImageUrl(item.productImageUrl)" class="item-image" />
        <div class="item-info">
          <h3>{{ item.productName }}</h3>
          <p class="price">¥{{ item.productPrice }}</p>
        </div>
        <div class="item-control">
          <div class="quantity-control">
            <button @click="decreaseQty(item)">-</button>
            <span>{{ item.quantity }}</span>
            <button @click="increaseQty(item)">+</button>
          </div>
          <button v-if="isEditing" class="delete-btn" @click="removeItem(item.id)">删除</button>
        </div>
      </div>
    </div>

    <div v-if="cartItems.length > 0" class="summary">
      <div class="summary-info">
        <span>共{{ totalCount }}件商品</span>
        <span>合计: ¥{{ totalAmount.toFixed(2) }}</span>
      </div>
      <button class="checkout-btn" @click="goCheckout" :disabled="selectedItems.length === 0">
        去结算
      </button>
    </div>

    <nav class="bottom-nav">
      <router-link to="/" class="nav-item">
        <span class="icon">🏠</span>
        <span>首页</span>
      </router-link>
      <router-link to="/cart" class="nav-item active">
        <span class="icon">🛒</span>
        <span>购物车</span>
      </router-link>
      <router-link to="/profile" class="nav-item">
        <span class="icon">👤</span>
        <span>我的</span>
      </router-link>
    </nav>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAppStore } from '../stores/merchant'
import { IMAGE_BASE } from '../api'
import type { CartItem } from '../stores/types'

function getImageUrl(path: string) {
  if (!path) return ''
  if (path.startsWith('http')) return path
  return IMAGE_BASE + path
}

const router = useRouter()
const store = useAppStore()

const cartItems = computed(() => store.cartItems)
const isEditing = ref(false)
const selectedItems = ref<number[]>([])

const totalCount = computed(() => {
  return cartItems.value
    .filter(item => selectedItems.value.includes(item.id))
    .reduce((sum, item) => sum + item.quantity, 0)
})

const totalAmount = computed(() => {
  return cartItems.value
    .filter(item => selectedItems.value.includes(item.id))
    .reduce((sum, item) => sum + (item.productPrice || 0) * item.quantity, 0)
})

function toggleSelect(id: number) {
  const index = selectedItems.value.indexOf(id)
  if (index === -1) {
    selectedItems.value.push(id)
  } else {
    selectedItems.value.splice(index, 1)
  }
}

async function increaseQty(item: CartItem) {
  await store.updateCartItem(item.id, item.quantity + 1)
}

async function decreaseQty(item: CartItem) {
  if (item.quantity > 1) {
    await store.updateCartItem(item.id, item.quantity - 1)
  }
}

async function removeItem(id: number) {
  await store.removeCartItem(id)
  selectedItems.value = selectedItems.value.filter(i => i !== id)
}

function goCheckout() {
  if (selectedItems.value.length === 0) return
  router.push('/checkout')
}

onMounted(async () => {
  await store.fetchCart()
  selectedItems.value = cartItems.value.map(item => item.id)
})
</script>

<style scoped>
.cart-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding-bottom: 140px;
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

.header span {
  font-size: 18px;
  font-weight: bold;
}

.edit-btn {
  background: none;
  border: none;
  color: #ff6b35;
  font-size: 14px;
  cursor: pointer;
}

.empty {
  text-align: center;
  padding: 80px 20px;
}

.empty-icon {
  font-size: 60px;
  margin-bottom: 16px;
}

.empty p {
  color: #888;
  margin-bottom: 20px;
}

.empty button {
  padding: 10px 30px;
  background: #ff6b35;
  color: white;
  border: none;
  border-radius: 20px;
  cursor: pointer;
}

.cart-list {
  padding: 12px;
}

.cart-item {
  display: flex;
  align-items: center;
  gap: 12px;
  background: white;
  border-radius: 8px;
  padding: 12px;
  margin-bottom: 12px;
}

.item-check input {
  width: 20px;
  height: 20px;
}

.item-image {
  width: 80px;
  height: 80px;
  border-radius: 8px;
  object-fit: cover;
}

.item-info {
  flex: 1;
  min-width: 0;
}

.item-info h3 {
  margin: 0 0 4px;
  font-size: 14px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.item-info .price {
  color: #ff6b35;
  margin: 0;
}

.item-control {
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 8px;
}

.quantity-control {
  display: flex;
  align-items: center;
}

.quantity-control button {
  width: 28px;
  height: 28px;
  border: 1px solid #ddd;
  background: white;
  font-size: 16px;
  cursor: pointer;
}

.quantity-control span {
  width: 36px;
  text-align: center;
}

.delete-btn {
  background: none;
  border: none;
  color: #e17055;
  font-size: 12px;
  cursor: pointer;
}

.summary {
  position: fixed;
  bottom: 60px;
  left: 0;
  right: 0;
  background: white;
  padding: 12px 16px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  border-top: 1px solid #eee;
}

.summary-info {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.summary-info span:first-child {
  font-size: 12px;
  color: #888;
}

.summary-info span:last-child {
  font-size: 16px;
  color: #ff6b35;
  font-weight: bold;
}

.checkout-btn {
  padding: 12px 32px;
  background: #ff6b35;
  color: white;
  border: none;
  border-radius: 20px;
  font-size: 15px;
  cursor: pointer;
}

.checkout-btn:disabled {
  background: #ccc;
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
