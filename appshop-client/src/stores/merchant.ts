import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { Merchant, Category, Product, CartItem, Address, Order } from './types'
import { merchantApi, categoryApi, productApi, cartApi, addressApi, orderApi } from '../api'

export const useAppStore = defineStore('app', () => {
  // Merchant
  const merchant = ref<Merchant | null>(null)
  const merchantId = ref<number>(1) // Default merchant

  async function fetchMerchant() {
    try {
      const res = await merchantApi.get(merchantId.value)
      merchant.value = res.data
    } catch (error) {
      console.error('Failed to fetch merchant:', error)
    }
  }

  async function fetchDeliveryConfig() {
    const res = await merchantApi.getDeliveryConfig(merchantId.value)
    return res.data
  }

  // Categories
  const categories = ref<Category[]>([])
  const selectedCategoryId = ref<number | null>(null)

  async function fetchCategories() {
    const res = await categoryApi.list(merchantId.value)
    categories.value = res.data
  }

  // Products
  const products = ref<Product[]>([])

  async function fetchProducts(categoryId?: number, keyword?: string) {
    const res = await productApi.list(merchantId.value, categoryId, keyword)
    products.value = res.data
  }

  // Cart
  const cartItems = ref<CartItem[]>([])
  const cartCount = ref(0)

  async function fetchCart() {
    const res = await cartApi.list(merchantId.value)
    cartItems.value = res.data
    cartCount.value = cartItems.value.reduce((sum, item) => sum + item.quantity, 0)
  }

  async function addToCart(productId: number, quantity: number = 1) {
    await cartApi.add({ merchantId: merchantId.value, productId, quantity })
    await fetchCart()
  }

  async function updateCartItem(id: number, quantity: number) {
    await cartApi.update(id, quantity)
    await fetchCart()
  }

  async function removeCartItem(id: number) {
    await cartApi.delete(id)
    await fetchCart()
  }

  async function clearCart() {
    await cartApi.clear(merchantId.value)
    await fetchCart()
  }

  // Address
  const addresses = ref<Address[]>([])
  const defaultAddress = ref<Address | null>(null)

  async function fetchAddresses() {
    const res = await addressApi.list()
    addresses.value = res.data
  }

  async function fetchDefaultAddress() {
    try {
      const res = await addressApi.getDefault()
      defaultAddress.value = res.data
    } catch (error) {
      defaultAddress.value = null
    }
  }

  async function createAddress(data: Address) {
    await addressApi.create(data)
    await fetchAddresses()
    await fetchDefaultAddress()
  }

  async function updateAddress(id: number, data: Address) {
    await addressApi.update(id, data)
    await fetchAddresses()
    await fetchDefaultAddress()
  }

  async function deleteAddress(id: number) {
    await addressApi.delete(id)
    await fetchAddresses()
    await fetchDefaultAddress()
  }

  // Orders
  const orders = ref<Order[]>([])

  async function fetchOrders() {
    const res = await orderApi.list(merchantId.value)
    orders.value = res.data
  }

  async function createOrder(data: any) {
    const res = await orderApi.create(data)
    await fetchCart()
    return res.data
  }

  async function payOrder(id: number) {
    const res = await orderApi.pay(id)
    return res.data
  }

  async function cancelOrder(id: number) {
    const res = await orderApi.cancel(id)
    return res.data
  }

  return {
    // Merchant
    merchant,
    merchantId,
    fetchMerchant,
    fetchDeliveryConfig,
    // Categories
    categories,
    selectedCategoryId,
    fetchCategories,
    // Products
    products,
    fetchProducts,
    // Cart
    cartItems,
    cartCount,
    fetchCart,
    addToCart,
    updateCartItem,
    removeCartItem,
    clearCart,
    // Address
    addresses,
    defaultAddress,
    fetchAddresses,
    fetchDefaultAddress,
    createAddress,
    updateAddress,
    deleteAddress,
    // Orders
    orders,
    fetchOrders,
    createOrder,
    payOrder,
    cancelOrder
  }
})
