import { useState, useEffect } from 'react'
import { productApi, categoryApi, uploadApi, IMAGE_BASE } from '../api'

interface Product {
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

interface Category {
  id: number
  name: string
}

export default function Products() {
  const [products, setProducts] = useState<Product[]>([])
  const [filteredProducts, setFilteredProducts] = useState<Product[]>([])
  const [categories, setCategories] = useState<Category[]>([])
  const [showModal, setShowModal] = useState(false)
  const [editingProduct, setEditingProduct] = useState<Product | null>(null)
  const merchantId = 1

  const [searchKeyword, setSearchKeyword] = useState('')
  const [filterCategoryId, setFilterCategoryId] = useState<number | null>(null)

  const [form, setForm] = useState({
    name: '',
    categoryId: '',
    price: '',
    originalPrice: '',
    stock: '',
    description: '',
    imageUrls: [] as string[],
    tags: '',
    isOnline: true
  })
  const [uploadingImage, setUploadingImage] = useState(false)

  function getImageUrl(path: string) {
    if (!path) return ''
    if (path.startsWith('http')) return path
    return IMAGE_BASE + path
  }

  useEffect(() => {
    loadData()
  }, [])

  async function loadData() {
    try {
      const [productsRes, categoriesRes] = await Promise.all([
        productApi.list(merchantId),
        categoryApi.list(merchantId)
      ])
      setProducts(productsRes.data)
      setFilteredProducts(productsRes.data)
      setCategories(categoriesRes.data)
    } catch (error) {
      console.error('Failed to load data:', error)
    }
  }

  function filterProducts(keyword?: string, categoryId?: number | null) {
    const kw = keyword ?? searchKeyword
    const catId = categoryId ?? filterCategoryId
    let result = products
    if (kw) {
      result = result.filter(p => p.name.toLowerCase().includes(kw.toLowerCase()))
    }
    if (catId) {
      result = result.filter(p => p.categoryId === catId)
    }
    setFilteredProducts(result)
  }

  function handleSearchChange(value: string) {
    setSearchKeyword(value)
    filterProducts(value, filterCategoryId)
  }

  function handleCategoryChange(categoryId: number | null) {
    setFilterCategoryId(categoryId)
    filterProducts(searchKeyword, categoryId)
  }

  function openModal(product?: Product) {
    if (product) {
      setEditingProduct(product)
      setForm({
        name: product.name,
        categoryId: product.categoryId?.toString() || '',
        price: product.price.toString(),
        originalPrice: product.originalPrice?.toString() || '',
        stock: product.stock.toString(),
        description: product.description || '',
        imageUrls: parseImageUrls(product.imageUrls),
        tags: product.tags || '',
        isOnline: product.isOnline
      })
    } else {
      setEditingProduct(null)
      setForm({
        name: '',
        categoryId: '',
        price: '',
        originalPrice: '',
        stock: '',
        description: '',
        imageUrls: [],
        tags: '',
        isOnline: true
      })
    }
    setShowModal(true)
  }

  function parseImageUrls(imageUrlsStr?: string): string[] {
    if (!imageUrlsStr) return []
    // Try JSON array first
    try {
      const parsed = JSON.parse(imageUrlsStr)
      if (Array.isArray(parsed)) return parsed
    } catch { }
    // Fallback to comma-separated
    return imageUrlsStr.split(',').filter(Boolean)
  }

  async function handleSubmit() {
    try {
      const data = {
        id: editingProduct?.id,
        merchantId,
        name: form.name,
        categoryId: form.categoryId ? parseInt(form.categoryId) : null,
        price: parseFloat(form.price),
        originalPrice: form.originalPrice ? parseFloat(form.originalPrice) : null,
        stock: parseInt(form.stock),
        description: form.description,
        imageUrl: form.imageUrls.join(','), // Store as comma-separated
        tags: form.tags,
        isOnline: form.isOnline
      }

      if (editingProduct) {
        await productApi.update(editingProduct.id, data)
      } else {
        await productApi.create(data)
      }

      setShowModal(false)
      loadData()
    } catch (error) {
      alert('保存失败')
    }
  }

  async function handleDelete(id: number) {
    if (confirm('确定要删除该商品吗？')) {
      await productApi.delete(id)
      loadData()
    }
  }

  async function toggleOnline(product: Product) {
    await productApi.update(product.id, { ...product, isOnline: !product.isOnline })
    loadData()
  }

  async function handleImageChange(e: React.ChangeEvent<HTMLInputElement>) {
    const files = e.target.files
    if (!files || files.length === 0) return
    setUploadingImage(true)
    try {
      for (let i = 0; i < files.length; i++) {
        const res = await uploadApi.upload(files[i])
        setForm(prev => ({
          ...prev,
          imageUrls: [...prev.imageUrls, res.data]
        }))
      }
    } catch (error) {
      alert('上传失败')
    }
    setUploadingImage(false)
  }

  function removeImage(index: number) {
    setForm(prev => ({
      ...prev,
      imageUrls: prev.imageUrls.filter((_, i) => i !== index)
    }))
  }

  return (
    <div>
      <div className="page-header">
        <h1>商品管理</h1>
        <button className="btn btn-primary" onClick={() => openModal()}>添加商品</button>
      </div>

      <div className="card">
        <div style={{ display: 'flex', gap: '12px', marginBottom: '16px' }}>
          <input
            type="text"
            placeholder="搜索商品名称..."
            value={searchKeyword}
            onChange={e => handleSearchChange(e.target.value)}
            style={{ flex: 1, padding: '8px 12px', border: '1px solid #ddd', borderRadius: '6px' }}
          />
          <select
            value={filterCategoryId || ''}
            onChange={e => handleCategoryChange(e.target.value ? parseInt(e.target.value) : null)}
            style={{ padding: '8px 12px', border: '1px solid #ddd', borderRadius: '6px', minWidth: '150px' }}
          >
            <option value="">全部分类</option>
            {categories.map(cat => (
              <option key={cat.id} value={cat.id}>{cat.name}</option>
            ))}
          </select>
        </div>
        <table className="table">
          <thead>
            <tr>
              <th style={{ width: '60px' }}>序号</th>
              <th>商品</th>
              <th>分类</th>
              <th>价格</th>
              <th>库存</th>
              <th>状态</th>
              <th>操作</th>
            </tr>
          </thead>
          <tbody>
            {filteredProducts.map((product, index) => (
              <tr key={product.id}>
                <td style={{ textAlign: 'center', color: '#888' }}>{index + 1}</td>
                <td>
                  <div style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
                    {product.imageUrl && (
                      <img src={getImageUrl(product.imageUrl)} alt="" style={{ width: 50, height: 50, objectFit: 'cover', borderRadius: '4px' }} />
                    )}
                    <div>
                      <div>{product.name}</div>
                      {product.tags && (
                        <div style={{ fontSize: '11px', color: '#888' }}>
                          {product.tags.split(',').map((tag, i) => (
                            <span key={i} className="tag">{tag}</span>
                          ))}
                        </div>
                      )}
                    </div>
                  </div>
                </td>
                <td>{categories.find(c => c.id === product.categoryId)?.name || '-'}</td>
                <td>
                  <span style={{ color: '#ff6b35' }}>¥{product.price}</span>
                  {product.originalPrice && (
                    <span style={{ textDecoration: 'line-through', color: '#999', fontSize: '12px', marginLeft: '4px' }}>
                      ¥{product.originalPrice}
                    </span>
                  )}
                </td>
                <td>
                  <span style={{ color: product.stock < 10 ? '#e74c3c' : '#333' }}>
                    {product.stock}
                  </span>
                </td>
                <td>
                  <span className={`status ${product.isOnline ? 'completed' : 'cancelled'}`}>
                    {product.isOnline ? '上架' : '下架'}
                  </span>
                </td>
                <td>
                  <button className="btn btn-secondary" style={{ marginRight: '8px', padding: '6px 12px' }} onClick={() => openModal(product)}>
                    编辑
                  </button>
                  <button className="btn btn-danger" style={{ marginRight: '8px', padding: '6px 12px' }} onClick={() => handleDelete(product.id)}>
                    删除
                  </button>
                  <button
                    className="btn btn-secondary"
                    style={{ padding: '6px 12px' }}
                    onClick={() => toggleOnline(product)}
                  >
                    {product.isOnline ? '下架' : '上架'}
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        {filteredProducts.length === 0 && (
          <div style={{ textAlign: 'center', padding: '40px', color: '#888' }}>暂无商品</div>
        )}
      </div>

      {showModal && (
        <div className="modal-overlay" onClick={() => setShowModal(false)}>
          <div className="modal" onClick={e => e.stopPropagation()}>
            <h2>{editingProduct ? '编辑商品' : '添加商品'}</h2>
            <div className="form-group">
              <label>商品名称</label>
              <input value={form.name} onChange={e => setForm({ ...form, name: e.target.value })} />
            </div>
            <div className="form-group">
              <label>分类</label>
              <select value={form.categoryId} onChange={e => setForm({ ...form, categoryId: e.target.value })}>
                <option value="">请选择</option>
                {categories.map(cat => (
                  <option key={cat.id} value={cat.id}>{cat.name}</option>
                ))}
              </select>
            </div>
            <div className="form-row">
              <div className="form-group">
                <label>价格</label>
                <input type="number" value={form.price} onChange={e => setForm({ ...form, price: e.target.value })} />
              </div>
              <div className="form-group">
                <label>原价</label>
                <input type="number" value={form.originalPrice} onChange={e => setForm({ ...form, originalPrice: e.target.value })} />
              </div>
            </div>
            <div className="form-row">
              <div className="form-group">
                <label>库存</label>
                <input type="number" value={form.stock} onChange={e => setForm({ ...form, stock: e.target.value })} />
              </div>
              <div className="form-group">
                <label>标签</label>
                <input value={form.tags} onChange={e => setForm({ ...form, tags: e.target.value })} placeholder="如: 热销,新品" />
              </div>
            </div>
            <div className="form-group">
              <label>商品图片（支持多张）</label>
              <div style={{ display: 'flex', flexWrap: 'wrap', gap: '12px' }}>
                {form.imageUrls.map((url, index) => (
                  <div key={index} style={{ position: 'relative', width: 96, height: 96 }}>
                    <img src={getImageUrl(url)} alt="" style={{ width: 96, height: 96, objectFit: 'cover', borderRadius: '8px', border: '2px solid #e8e8e8' }} />
                    <button
                      type="button"
                      onClick={() => removeImage(index)}
                      style={{ position: 'absolute', top: -8, right: -8, width: 24, height: 24, borderRadius: '50%', background: '#e74c3c', color: 'white', border: 'none', cursor: 'pointer', fontSize: 14, lineHeight: 1 }}
                    >
                      ×
                    </button>
                  </div>
                ))}
                <label style={{ cursor: 'pointer', width: 96, height: 96, borderRadius: '8px', border: '2px dashed #ccc', display: 'flex', flexDirection: 'column', alignItems: 'center', justifyContent: 'center', background: '#fafafa' }}>
                  {uploadingImage ? (
                    <span style={{ fontSize: '12px', color: '#999' }}>上传中</span>
                  ) : (
                    <>
                      <span style={{ fontSize: '24px', color: '#ccc' }}>+</span>
                      <span style={{ fontSize: '10px', color: '#999' }}>添加图片</span>
                    </>
                  )}
                  <input type="file" accept="image/*" multiple onChange={handleImageChange} style={{ display: 'none' }} disabled={uploadingImage} />
                </label>
              </div>
              <span style={{ fontSize: '12px', color: '#888', marginTop: '8px', display: 'block' }}>建议尺寸 400x400，最多9张</span>
            </div>
            <div className="form-group">
              <label>描述</label>
              <textarea value={form.description} onChange={e => setForm({ ...form, description: e.target.value })} />
            </div>
            <div className="modal-actions">
              <button className="btn btn-secondary" onClick={() => setShowModal(false)}>取消</button>
              <button className="btn btn-primary" onClick={handleSubmit}>保存</button>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}
