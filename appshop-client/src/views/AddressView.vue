<template>
  <div class="address-page">
    <div class="header">
      <button @click="$router.back()">← 返回</button>
      <span>收货地址</span>
      <button @click="showForm = true">新增</button>
    </div>

    <div class="address-list">
      <div v-if="addresses.length === 0 && !showForm" class="empty">
        <p>暂无收货地址</p>
      </div>

      <div v-for="addr in addresses" :key="addr.id" class="address-card" :class="{ default: addr.isDefault }">
        <div class="card-content" @click="selectAddress(addr)">
          <p class="contact">{{ addr.contactName }} {{ addr.contactPhone }}</p>
          <p class="address">{{ addr.addressText }} {{ addr.doorNumber }}</p>
        </div>
        <div class="card-actions">
          <button @click="editAddress(addr)">编辑</button>
          <button @click="deleteAddr(addr.id)">删除</button>
        </div>
      </div>
    </div>

    <!-- Address Form Modal -->
    <div v-if="showForm" class="modal-overlay" @click.self="closeForm">
      <div class="modal-content">
        <h3>{{ editingId ? '编辑地址' : '新增地址' }}</h3>
        <div class="form-item">
          <label>收货人</label>
          <input v-model="form.contactName" placeholder="请输入收货人姓名" />
        </div>
        <div class="form-item">
          <label>联系电话</label>
          <input v-model="form.contactPhone" placeholder="请输入联系电话" />
        </div>
        <div class="form-item">
          <label>收货地址</label>
          <input v-model="form.addressText" placeholder="请输入收货地址" />
        </div>
        <div class="form-item">
          <label>门牌号</label>
          <input v-model="form.doorNumber" placeholder="如: A座1001室" />
        </div>
        <div class="form-item checkbox">
          <label>
            <input type="checkbox" v-model="form.isDefault" />
            设为默认地址
          </label>
        </div>
        <div class="form-actions">
          <button class="btn-cancel" @click="closeForm">取消</button>
          <button class="btn-save" @click="saveAddress">保存</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAppStore } from '../stores/merchant'
import type { Address } from '../stores/types'

const router = useRouter()
const store = useAppStore()

const addresses = ref<Address[]>([])
const showForm = ref(false)
const editingId = ref<number | null>(null)

const form = ref({
  contactName: '',
  contactPhone: '',
  addressText: '',
  doorNumber: '',
  isDefault: false
})

function resetForm() {
  form.value = {
    contactName: '',
    contactPhone: '',
    addressText: '',
    doorNumber: '',
    isDefault: false
  }
  editingId.value = null
}

function closeForm() {
  showForm.value = false
  resetForm()
}

function editAddress(addr: Address) {
  editingId.value = addr.id
  form.value = {
    contactName: addr.contactName,
    contactPhone: addr.contactPhone,
    addressText: addr.addressText,
    doorNumber: addr.doorNumber || '',
    isDefault: addr.isDefault
  }
  showForm.value = true
}

function selectAddress(_addr: Address) {
  router.back()
}

async function saveAddress() {
  if (!form.value.contactName || !form.value.contactPhone || !form.value.addressText) {
    alert('请填写必填项')
    return
  }

  if (editingId.value) {
    await store.updateAddress(editingId.value, form.value as Address)
  } else {
    await store.createAddress(form.value as Address)
  }

  addresses.value = await store.fetchAddresses().then(() => store.addresses)
  closeForm()
}

async function deleteAddr(id: number) {
  if (confirm('确定要删除该地址吗？')) {
    await store.deleteAddress(id)
    addresses.value = store.addresses
  }
}

onMounted(async () => {
  await store.fetchAddresses()
  addresses.value = store.addresses
})
</script>

<style scoped>
.address-page {
  min-height: 100vh;
  background: #f5f5f5;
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
  font-size: 14px;
  color: #ff6b35;
  cursor: pointer;
}

.header span {
  font-size: 16px;
  font-weight: bold;
}

.address-list {
  padding: 12px;
}

.empty {
  text-align: center;
  padding: 60px;
  color: #888;
}

.address-card {
  background: white;
  border-radius: 12px;
  padding: 16px;
  margin-bottom: 12px;
}

.address-card.default {
  border: 2px solid #ff6b35;
}

.card-content {
  margin-bottom: 12px;
}

.contact {
  font-size: 15px;
  margin: 0 0 6px;
}

.address {
  color: #666;
  font-size: 13px;
  margin: 0;
}

.card-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  padding-top: 12px;
  border-top: 1px solid #f0f0f0;
}

.card-actions button {
  background: none;
  border: none;
  font-size: 13px;
  color: #666;
  cursor: pointer;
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
}

.modal-content h3 {
  margin: 0 0 20px;
  text-align: center;
}

.form-item {
  margin-bottom: 16px;
}

.form-item label {
  display: block;
  margin-bottom: 6px;
  color: #666;
  font-size: 13px;
}

.form-item input[type="text"] {
  width: 100%;
  padding: 12px;
  border: 1px solid #ddd;
  border-radius: 8px;
  box-sizing: border-box;
}

.form-item.checkbox label {
  display: flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
}

.form-actions {
  display: flex;
  gap: 12px;
  margin-top: 20px;
}

.form-actions button {
  flex: 1;
  padding: 14px;
  border-radius: 8px;
  font-size: 15px;
  cursor: pointer;
}

.btn-cancel {
  background: #f0f0f0;
  border: none;
  color: #666;
}

.btn-save {
  background: #ff6b35;
  border: none;
  color: white;
}
</style>
