<template>
  <div class="checkout-page">
    <div class="header">
      <button @click="$router.back()">← 返回</button>
      <span>确认订单</span>
      <span></span>
    </div>

    <div class="content">
      <!-- Delivery Type -->
      <div class="section delivery-type">
        <h3>配送方式</h3>
        <div class="type-options">
          <label v-if="deliveryConfig.enableDelivery" :class="{ active: deliveryType === 1 }">
            <input type="radio" v-model="deliveryType" :value="1" />
            <span>送货上门</span>
          </label>
          <label v-if="deliveryConfig.enableSelfPickup" :class="{ active: deliveryType === 0 }">
            <input type="radio" v-model="deliveryType" :value="0" />
            <span>到店自提</span>
          </label>
        </div>
      </div>

      <!-- Self Pickup Info -->
      <div v-if="deliveryType === 0" class="section pickup-info">
        <h3>自提信息</h3>
        <p class="pickup-address">📍 {{ merchant?.address }}</p>
        <p class="pickup-time">🕐 {{ merchant?.selfPickupNote || '09:00-21:00' }}</p>
        <div class="form-item">
          <label>提货人姓名</label>
          <input v-model="pickupName" placeholder="请输入提货人姓名" />
        </div>
        <div class="form-item">
          <label>提货人电话</label>
          <input v-model="pickupPhone" placeholder="请输入提货人电话" />
        </div>
      </div>

      <!-- Delivery Info -->
      <div v-if="deliveryType === 1" class="section delivery-info">
        <h3>收货地址</h3>
        <div v-if="defaultAddress" class="address-card">
          <p class="contact">{{ defaultAddress.contactName }} {{ defaultAddress.contactPhone }}</p>
          <p class="address">{{ defaultAddress.addressText }} {{ defaultAddress.doorNumber }}</p>
        </div>
        <div v-else class="no-address">
          <button @click="$router.push('/addresses')">+ 添加收货地址</button>
        </div>
      </div>

      <!-- Order Items -->
      <div class="section order-items">
        <h3>订单商品</h3>
        <div v-for="item in cartItems" :key="item.id" class="order-item">
          <img v-if="item.productImageUrl" :src="getImageUrl(item.productImageUrl)" />
          <div class="item-info">
            <h4>{{ item.productName }}</h4>
            <p class="qty">x{{ item.quantity }}</p>
          </div>
          <p class="subtotal">¥{{ ((item.productPrice || 0) * item.quantity).toFixed(2) }}</p>
        </div>
      </div>

      <!-- Remark -->
      <div class="section remark">
        <h3>备注</h3>
        <input v-model="remark" placeholder="请输入备注信息（选填）" />
      </div>

      <!-- Amount Summary -->
      <div class="section amount-summary">
        <div class="amount-row">
          <span>商品总金额</span>
          <span>¥{{ totalAmount.toFixed(2) }}</span>
        </div>
        <div class="amount-row">
          <span>配送费</span>
          <span>¥{{ deliveryFee.toFixed(2) }}</span>
        </div>
        <div class="amount-row total">
          <span>应付总额</span>
          <span class="total-price">¥{{ actualAmount.toFixed(2) }}</span>
        </div>
      </div>
    </div>

    <div class="bottom-action">
      <button class="submit-btn" @click="handleSubmit" :disabled="!canSubmit">
        提交订单
      </button>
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
          <span class="amount">¥{{ actualAmount.toFixed(2) }}</span>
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

    <!-- Success Modal -->
    <div v-if="showSuccess" class="success-modal">
      <div class="success-content">
        <div class="success-icon">⏳</div>
        <h2>待商家审核</h2>
        <p class="amount">¥{{ actualAmount.toFixed(2) }}</p>
        <div class="order-info">
          <p>订单号: {{ createdOrder?.orderNo }}</p>
          <p style="color: #888; font-size: 12px; margin-top: 8px;">商家审核通过后订单将变为已支付</p>
        </div>
        <div class="success-actions">
          <button @click="goOrderDetail">查看订单</button>
          <button @click="goHome">返回首页</button>
        </div>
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
const cartItems = computed(() => store.cartItems)
const defaultAddress = computed(() => store.defaultAddress)

const deliveryType = ref<number>(1)
const pickupName = ref('')
const pickupPhone = ref('')
const remark = ref('')
const showSuccess = ref(false)
const showPayment = ref(false)
const createdOrder = ref<Order | null>(null)
const screenshotFile = ref<File | null>(null)
const submitting = ref(false)

const deliveryConfig = ref({
  enableDelivery: true,
  enableSelfPickup: true,
  deliveryFee: 5,
  freeDeliveryThreshold: 29
})

const totalAmount = computed(() => {
  return cartItems.value.reduce((sum, item) => sum + (item.productPrice || 0) * item.quantity, 0)
})

const deliveryFee = computed(() => {
  if (deliveryType.value === 0) return 0
  return totalAmount.value >= deliveryConfig.value.freeDeliveryThreshold ? 0 : deliveryConfig.value.deliveryFee
})

const actualAmount = computed(() => totalAmount.value + deliveryFee.value)

const canSubmit = computed(() => {
  if (cartItems.value.length === 0) return false
  if (deliveryType.value === 0) {
    return pickupName.value && pickupPhone.value
  }
  return deliveryType.value === 1 && defaultAddress.value
})

async function handleSubmit() {
  if (!canSubmit.value) return

  const orderData: any = {
    merchantId: store.merchantId,
    deliveryType: deliveryType.value,
    remark: remark.value
  }

  if (deliveryType.value === 0) {
    orderData.pickupName = pickupName.value
    orderData.pickupPhone = pickupPhone.value
  } else {
    orderData.addressId = defaultAddress.value?.id
  }

  const order = await store.createOrder(orderData)
  createdOrder.value = order

  // Show payment modal instead of auto-pay
  showPayment.value = true
}

