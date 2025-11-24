<template>
  <div class="content-page">
    <div class="content-page__toolbar">
      <div class="content-page__left">
        <div class="content-page__search">
          <MSInput
            v-model="searchText"
            type="search"
            placeholder="Tìm kiếm tài sản"
            icon="look"
            icon-position="left"
            @update:model-value="handleSearch"
          />
        </div>
        <div class="content-page__filter">
          <MSDropdown
            v-model="selectedAssetType"
            :options="assetTypeOptions"
            option-label="label"
            option-value="value"
            placeholder="Loại tài sản"
            prefix-icon="fillter"
            suffix-icon="arrow-down"
            @update:model-value="handleAssetTypeChange"
          />
        </div>
        <div class="content-page__filter">
          <MSDropdown
            v-model="selectedDepartment"
            :options="departmentOptions"
            option-label="label"
            option-value="value"
            placeholder="Bộ phận sử dụng"
            prefix-icon="fillter"
            suffix-icon="arrow-down"
            @update:model-value="handleDepartmentChange"
          />
        </div>
      </div>
      <div class="content-page__right">
        <button class="btn btn--primary" @click="handleAdd">
          <span>+ Thêm tài sản</span>
        </button>
        <button class="content-page__icon-btn" @click="handleExport">
          <i class="icon-export-excel"></i>
        </button>
        <button class="content-page__icon-btn" @click="handleBulkDelete">
          <i class="icon-delete"></i>
        </button>
      </div>
    </div>
    <div class="content-page__table-wrapper">
      <MSTable
        :fields="tableFields"
        :rows="tableRows"
        :selected-rows="selectedRows"
        :show-checkbox="true"
        :show-actions="true"
        :show-pagination="true"
        :current-page="currentPage"
        :page-size="pageSize"
        :total-records="totalRecords"
        :show-summary="true"
        :summary="summary"
        @edit="handleEdit"
        @delete="handleDelete"
        @row-click="handleRowClick"
        @select-row="handleSelectRow"
        @select-all="handleSelectAll"
        @page-change="handlePageChange"
        @page-size-change="handlePageSizeChange"
      />
    </div>

    <!-- Form Add Asset -->
    <FormAdd
      v-model:visible="isFormAddVisible"
      title="Thêm tài sản"
      :departments="props.departments"
      :assetTypes="props.assetTypes"
      :trackingYear="new Date().getFullYear()"
      @save="handleSaveFromContent"
    />
  </div>
</template>

<script setup>
defineOptions({
  name: 'ContentPage',
})
import { ref, computed } from 'vue'
import MSInput from '@/components/ms-input/MSInput.vue'
import MSDropdown from '@/components/ms-dropdown/MSDropdown.vue'
import MSTable from '@/components/ms-table/MSTable.vue'
import FormAdd from '@/layout/formadd/FormAdd.vue'

//#region Props
/**
 * Mô tả các Props của component ContentPage
 * createdby: NXBac - 19.11.2025
 */
const props = defineProps({
  assets: {
    type: Array,
    default: () => [],
  },
  assetTypes: {
    type: Array,
    default: () => [],
  },
  departments: {
    type: Array,
    default: () => [],
  },
})
//#endregion

//#region Emits
/**
 * Định nghĩa các Emits của component ContentPage
 * createdby: NXBac - 19.11.2025
 */
const emit = defineEmits(['edit', 'delete', 'search', 'filter', 'add', 'export', 'bulk-delete'])
//#endregion

//#region State
const searchText = ref('')
const selectedAssetType = ref(null)
const selectedDepartment = ref(null)
const selectedRows = ref([])
const currentPage = ref(1)
const pageSize = ref(20)
const totalRecords = computed(() => props.assets.length)
// Hiển thị Form Add
const isFormAddVisible = ref(false)
//#endregion

//#region Computed
/**
 * Computed định nghĩa các trường của bảng (fields)
 * createdby: NXBac - 19.11.2025
 */
const tableFields = computed(() => [
  { key: 'stt', label: 'STT', type: 'text', align: 'center' },
  { key: 'assetCode', label: 'Mã tài sản', type: 'text' },
  { key: 'assetName', label: 'Tên tài sản', type: 'text' },
  { key: 'assetType', label: 'Loại tài sản', type: 'text' },
  { key: 'department', label: 'Bộ phận sử dụng', type: 'text' },
  { key: 'quantity', label: 'Số lượng', type: 'number', align: 'center' },
  { key: 'originalPrice', label: 'Nguyên giá', type: 'number', align: 'left' },
  { key: 'depreciation', label: 'HM/KH lũy kế', type: 'number', align: 'center' },
  { key: 'remainingValue', label: 'Giá trị còn lại', type: 'number', align: 'center' },
])

