<template>
  <div class="container">
    <Sidebar :default-collapsed="sidebarCollapsed" />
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
        @save-asset="handleSaveAsset"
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
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import Sidebar from '@/layout/sidebar/Sidebar.vue'
import Header from '@/layout/header/Header.vue'
import Content from '@/layout/content/Content.vue'
import FormAdd from '@/layout/formadd/FormAdd.vue'

import { getSidebarState } from '@/utils/sidebar'

//#region State
/**
 * @description Trạng thái thu gọn/mở rộng của thanh điều hướng (sidebar).
 * Giá trị được khởi tạo từ hàm helper `getSidebarState()` (thường lấy từ localStorage hoặc mặc định).
 * createdby: NXBac - 19.11.2025
 */
const sidebarCollapsed = ref(getSidebarState()) 
/**
 * `true`: Form đang mở, `false`: Form đang đóng.
 * createdby: NXBac - 19.11.2025
 */
const formVisible = ref(false)

/**
 *Tiêu đề hiển thị trên form chi tiết tài sản (e.g., 'Thêm tài sản', 'Sửa tài sản [Mã]').
 * createdby: NXBac - 19.11.2025
 */
const formTitle = ref('Thêm tài sản')
/**
 * Đối tượng tài sản cố định hiện đang được chọn (để sửa/xem chi tiết).
 * Nếu là null, form đang ở chế độ thêm mới (Add).
 * createdby: NXBac - 19.11.2025
 */
const selectedAsset = ref(null)
/**
 * Năm hiện tại được dùng để hiển thị hoặc lọc dữ liệu (e.g., Năm theo dõi tài sản).
 * createdby: NXBac - 19.11.2025
 */
const currentYear = ref(new Date().getFullYear())

// Mock data
/**
 *  Danh sách chính chứa dữ liệu Tài sản cố định (Assets).
 * Dữ liệu này thường được fetch từ API và hiển thị trong bảng.
 * createdby: NXBac - 19.11.2025
 */
const assets = ref([])
/**
 * Danh sách dữ liệu Loại tài sản (Asset Types).
 * Dữ liệu danh mục dùng để hiển thị trong các dropdown/combobox trên form chi tiết.
 * createdby: NXBac - 19.11.2025
 */
const assetTypes = ref([])
/**
 * Danh sách dữ liệu Phòng ban (Departments).
 * Dữ liệu danh mục dùng để hiển thị trong các dropdown/combobox trên form chi tiết.
 * createdby: NXBac - 19.11.2025
 */
const departments = ref([])

//#region Computed Properties (New)

/**
 * Hàm tính toán các trường động: HM/KH Lũy kế và Giá trị còn lại
 * Công thức:
 * 1. Giá trị hao mòn năm (AssetAnnualDepreciation) đã có từ Backend.
 * 2. HM/KH Lũy kế = (Năm hiện tại - Năm bắt đầu theo dõi) * Giá trị hao mòn năm
 * 3. Giá trị còn lại = Nguyên giá - HM/KH Lũy kế
 * @param {Object} asset - Đối tượng tài sản từ API
 * @returns {Object} AssetDto đã thêm 2 trường tính toán
 * createdby: NXBac - 19.11.2025
 */
const calculateDepreciationFields = (asset) => {
  // Giả định: Backend trả về AssetTrackingStartYear (integer) và AssetAnnualDepreciation (decimal)
  const currentTrackingYear = currentYear.value // Ví dụ: 2025
  const trackingStartYear = new Date(asset.assetPurchaseDate).getFullYear() 

  // 1. Tính số năm đã sử dụng (chỉ tính đến năm hiện tại)
  const usedYears = currentTrackingYear - trackingStartYear

  // 2. Tính HM/KH Lũy kế (accumulated depreciation)
  const annualDep = asset.assetAnnualDepreciation || 0 
  const depreciationValue = annualDep * Math.max(0, usedYears)

  // 3. Tính Giá trị còn lại (remaining value)
  const remainingValue = Math.max(0, asset.assetOriginalCost - depreciationValue)

  return {
    // Ánh xạ data từ Backend sang tên Field của MSTable
    id: asset.assetId,
    assetCode: asset.assetCode,
    assetName: asset.assetName,
    assetType: asset.assetTypeName, 
    department: asset.departmentName, 
    quantity: asset.assetQuantity,
    originalPrice: asset.assetOriginalCost,

   
    depreciation: depreciationValue, 
    remainingValue: remainingValue, 
  }
}

//#endregion

//#region Methods


/**
 * Hàm gọi API lấy dữ liệu tài sản
 * createdby: NXBac - 19.11.2025
 */
const fetchAssets = async () => {
  try {
    const response = await fetch('https://localhost:7067/api/Asset/grid') 
    if (!response.ok) {
      throw new Error('Failed to fetch assets')
    }
    const data = await response.json()

    assets.value = data.map((asset) => calculateDepreciationFields(asset))
  } catch (error) {
    console.error('Error fetching assets:', error)
  }
}
/**
 * Hàm gọi API lấy danh sách Loại tài sản
 * createdby: NXBac - 19.11.2025
 */
const fetchAssetTypes = async () => {
  try {
    const response = await fetch('https://localhost:7067/api/AssetType')
    if (!response.ok) {
      throw new Error('Failed to fetch asset types')
    }
    assetTypes.value = await response.json()
  } catch (error) {
    console.error('Error fetching asset types:', error)
  }
}

/**
 * Hàm gọi API lấy danh sách Bộ phận sử dụng
 * createdby: NXBac - 19.11.2025
 */
const fetchDepartments = async () => {
  try {
    const response = await fetch('https://localhost:7067/api/Department')
    if (!response.ok) {
      throw new Error('Failed to fetch departments')
    }
    departments.value = await response.json()
  } catch (error) {
    console.error('Error fetching departments:', error)
  }
}

/**
 * Hàm xử lý mở form Add
 * createdby: NXBac - 19.11.2025
 */
const handleAddAsset = async () => {
  selectedAsset.value = null
  formTitle.value = 'Thêm tài sản'
  formVisible.value = true
}

/**
 * Hàm xử lý lưu tài sản
 * createdby: NXBac - 19.11.2025
 */
const handleSaveAsset = async (newAsset) => {
  try {
    const url = 'https://localhost:7067/api/Asset'
    const method = 'POST' 

    const response = await fetch(url, {
      method: method,
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(newAsset),
    })

    if (!response.ok) {
      throw new Error('Failed to save asset')
    }

    formVisible.value = false
    await fetchAssets()
    console.log('Tài sản đã được lưu thành công.')
  } catch (error) {
    console.error('Lỗi khi lưu tài sản:', error)
  }
}

const handleCloseForm = () => {
  formVisible.value = false
  selectedAsset.value = null
}
//#endregion

//#region Lifecycle Hooks
/**
 * @description Hàm móc (hook) được gọi một lần duy nhất sau khi component đã được mount (gắn) vào DOM và đã sẵn sàng.
 * Mục đích chính: Tải dữ liệu ban đầu cần thiết cho toàn bộ ứng dụng/component.
 * Tải danh sách Tài sản cố định: Dữ liệu chính hiển thị trên lưới/bảng.
 * Tải danh mục Loại tài sản
 * Tải danh mục Bộ phận sử dụng
 * createdby: NXBac - 19.11.2025
 */

onMounted(() => {
  fetchAssets() 
  fetchAssetTypes() 
  fetchDepartments()
})
//#endregion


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
  min-height: 100vh;
  background-color: #f4f5f8;
}
</style>