function closePayment() {
  showPayment.value = false
  router.push('/')
}

function handleScreenshotChange(e: Event) {
  const file = (e.target as HTMLInputElement).files?.[0]
  if (file) {
    screenshotFile.value = file
  }
}

async function submitPayment() {
  if (!screenshotFile.value || !createdOrder.value) return

  submitting.value = true
  try {
    await orderApi.uploadPaymentScreenshot(createdOrder.value.id, screenshotFile.value)
    showPayment.value = false
    showSuccess.value = true
  } catch (error) {
    alert('上传失败，请重试')
  } finally {
    submitting.value = false
  }
}

function goOrderDetail() {
  if (createdOrder.value) {
    router.push(`/order/${createdOrder.value.orderNo}`)
  }
}

function goHome() {
  router.push('/')
}

onMounted(async () => {
  await store.fetchCart()
  await store.fetchDefaultAddress()

  if (merchant.value) {
    deliveryConfig.value = {
      enableDelivery: merchant.value.enableDelivery,
      enableSelfPickup: merchant.value.enableSelfPickup,
      deliveryFee: merchant.value.deliveryFee,
      freeDeliveryThreshold: merchant.value.freeDeliveryThreshold
    }
    deliveryType.value = merchant.value.enableDelivery ? 1 : 0
  }
})
</script>

<style scoped>
.checkout-page {
  min-height: 100vh;
  background: #f5f5f5;
  padding-bottom: 70px;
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

.type-options {
  display: flex;
  gap: 12px;
}

.type-options label {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 12px;
  border: 1px solid #ddd;
  border-radius: 8px;
  cursor: pointer;
}

.type-options label.active {
  border-color: #ff6b35;
  background: #fff3e0;
  color: #ff6b35;
}

.type-options input {
  display: none;
}

.pickup-address, .pickup-time {
  margin: 4px 0;
  color: #666;
  font-size: 14px;
}

.form-item {
  margin-top: 12px;
}

.form-item label {
  display: block;
  margin-bottom: 6px;
  color: #888;
  font-size: 13px;
}

.form-item input {
  width: 100%;
  padding: 10px 12px;
  border: 1px solid #ddd;
  border-radius: 6px;
  box-sizing: border-box;
}

.address-card {
  padding: 12px;
  background: #f9f9f9;
  border-radius: 8px;
}

.address-card .contact {
  font-size: 15px;
  margin: 0 0 4px;
}

.address-card .address {
  color: #666;
  font-size: 13px;
  margin: 0;
}

.no-address button {
  width: 100%;
  padding: 12px;
  background: white;
  border: 1px dashed #ddd;
  border-radius: 8px;
  color: #ff6b35;
  cursor: pointer;
}

.order-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 8px 0;
  border-bottom: 1px solid #f0f0f0;
}

.order-item:last-child {
  border-bottom: none;
}

.order-item img {
  width: 60px;
  height: 60px;
  border-radius: 6px;
  object-fit: cover;
}

.order-item .item-info {
  flex: 1;
}

.order-item .item-info h4 {
  margin: 0;
  font-size: 14px;
}

.order-item .qty {
  color: #888;
  font-size: 12px;
  margin: 4px 0 0;
}

.order-item .subtotal {
  color: #333;
  font-weight: bold;
  margin: 0;
}

.remark input {
  width: 100%;
  padding: 10px 12px;
  border: 1px solid #ddd;
  border-radius: 6px;
  box-sizing: border-box;
}

.amount-row {
  display: flex;
  justify-content: space-between;
  padding: 8px 0;
  color: #666;
}

.amount-row.total {
  border-top: 1px solid #eee;
  margin-top: 8px;
  padding-top: 12px;
  font-weight: bold;
  color: #333;
}

.total-price {
  color: #ff6b35;
  font-size: 18px;
}

.bottom-action {
  position: fixed;
  bottom: 0;
  left: 0;
  right: 0;
  padding: 12px 16px;
  background: white;
  border-top: 1px solid #eee;
}

.submit-btn {
  width: 100%;
  padding: 14px;
  background: #ff6b35;
  color: white;
  border: none;
  border-radius: 8px;
  font-size: 16px;
  cursor: pointer;
}

.submit-btn:disabled {
  background: #ccc;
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

/* Success Modal */
.success-modal {
  position: fixed;
  inset: 0;
  background: rgba(0,0,0,0.5);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 100;
}

.success-content {
  background: white;
  border-radius: 16px;
  padding: 32px;
  text-align: center;
  width: 300px;
}

.success-icon {
  width: 60px;
  height: 60px;
  background: #f39c12;
  color: white;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 32px;
  margin: 0 auto 16px;
}

.success-content h2 {
  margin: 0 0 8px;
}

.success-content .amount {
  font-size: 28px;
  color: #ff6b35;
  font-weight: bold;
  margin: 0 0 16px;
}

.order-info {
  background: #f5f5f5;
  padding: 12px;
  border-radius: 8px;
  margin-bottom: 20px;
}

.order-info p {
  margin: 0;
  font-size: 13px;
  color: #666;
}

.success-actions {
  display: flex;
  gap: 12px;
}

.success-actions button {
  flex: 1;
  padding: 12px;
  border-radius: 8px;
  font-size: 14px;
  cursor: pointer;
}

.success-actions button:first-child {
  background: #ff6b35;
  color: white;
  border: none;
}

.success-actions button:last-child {
  background: white;
  color: #666;
  border: 1px solid #ddd;
}
</style>