/**
 * Computed dữ liệu hàng của bảng (bao gồm cả STT được tính toán)
 * createdby: NXBac - 19.11.2025
 */
const tableRows = computed(() => {
  const startIndex = (currentPage.value - 1) * pageSize.value
  const endIndex = startIndex + pageSize.value
  const paginatedAssets = props.assets.slice(startIndex, endIndex)
  return paginatedAssets.map((asset, index) => ({
    ...asset,
    stt: startIndex + index + 1, 
  }))
})

/**
 * Computed danh sách options cho loại tài sản (format cho MSDropdown)
 * createdby: NXBac - 19.11.2025
 */
const assetTypeOptions = computed(() => {
  return props.assetTypes.map((type) => ({
    label: type.name,
    value: type.code,
  }))
})

/**
 * Computed danh sách options cho bộ phận (format cho MSDropdown)
 * createdby: NXBac - 19.11.2025
 */
const departmentOptions = computed(() => {
  return props.departments.map((dept) => ({
    label: dept.name,
    value: dept.code,
  }))
})

/**
 * Computed tính tổng giá trị các cột (summary row)
 * createdby: NXBac - 19.11.2025
 */
const summary = computed(() => {
  const rows = props.assets 
  return {
    quantity: rows.reduce((sum, row) => sum + (Number(row.quantity) || 0), 0),
    originalPrice: rows.reduce((sum, row) => sum + (Number(row.originalPrice) || 0), 0),
    depreciation: rows.reduce((sum, row) => sum + (Number(row.depreciation) || 0), 0),
    remainingValue: rows.reduce((sum, row) => sum + (Number(row.remainingValue) || 0), 0),
  }
})
//#endregion

//#region Methods
/**
 * Hàm xử lý thêm tài sản (mở form thêm)
 * createdby: NXBac - 19.11.2025
 */
const handleAdd = () => {
  isFormAddVisible.value = true
  emit('add')
}
/**
 * Hàm xử lý lưu form từ FormAdd 
 * createdby: NXBac - 19.11.2025
 */
const handleSaveFromContent = (assetData) => {
  emit('save-asset', assetData)
}
//#endregion
</script>

<style scoped>
.content {
  display: flex;
  flex-direction: column;
  flex: 1;
  margin-left: 200px;
  transition: margin-left 0.3s ease;
  min-height: 100vh;
  background-color: #f4f5f8;
}

.content--collapsed {
  margin-left: 66px;
}
.content-page {
  padding: 20px;
  flex: 1;
  overflow-y: auto;
  overflow-x: hidden;
  box-sizing: border-box;
}

.content-page__toolbar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 10px;
  gap: 12px;
}

.content-page__left {
  display: flex;
  gap: 12px;
  align-items: center;
  flex: 1;
}

.content-page__search {
  width: 179px;
  height: 35px;
}

.content-page__search :deep(.ms-input__wrapper) {
  height: 35px;
}

.content-page__search :deep(.ms-input__field) {
  height: 35px;
  width: 179px;
}

.content-page__filter {
  width: 219px;
}

.content-page__filter :deep(.ms-dropdown__trigger) {
  height: 35px;
  width: 219px;
}

.content-page__right {
  display: flex;
  gap: 8px;
  align-items: center;
}

.content-page__icon-btn {
  width: 36px;
  height: 36px;
  border: 1px solid var(--ms-border);
  border-radius: 6px;
  background-color: #ffffff;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  transition: all 0.2s ease;
}

.content-page__icon-btn:hover {
  border-color: var(--ms-primary);
  background-color: #f5f6fb;
}

.content-page__icon-btn i {
  width: 18px;
  height: 18px;
  background-color: #5e6278;
}

.content-page__table-wrapper {
  background-color: #ffffff;
  border: 1px solid var(--ms-border);
  border-radius: 4px;
  overflow: hidden;
  display: flex;
  flex-direction: column;
  width: 100%;
  max-width: 100%;
  box-sizing: border-box;
}
</style>
