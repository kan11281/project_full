<template>
  <MSPopup
    v-model:visible="isVisible"
    :title="title"
    size="large"
    @close="handleClose"
    @save="handleSave"
  >
    <div class="form-add">
      <div class="form-add__row form-add__row--2-cols">
        <div class="form-add__col form-add__col--code">
          <!-- Mã tài sản: Tự động và chỉ đọc -->
          <MSInput v-model="formData.assetCode" label="Mã tài sản" required />
        </div>
        <div class="form-add__col form-add__col--name">
          <MSInput
            v-model="formData.assetName"
            label="Tên tài sản"
            placeholder="Nhập tên tài sản"
            required
          />
        </div>
      </div>

      <div class="form-add__row form-add__row--2-cols">
        <div class="form-add__col form-add__col--code">
          <!-- Dropdown Mã bộ phận sử dụng -->
          <MSDropdown
            v-model="formData.departmentId"
            :options="departmentOptions"
            option-label="departmentCode"
            option-value="departmentId"
            label="Mã bộ phận sử dụng "
            placeholder="Chọn mã bộ phận sử dụng"
            :required="true"
            @update:model-value="handleDepartmentChange"
          />
        </div>
        <div class="form-add__col form-add__col--name">
          <!-- Tên bộ phận sử dụng: Tự động điền theo mã -->
          <MSInput v-model="formData.departmentName" label="Tên bộ phận sử dụng" readonly />
        </div>
      </div>

      <div class="form-add__row form-add__row--2-cols">
        <div class="form-add__col form-add__col--code">
          <!-- Dropdown Mã loại tài sản -->
          <MSDropdown
            v-model="formData.assetTypeId"
            :options="assetTypeOptions"
            option-label="assetTypeCode"
            option-value="assetTypeId"
            placeholder="Chọn mã loại tài sản"
            label="Mã loại tài sản "
            :required="true"
            @update:model-value="handleAssetTypeChange"
          />
        </div>
        <div class="form-add__col form-add__col--name">
          <!-- Tên loại tài sản: Tự động điền theo mã -->
          <MSInput v-model="formData.assetTypeName" label="Tên loại tài sản" readonly />
        </div>
      </div>

      <div class="form-add__row form-add__row--3-cols">
        <div class="form-add__col">
          <MSInput v-model="formData.quantity" label="Số lượng" type="number" required />
        </div>
        <div class="form-add__col">
          <MSInput
            v-model="formData.originalPrice"
            label="Nguyên giá"
            type="number"
            required
            @update:model-value="calculateAnnualDepreciation"
          />
        </div>
        <div class="form-add__col">
          <!-- Tỷ lệ hao mòn: Tự động điền từ Loại tài sản -->
          <MSInput
            v-model="formData.depreciationRate"
            label="Tỷ lệ hao mòn (%)"
            type="number"
            required
            readonly
          />
        </div>
      </div>

      <div class="form-add__row form-add__row--3-cols">
        <div class="form-add__col">
          <MSInput
            v-model="formData.purchaseDate"
            label="Ngày mua"
            type="date"
            required
            icon="calandar"
            iconPosition="right"
          />
        </div>
        <div class="form-add__col">
          <MSInput
            v-model="formData.startDate"
            label="Ngày bắt đầu sử dụng"
            type="date"
            required
            icon="calandar"
            iconPosition="right"
          />
        </div>
        <div class="form-add__col">
          <MSInput v-model="formData.trackingYear" label="Năm theo dõi" readonly />
        </div>
      </div>

      <div class="form-add__row form-add__row--3-cols">
        <div class="form-add__col">
          <!-- Số năm sử dụng: Tự động điền từ Loại tài sản -->
          <MSInput
            v-model="formData.yearsOfUse"
            label="Số năm sử dụng"
            type="number"
            required
            readonly
          />
        </div>
        <div class="form-add__col">
          <!-- Giá trị hao mòn năm: Tự động tính toán -->
          <MSInput v-model="formData.annualDepreciation" label="Giá trị hao mòn năm" readonly />
        </div>
        <div class="form-add__col form-add__col--empty"></div>
      </div>
    </div>
    <template #footer>
      <MSButton type="sub" @click="handleClose">Hủy</MSButton>
      <MSButton type="primary" @click="handleSave">Lưu</MSButton>
    </template>
  </MSPopup>
</template>

<script setup>
import { ref, computed, watch, nextTick } from 'vue'
import MSPopup from '@/components/ms-popup/MSPopup.vue'
import MSInput from '@/components/ms-input/MSInput.vue'
import MSDropdown from '@/components/ms-dropdown/MSDropdown.vue'
import MSButton from '@/components/ms-button/MSButton.vue'

