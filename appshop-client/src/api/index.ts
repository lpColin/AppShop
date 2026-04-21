import axios from 'axios'

const API_BASE = 'http://localhost:5107/api'
const IMAGE_BASE = 'http://localhost:5107'

const api = axios.create({
  baseURL: API_BASE,
  timeout: 10000,
  headers: {
    'Content-Type': 'application/json'
  }
})

export { IMAGE_BASE }

// Merchant APIs
export const merchantApi = {
  get: (id: number) => api.get(`/Merchants/${id}`),
  getDeliveryConfig: (id: number) => api.get(`/Merchants/${id}/delivery-config`),
  update: (id: number, data: any) => api.put(`/Merchants/${id}`, data)
}

// Category APIs
export const categoryApi = {
  list: (merchantId: number) => api.get('/Categories', { params: { merchantId } }),
  create: (data: any) => api.post('/Categories', data),
  update: (id: number, data: any) => api.put(`/Categories/${id}`, data),
  delete: (id: number) => api.delete(`/Categories/${id}`)
}

// Product APIs
export const productApi = {
  list: (merchantId: number, categoryId?: number, keyword?: string) =>
    api.get('/Products', { params: { merchantId, categoryId, keyword } }),
  get: (id: number) => api.get(`/Products/${id}`),
  create: (data: any) => api.post('/Products', data),
  update: (id: number, data: any) => api.put(`/Products/${id}`, data),
  delete: (id: number) => api.delete(`/Products/${id}`)
}

// Cart APIs
export const cartApi = {
  list: (merchantId: number) => api.get('/Cart', { params: { merchantId } }),
  add: (data: { merchantId: number, productId: number, quantity: number }) => api.post('/Cart', data),
  update: (id: number, quantity: number) => api.put(`/Cart/${id}`, quantity),
  delete: (id: number) => api.delete(`/Cart/${id}`),
  clear: (merchantId: number) => api.delete('/Cart', { params: { merchantId } })
}

// Address APIs
export const addressApi = {
  list: () => api.get('/Addresses'),
  getDefault: () => api.get('/Addresses/default'),
  create: (data: any) => api.post('/Addresses', data),
  update: (id: number, data: any) => api.put(`/Addresses/${id}`, data),
  delete: (id: number) => api.delete(`/Addresses/${id}`)
}

// Order APIs
export const orderApi = {
  list: (merchantId: number) => api.get('/Orders', { params: { merchantId } }),
  getByNo: (orderNo: string) => api.get(`/Orders/no/${orderNo}`),
  create: (data: any) => api.post('/Orders', data),
  pay: (id: number) => api.put(`/Orders/${id}/pay`),
  cancel: (id: number) => api.put(`/Orders/${id}/cancel`),
  accept: (id: number) => api.put(`/Orders/${id}/accept`),
  complete: (id: number) => api.put(`/Orders/${id}/complete`),
  uploadPaymentScreenshot: (id: number, file: File) => {
    const formData = new FormData()
    formData.append('file', file)
    return api.put(`/Orders/${id}/payment-screenshot`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    })
  }
}

export default api
