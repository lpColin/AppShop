import { useState, useEffect } from 'react'
import { merchantApi, uploadApi, IMAGE_BASE } from '../api'

// 添加删除文件的API方法（需要后端支持）

interface Merchant {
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

export default function Settings() {
  const [, setMerchant] = useState<Merchant | null>(null)
  const [form, setForm] = useState({
    name: '',
    description: '',
    avatar: '',
    backgroundImage: '',
    phone: '',
    address: '',
    businessHours: '',
    notice: '',
    isOpen: true,
    enableSelfPickup: true,
    enableDelivery: true,
    deliveryFee: 5,
    freeDeliveryThreshold: 29,
    deliveryNote: '',
    selfPickupNote: ''
  })
  const [originalAvatar, setOriginalAvatar] = useState('')
  const [originalBg, setOriginalBg] = useState('')
  const [uploadingAvatar, setUploadingAvatar] = useState(false)
  const [uploadingBg, setUploadingBg] = useState(false)
  const [originalQrCode, setOriginalQrCode] = useState('')
  const [uploadingQrCode, setUploadingQrCode] = useState(false)

  function getImageUrl(path: string) {
    if (!path) return ''
    if (path.startsWith('http')) return path
    return IMAGE_BASE + path
  }

  useEffect(() => {
    loadMerchant()
  }, [])

  async function loadMerchant() {
    try {
      const res = await merchantApi.get(1)
      setMerchant(res.data)
      const avatar = res.data.avatar || ''
      const bg = res.data.backgroundImage || ''
      setForm({
        name: res.data.name,
        description: res.data.description || '',
        avatar: avatar,
        backgroundImage: bg,
        phone: res.data.phone || '',
        address: res.data.address || '',
        businessHours: res.data.businessHours || '',
        notice: res.data.notice || '',
        isOpen: res.data.isOpen,
        enableSelfPickup: res.data.enableSelfPickup,
        enableDelivery: res.data.enableDelivery,
        deliveryFee: res.data.deliveryFee,
        freeDeliveryThreshold: res.data.freeDeliveryThreshold,
        deliveryNote: res.data.deliveryNote || '',
        selfPickupNote: res.data.selfPickupNote || '',
        paymentQrCode: res.data.paymentQrCode || ''
      })
      setOriginalAvatar(avatar)
      setOriginalBg(bg)
      setOriginalQrCode(res.data.paymentQrCode || '')
    } catch (error) {
      console.error('Failed to load merchant:', error)
    }
  }

  async function handleSubmit() {
    try {
      // Check for deleted images and clean up
      if (originalAvatar && originalAvatar.startsWith('/uploads/') && !form.avatar) {
        try { await uploadApi.delete(originalAvatar) } catch (e) { /* ignore */ }
      }
      if (originalBg && originalBg.startsWith('/uploads/') && !form.backgroundImage) {
        try { await uploadApi.delete(originalBg) } catch (e) { /* ignore */ }
      }
      if (originalQrCode && originalQrCode.startsWith('/uploads/') && !form.paymentQrCode) {
        try { await uploadApi.delete(originalQrCode) } catch (e) { /* ignore */ }
      }

      await merchantApi.update(1, { id: 1, ...form })
      alert('保存成功')
      loadMerchant()
    } catch (error) {
      alert('保存失败')
    }
  }

  async function handleAvatarChange(e: React.ChangeEvent<HTMLInputElement>) {
    const file = e.target.files?.[0]
    if (!file) return
    setUploadingAvatar(true)
    try {
      // 删除旧图片
      if (originalAvatar && originalAvatar.startsWith('/uploads/')) {
        try {
          await uploadApi.delete(originalAvatar)
        } catch (e) {
          // 忽略删除错误
        }
      }
      const res = await uploadApi.upload(file)
      setForm({ ...form, avatar: res.data })
      setOriginalAvatar(res.data)
    } catch (error) {
      alert('上传失败')
    }
    setUploadingAvatar(false)
  }

  async function handleBgChange(e: React.ChangeEvent<HTMLInputElement>) {
    const file = e.target.files?.[0]
    if (!file) return
    setUploadingBg(true)
    try {
      // 删除旧图片
      if (originalBg && originalBg.startsWith('/uploads/')) {
        try {
          await uploadApi.delete(originalBg)
        } catch (e) {
          // 忽略删除错误
        }
      }
      const res = await uploadApi.upload(file)
      setForm({ ...form, backgroundImage: res.data })
      setOriginalBg(res.data)
    } catch (error) {
      alert('上传失败')
    }
    setUploadingBg(false)
  }

  async function handleQrCodeChange(e: React.ChangeEvent<HTMLInputElement>) {
    const file = e.target.files?.[0]
    if (!file) return
    setUploadingQrCode(true)
    try {
      if (originalQrCode && originalQrCode.startsWith('/uploads/')) {
        try {
          await uploadApi.delete(originalQrCode)
        } catch (e) {
          // 忽略删除错误
        }
      }
      const res = await uploadApi.upload(file)
      setForm({ ...form, paymentQrCode: res.data })
      setOriginalQrCode(res.data)
    } catch (error) {
      alert('上传失败')
    }
    setUploadingQrCode(false)
  }

  return (
    <div>
      <div className="page-header">
        <h1>店铺设置</h1>
        <button className="btn btn-primary" onClick={handleSubmit}>保存设置</button>
      </div>

      <div className="card">
        <h2>基本信息</h2>
        <div className="form-group">
          <label>店铺名称</label>
          <input value={form.name} onChange={e => setForm({ ...form, name: e.target.value })} />
        </div>
        <div className="form-group">
          <label>店铺描述</label>
          <textarea value={form.description} onChange={e => setForm({ ...form, description: e.target.value })} />
        </div>
        <div className="form-row">
          <div className="form-group">
            <label>店铺头像</label>
            <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
              {form.avatar ? (
                <div style={{ position: 'relative' }}>
                  <img src={getImageUrl(form.avatar)} alt="" style={{ width: 72, height: 72, borderRadius: '50%', objectFit: 'cover', border: '3px solid #e8e8e8' }} />
                  <label className="upload-avatar-btn" style={{ cursor: 'pointer', position: 'absolute', bottom: 0, right: 0, width: 28, height: 28, borderRadius: '50%', background: '#ff6b35', display: 'flex', alignItems: 'center', justifyContent: 'center', border: '2px solid white' }}>
                    <span style={{ color: 'white', fontSize: '16px', lineHeight: 1 }}>+</span>
                    <input type="file" accept="image/*" onChange={handleAvatarChange} style={{ display: 'none' }} disabled={uploadingAvatar} />
                  </label>
                </div>
              ) : (
                <label className="upload-placeholder" style={{ cursor: 'pointer', width: 72, height: 72, borderRadius: '50%', border: '2px dashed #ccc', display: 'flex', flexDirection: 'column', alignItems: 'center', justifyContent: 'center', background: '#fafafa' }}>
                  {uploadingAvatar ? <span style={{ fontSize: '12px', color: '#999' }}>上传中</span> : <><span style={{ fontSize: '24px', color: '#ccc' }}>+</span><span style={{ fontSize: '10px', color: '#999' }}>头像</span></>}
                  <input type="file" accept="image/*" onChange={handleAvatarChange} style={{ display: 'none' }} disabled={uploadingAvatar} />
                </label>
              )}
              <span style={{ fontSize: '12px', color: '#888' }}>点击更换头像</span>
            </div>
          </div>
          <div className="form-group">
            <label>背景图</label>
            <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
              {form.backgroundImage ? (
                <div className="img-container" style={{ position: 'relative' }}>
                  <img src={getImageUrl(form.backgroundImage)} alt="" style={{ width: 160, height: 80, objectFit: 'cover', borderRadius: '8px', border: '2px solid #e8e8e8' }} />
                  <label className="upload-bg-btn" style={{ cursor: 'pointer', position: 'absolute', top: '50%', left: '50%', transform: 'translate(-50%, -50%)', width: 48, height: 48, borderRadius: '50%', background: 'rgba(0,0,0,0.6)', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
                    <span style={{ color: 'white', fontSize: '24px' }}>+</span>
                    <input type="file" accept="image/*" onChange={handleBgChange} style={{ display: 'none' }} disabled={uploadingBg} />
                  </label>
                </div>
              ) : (
                <label className="upload-placeholder" style={{ cursor: 'pointer', width: 160, height: 80, borderRadius: '8px', border: '2px dashed #ccc', display: 'flex', flexDirection: 'column', alignItems: 'center', justifyContent: 'center', background: '#fafafa' }}>
                  {uploadingBg ? <span style={{ fontSize: '12px', color: '#999' }}>上传中</span> : <><span style={{ fontSize: '24px', color: '#ccc' }}>+</span><span style={{ fontSize: '10px', color: '#999' }}>背景图</span></>}
                  <input type="file" accept="image/*" onChange={handleBgChange} style={{ display: 'none' }} disabled={uploadingBg} />
                </label>
              )}
              <span style={{ fontSize: '12px', color: '#888' }}>建议尺寸 800x400</span>
            </div>
          </div>
        </div>
        <div className="form-row">
          <div className="form-group">
            <label>联系电话</label>
            <input value={form.phone} onChange={e => setForm({ ...form, phone: e.target.value })} />
          </div>
          <div className="form-group">
            <label>营业时间</label>
            <input value={form.businessHours} onChange={e => setForm({ ...form, businessHours: e.target.value })} placeholder="如: 08:00 - 22:00" />
          </div>
        </div>
        <div className="form-group">
          <label>店铺地址</label>
          <input value={form.address} onChange={e => setForm({ ...form, address: e.target.value })} />
        </div>
        <div className="form-group">
          <label>公告</label>
          <textarea value={form.notice} onChange={e => setForm({ ...form, notice: e.target.value })} />
        </div>
        <div className="form-group">
          <label>
            <input
              type="checkbox"
              checked={form.isOpen}
              onChange={e => setForm({ ...form, isOpen: e.target.checked })}
            />
            营业中
          </label>
        </div>
      </div>

      <div className="card">
        <h2>配送设置</h2>
        <div className="form-group">
          <label>
            <input
              type="checkbox"
              checked={form.enableDelivery}
              onChange={e => setForm({ ...form, enableDelivery: e.target.checked })}
            />
            启用送货上门
          </label>
        </div>
        <div className="form-group">
          <label>
            <input
              type="checkbox"
              checked={form.enableSelfPickup}
              onChange={e => setForm({ ...form, enableSelfPickup: e.target.checked })}
            />
            启用到店自提
          </label>
        </div>
        <div className="form-row">
          <div className="form-group">
            <label>配送费 (元)</label>
            <input type="number" value={form.deliveryFee} onChange={e => setForm({ ...form, deliveryFee: parseFloat(e.target.value) })} />
          </div>
          <div className="form-group">
            <label>满免配送费门槛 (元)</label>
            <input type="number" value={form.freeDeliveryThreshold} onChange={e => setForm({ ...form, freeDeliveryThreshold: parseFloat(e.target.value) })} />
          </div>
        </div>
        <div className="form-group">
          <label>配送说明</label>
          <textarea value={form.deliveryNote} onChange={e => setForm({ ...form, deliveryNote: e.target.value })} />
        </div>
        <div className="form-group">
          <label>自提说明</label>
          <textarea value={form.selfPickupNote} onChange={e => setForm({ ...form, selfPickupNote: e.target.value })} />
        </div>
      </div>

      <div className="card">
        <h2>收款设置</h2>
        <div className="form-group">
          <label>收款二维码</label>
          <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
            {form.paymentQrCode ? (
              <div style={{ position: 'relative' }}>
                <img src={getImageUrl(form.paymentQrCode)} alt="" style={{ width: 160, height: 160, objectFit: 'cover', borderRadius: '8px', border: '2px solid #e8e8e8' }} />
                <label className="upload-qr-btn" style={{ cursor: 'pointer', position: 'absolute', top: '50%', left: '50%', transform: 'translate(-50%, -50%)', width: 48, height: 48, borderRadius: '50%', background: 'rgba(0,0,0,0.6)', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
                  <span style={{ color: 'white', fontSize: '24px' }}>+</span>
                  <input type="file" accept="image/*" onChange={handleQrCodeChange} style={{ display: 'none' }} disabled={uploadingQrCode} />
                </label>
              </div>
            ) : (
              <label className="upload-placeholder" style={{ cursor: 'pointer', width: 160, height: 160, borderRadius: '8px', border: '2px dashed #ccc', display: 'flex', flexDirection: 'column', alignItems: 'center', justifyContent: 'center', background: '#fafafa' }}>
                {uploadingQrCode ? <span style={{ fontSize: '12px', color: '#999' }}>上传中</span> : <><span style={{ fontSize: '24px', color: '#ccc' }}>+</span><span style={{ fontSize: '10px', color: '#999' }}>收款二维码</span></>}
                <input type="file" accept="image/*" onChange={handleQrCodeChange} style={{ display: 'none' }} disabled={uploadingQrCode} />
              </label>
            )}
            <span style={{ fontSize: '12px', color: '#888' }}>上传微信/支付宝收款码</span>
          </div>
        </div>
      </div>
    </div>
  )
}