//#region Constants
const DEFAULT_ASSET_CODE = 'TS0001'
//#endregion

//#region Props
/**
 * Mô tả các Props của component 
 * createdby: NXBac - 19.11.2025
 */
const props = defineProps({
  visible: {
    type: Boolean,
    default: false,
  },
  title: {
    type: String,
    default: 'Thêm tài sản',
  },
  asset: {
    type: Object,
    default: null,
  },
  departments: {
    type: Array,
    default: () => [],
  },
  assetTypes: {
    type: Array,
    default: () => [],
  },
  trackingYear: {
    type: Number,
    default: new Date().getFullYear(),
  },
})
//#endregion

//#region Emits
/**
 * Định nghĩa các Emits của component MAssetDetail
 * createdby: NXBac - 19.11.2025
 */
const emit = defineEmits(['update:visible', 'save', 'close'])
//#endregion

//#region State
/**
 * Đối tượng chứa các giá trị mặc định cho form Tài sản cố định.
 * createdby: NXBac - 19.11.2025
 */
const initialFormData = {
  assetCode: DEFAULT_ASSET_CODE,
  assetName: '',
  departmentId: null,
  assetTypeId: null,

  departmentCode: '',
  departmentName: '',
  assetTypeCode: '',
  assetTypeName: '',

  quantity: 1,
  originalPrice: 0,
  depreciationRate: 0,
  purchaseDate: new Date().toISOString().substring(0, 10),
  startDate: new Date().toISOString().substring(0, 10),
  yearsOfUse: 0,
  trackingYear: props.trackingYear,
  annualDepreciation: 0,
  accumulatedDepreciation: 0,
  remainingValue: 0,
}
/**
 *  Chứa toàn bộ dữ liệu form hiện tại.
 *  createdby: NXBac - 19.11.2025
 */
const formData = ref({ ...initialFormData })
/**
 *  Theo dõi trạng thái thay đổi của form để cảnh báo khi đóng.
 *  createdby: NXBac - 19.11.2025
 */
const hasUnsavedChanges = ref(false)
//#endregion

//#region Computed
/**
 * Kiểm tra xem người dùng đã thực hiện thay đổi nào trên form
 * createdby: NXBac - 19.11.2025
 */
const isVisible = computed({
  get: () => props.visible,
  set: (value) => emit('update:visible', value),
})

/**
 * Computed danh sách options Bộ phận (Bao gồm ID)
 * createdby: NXBac - 19.11.2025
 */
const departmentOptions = computed(() =>
  props.departments.map((dept) => ({
    departmentId: dept.departmentId, // <<< QUAN TRỌNG: ID để gửi lên BE
    departmentCode: dept.departmentCode,
    departmentName: dept.departmentName,
    name: `${dept.departmentCode} - ${dept.departmentName}`,
  })),
)

/**
 * Computed danh sách options Loại tài sản (Bao gồm ID)
 * createdby: NXBac - 19.11.2025
 */
const assetTypeOptions = computed(() =>
  props.assetTypes.map((type) => ({
    assetTypeId: type.assetTypeId, // <<< QUAN TRỌNG: ID để gửi lên BE
    assetTypeCode: type.assetTypeCode,
    assetTypeName: type.assetTypeName,
    depreciationRate: type.depreciationRate,
    depreciationYears: type.depreciationYears,
    name: `${type.assetTypeCode} - ${type.assetTypeName}`,
  })),
)
//#endregion

//#region Methods

/**
 * Tính Giá trị hao mòn năm
 * createdby: NXBac - 19.11.2025
 */
const calculateAnnualDepreciation = () => {
  const price = Number(formData.value.originalPrice) || 0
  const rate = Number(formData.value.depreciationRate) || 0

  const annualDep = (price * rate) / 100

  formData.value.annualDepreciation = Math.round(annualDep * 100) / 100
}

/**
 * Xử lý khi chọn Mã bộ phận sử dụng
 * @param {string} newDepartmentId - GUID của bộ phận được chọn
 * createdby: NXBac - 19.11.2025
 */
const handleDepartmentChange = (newDepartmentId) => {

  const selectedDept = props.departments.find((d) => d.departmentId === newDepartmentId)
  if (selectedDept) {
    formData.value.departmentName = selectedDept.departmentName
    formData.value.departmentCode = selectedDept.departmentCode
  } else {
    formData.value.departmentName = ''
    formData.value.departmentCode = ''
  }
}

