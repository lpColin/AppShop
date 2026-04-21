import { useState, useEffect } from 'react'
import { categoryApi } from '../api'

interface Category {
  id: number
  merchantId: number
  name: string
  sortOrder: number
  isEnabled: boolean
}

export default function Categories() {
  const [categories, setCategories] = useState<Category[]>([])
  const [showModal, setShowModal] = useState(false)
  const [editingCategory, setEditingCategory] = useState<Category | null>(null)
  const merchantId = 1

  const [form, setForm] = useState({
    name: '',
    sortOrder: 0,
    isEnabled: true
  })

  useEffect(() => {
    loadCategories()
  }, [])

  async function loadCategories() {
    try {
      const res = await categoryApi.list(merchantId, true)
      setCategories(res.data)
    } catch (error) {
      console.error('Failed to load categories:', error)
    }
  }

  function openModal(category?: Category) {
    if (category) {
      setEditingCategory(category)
      setForm({
        name: category.name,
        sortOrder: category.sortOrder,
        isEnabled: category.isEnabled
      })
    } else {
      setEditingCategory(null)
      setForm({
        name: '',
        sortOrder: categories.length,
        isEnabled: true
      })
    }
    setShowModal(true)
  }

  async function handleSubmit() {
    try {
      const data = {
        merchantId,
        name: form.name,
        sortOrder: form.sortOrder,
        isEnabled: form.isEnabled
      }

      if (editingCategory) {
        await categoryApi.update(editingCategory.id, data)
      } else {
        await categoryApi.create(data)
      }

      setShowModal(false)
      loadCategories()
    } catch (error) {
      alert('保存失败')
    }
  }

  async function handleDelete(id: number) {
    if (confirm('确定要删除该分类吗？')) {
      await categoryApi.delete(id)
      loadCategories()
    }
  }

  async function toggleEnabled(category: Category) {
    await categoryApi.update(category.id, { ...category, isEnabled: !category.isEnabled })
    loadCategories()
  }

  return (
    <div>
      <div className="page-header">
        <h1>分类管理</h1>
        <button className="btn btn-primary" onClick={() => openModal()}>添加分类</button>
      </div>

      <div className="card">
        <table className="table">
          <thead>
            <tr>
              <th>排序</th>
              <th>分类名称</th>
              <th>状态</th>
              <th>操作</th>
            </tr>
          </thead>
          <tbody>
            {categories.map(category => (
              <tr key={category.id}>
                <td>{category.sortOrder}</td>
                <td>{category.name}</td>
                <td>
                  <span className={`status ${category.isEnabled ? 'completed' : 'cancelled'}`}>
                    {category.isEnabled ? '启用' : '禁用'}
                  </span>
                </td>
                <td>
                  <button className="btn btn-secondary" style={{ marginRight: '8px', padding: '6px 12px' }} onClick={() => openModal(category)}>
                    编辑
                  </button>
                  <button className="btn btn-danger" style={{ marginRight: '8px', padding: '6px 12px' }} onClick={() => handleDelete(category.id)}>
                    删除
                  </button>
                  <button
                    className="btn btn-secondary"
                    style={{ padding: '6px 12px' }}
                    onClick={() => toggleEnabled(category)}
                  >
                    {category.isEnabled ? '禁用' : '启用'}
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {showModal && (
        <div className="modal-overlay" onClick={() => setShowModal(false)}>
          <div className="modal" onClick={e => e.stopPropagation()}>
            <h2>{editingCategory ? '编辑分类' : '添加分类'}</h2>
            <div className="form-group">
              <label>分类名称</label>
              <input value={form.name} onChange={e => setForm({ ...form, name: e.target.value })} />
            </div>
            <div className="form-group">
              <label>排序</label>
              <input type="number" value={form.sortOrder} onChange={e => setForm({ ...form, sortOrder: parseInt(e.target.value) })} />
            </div>
            <div className="form-group">
              <label>
                <input
                  type="checkbox"
                  checked={form.isEnabled}
                  onChange={e => setForm({ ...form, isEnabled: e.target.checked })}
                />
                启用该分类
              </label>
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
