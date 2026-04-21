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

// Upload API
export const uploadApi = {
  upload: (file: File) => {
    const formData = new FormData()
    formData.append('file', file)
    return axios.post(`${API_BASE}/Uploads`, formData, {
      headers: {
        'Content-Type': 'multipart/form-data'
      }
    }).then(res => ({
      ...res,
      data: IMAGE_BASE + res.data
    }))
  },
  delete: (filePath: string) => {
    // filePath is like /uploads/xxx.jpg, we need to send the path relative to uploads
    const relativePath = filePath.replace('/uploads/', '')
    return axios.delete(`${API_BASE}/Uploads/${relativePath}`)
  }
}

export { IMAGE_BASE }

// Merchant APIs
export const merchantApi = {
  get: (id: number) => api.get(`/Merchants/${id}`),
  update: (id: number, data: any) => api.put(`/Merchants/${id}`, data)
}

// Category APIs
export const categoryApi = {
  list: (merchantId: number, includeDisabled = false) => api.get('/Categories', { params: { merchantId, includeDisabled } }),
  create: (data: any) => api.post('/Categories', data),
  update: (id: number, data: any) => api.put(`/Categories/${id}`, data),
  delete: (id: number) => api.delete(`/Categories/${id}`)
}

// Product APIs
export const productApi = {
  list: (merchantId: number, categoryId?: number) => api.get('/Products', { params: { merchantId, categoryId } }),
  get: (id: number) => api.get(`/Products/${id}`),
  create: (data: any) => api.post('/Products', data),
  update: (id: number, data: any) => api.put(`/Products/${id}`, data),
  delete: (id: number) => api.delete(`/Products/${id}`)
}

// Order APIs
export const orderApi = {
  list: (merchantId: number) => api.get('/Orders', { params: { merchantId } }),
  getByNo: (orderNo: string) => api.get(`/Orders/no/${orderNo}`),
  accept: (id: number) => api.put(`/Orders/${id}/accept`),
  complete: (id: number) => api.put(`/Orders/${id}/complete`),
  delete: (id: number) => api.delete(`/Orders/${id}`),
  confirmPayment: (id: number) => api.put(`/Orders/${id}/confirm-payment`)
}

export default api
