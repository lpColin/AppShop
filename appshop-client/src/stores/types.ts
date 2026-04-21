export interface Merchant {
  id: number
  name: string
  description?: string
  avatar?: string
  backgroundImage?: string
  phone?: string
  address?: string
  businessHours?: string
  notice?: string
  isOpen: boolean
  enableSelfPickup: boolean
  enableDelivery: boolean
  deliveryFee: number
  freeDeliveryThreshold: number
  deliveryNote?: string
  selfPickupNote?: string
  paymentQrCode?: string
}

export interface Category {
  id: number
  merchantId: number
  name: string
  sortOrder: number
  isEnabled: boolean
}

export interface Product {
  id: number
  merchantId: number
  categoryId?: number
  name: string
  description?: string
  imageUrl?: string
  imageUrls?: string
  price: number
  originalPrice?: number
  stock: number
  tags?: string
  isOnline: boolean
}

export interface CartItem {
  id: number
  merchantId: number
  productId: number
  quantity: number
  productName?: string
  productPrice?: number
  productImageUrl?: string
  stock?: number
}

export interface Address {
  id: number
  contactName: string
  contactPhone: string
  addressText: string
  doorNumber?: string
  isDefault: boolean
}

export interface Order {
  id: number
  orderNo: string
  merchantId: number
  status: number
  deliveryType: number
  totalAmount: number
  deliveryFee: number
  actualAmount: number
  pickupName?: string
  pickupPhone?: string
  addressId?: number
  deliveryAddress?: string
  deliveryDoorNumber?: string
  deliveryContactName?: string
  deliveryContactPhone?: string
  remark?: string
  createdAt: string
  paidAt?: string
  completedAt?: string
  paymentScreenshot?: string
  orderItems?: OrderItem[]
}

export interface OrderItem {
  id: number
  orderId: number
  productId: number
  productName: string
  productImage?: string
  unitPrice: number
  quantity: number
  subTotal: number
}
