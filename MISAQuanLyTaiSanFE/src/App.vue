<template>
  <div class="container">
    <Sidebar :default-collapsed="sidebarCollapsed" @toggle="handleSidebarToggle" />
    <div :class="['content', { 'content--collapsed': sidebarCollapsed }]">
      <Header
        :title="'Danh sách tài sản'"
        :department="'Sở tài chính'"
        :current-year="2021"
        @add="handleAddAsset"
        @year-change="handleYearChange"
      />
      <Content
        :assets="assets"
        :asset-types="assetTypes"
        :departments="departments"
        @edit="handleEditAsset"
        @delete="handleDeleteAsset"
        @search="handleSearch"
        @filter="handleFilter"
      />
    </div>
    <FormAdd
      :visible="formVisible"
      :title="formTitle"
      :asset="selectedAsset"
      :departments="departments"
      :asset-types="assetTypes"
      :tracking-year="currentYear"
      @update:visible="formVisible = $event"
      @save="handleSaveAsset"
      @close="handleCloseForm"
    />
    <NotificationBox />
  </div>
</template>

<script setup>
import { ref } from 'vue'
import Sidebar from '@/layout/sidebar/Sidebar.vue'
import Header from '@/layout/header/Header.vue'
import Content from '@/layout/content/Content.vue'
import FormAdd from '@/layout/formadd/FormAdd.vue'

import { getSidebarState } from '@/utils/sidebar'

//#region State
const sidebarCollapsed = ref(getSidebarState())
const formVisible = ref(false)
const formTitle = ref('Thêm tài sản')
const selectedAsset = ref(null)
const currentYear = ref(2021)

// Mock data
const assets = ref([
  {
    stt: 1,
    assetCode: '55H7WN72/2022',
    assetName: 'Dell Inspiron 3467',
    assetType: 'Máy vi tính xách tay',
    department: 'Phòng Hành chính Kế toán',
    quantity: 1,
    originalPrice: 20000000,
    depreciation: 894000,
    remainingValue: 19106000,
  },
  // Add more mock data as needed
])

const assetTypes = ref([
  { code: 'MTXT', name: 'Máy tính xách tay', yearsOfUse: 10, depreciationRate: 10 },
  // Add more asset types as needed
])

const departments = ref([
  { code: 'HCTH', name: 'Phòng Hành chính Tổng hợp' },
  { code: 'KT', name: 'Phòng Kế toán' },
  // Add more departments as needed
])
//#endregion

//#region Methods

//#endregion
</script>

<style>
@import '@/assets/css/common.css';
@import '@/assets/css/style.css';
@import '@/assets/css/icons.css';
</style>

<style scoped>
.content {
  display: flex;
  flex-direction: column;
  flex: 1;
  margin-left: 220px;
  transition: margin-left 0.3s ease;
  min-height: 100vh;
  background-color: #f4f5f8;
}

.content--collapsed {
  margin-left: 64px;
}
</style>