/**
 * Xử lý khi chọn Mã loại tài sản
 * @param {string} newAssetTypeId - GUID của loại tài sản được chọn
 * createdby: NXBac - 19.11.2025
 */
const handleAssetTypeChange = (newAssetTypeId) => {
  // SỬA LOGIC: Tìm kiếm bằng ID (newAssetTypeId)
  const selectedType = props.assetTypes.find((t) => t.assetTypeId === newAssetTypeId)
  if (selectedType) {
    // Gán các giá trị phụ (Name, Rate, Years) để duy trì tính năng tự động điền
    formData.value.assetTypeName = selectedType.assetTypeName
    formData.value.depreciationRate = selectedType.depreciationRate || 0
    formData.value.yearsOfUse = selectedType.depreciationYears || 0
    formData.value.assetTypeCode = selectedType.assetTypeCode
  } else {
    formData.value.assetTypeName = ''
    formData.value.depreciationRate = 0
    formData.value.yearsOfUse = 0
    formData.value.assetTypeCode = ''
  }
  // Sau khi thay đổi Tỷ lệ hao mòn, tính toán lại Giá trị hao mòn năm
  nextTick(() => {
    calculateAnnualDepreciation()
  })
}

/**
 * Hàm xử lý đóng popup
 */
const handleClose = () => {
  emit('update:visible', false)
  emit('close')
}

/**
 * Hàm xử lý lưu form 
 * createdby: NXBac - 19.11.2025
 */
const handleSave = () => {
  emit('save', formData.value)
  emit('update:visible', false)
  resetForm()
}

/**
 * Hàm reset form về trạng thái ban đầu (cho chức năng thêm mới)
 * createdby: NXBac - 19.11.2025
 */
const resetForm = () => {
  formData.value = {
    ...initialFormData,
    trackingYear: props.trackingYear,
    purchaseDate: new Date().toISOString().substring(0, 10),
    startDate: new Date().toISOString().substring(0, 10),
  }
}
//#endregion

//#region Watchers
/**
 * Watcher theo dõi prop 'asset' để tải dữ liệu (Chỉnh sửa) hoặc reset form (Thêm mới)
 * createdby: NXBac - 19.11.2025
 */
watch(
  () => props.asset,
  (newAsset) => {
    if (newAsset) {
      // Logic chỉnh sửa
      formData.value = {
        ...newAsset,
        // Đảm bảo các trường ID được gán đúng từ newAsset
        departmentId: newAsset.departmentId,
        assetTypeId: newAsset.assetTypeId,

        purchaseDate: newAsset.purchaseDate
          ? new Date(newAsset.purchaseDate).toISOString().substring(0, 10)
          : '',
        startDate: newAsset.startDate
          ? new Date(newAsset.startDate).toISOString().substring(0, 10)
          : '',
      }
    } else {
      // Logic thêm mới
      resetForm()
    }
    hasUnsavedChanges.value = false
  },
  { immediate: true },
)

/**
 * Watcher theo dõi Nguyên giá và Tỷ lệ hao mòn để tính toán Giá trị hao mòn năm
 */
watch(
  [() => formData.value.originalPrice, () => formData.value.depreciationRate],
  calculateAnnualDepreciation,
)
//#endregion
</script>

<style scoped>
.form-add {
  --row-gap: 5px;
  --col-gap: 20px;

  background-color: #ffffff;
  border-radius: 4px;

  display: flex;
  flex-direction: column;
}

.form-add__row {
  display: flex;
  gap: var(--col-gap);
  width: 100%;
}

.form-add__col {
  min-width: 0;
}

.form-add__row--2-cols .form-add__col--code {
  flex: 0 0 calc(33.333% - (var(--col-gap) * 2 / 3));
}
.form-add__row--2-cols .form-add__col--name {
  flex: 1 1 auto;
}

.form-add__row--3-cols .form-add__col {
  flex: 1 1 calc(33.333% - (var(--col-gap) * 2 / 3));
}

.form-add__col--empty {
  visibility: hidden;
  flex: 1 1 calc(33.333% - (var(--col-gap) * 2 / 3));
}

.form-add__col--code :deep(.ms-dropdown) {
  width: 100%;
}

.form-add__col :deep(.ms-input),
.form-add__col :deep(.ms-dropdown) {
  width: 100%;
}

.form-add__row--3-cols:nth-child(5) .form-add__col:nth-child(3) :deep(.ms-input__field),
.form-add__row--3-cols:nth-child(6) .form-add__col:nth-child(2) :deep(.ms-input__field) {
  text-align: right !important;
}
</style>
