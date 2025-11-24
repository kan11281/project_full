<template>
  <div class="header">
    <div class="header__left">
      <h1 class="header__title">{{ title }}</h1>
    </div>
    <div class="header__info">
      <span class="header__department">{{ department }}</span>
      <div class="header__year-selector">
        <span class="header__year-label">Năm</span>
        <MSDropdown
          class="header__year-dropdown"
          :model-value="selectedYear"
          :options="yearOptions"
          option-label="label"
          option-value="value"
          @update:model-value="handleYearChange"
        />
        <i class="header__year-icon icon-arrow-down-up"></i>
      </div>
    </div>
    <div class="header__actions">
      <button class="header__action-btn" type="button">
        <i class="icon-sound"></i>
      </button>
      <button class="header__action-btn" type="button">
        <i class="icon-store"></i>
      </button>
      <button class="header__action-btn" type="button">
        <i class="icon-help"></i>
      </button>
      <div class="header__user">
        <div class="header__user-avatar">
          <i class="icon-user"></i>
        </div>
        <i class="icon-arrow-down"></i>
      </div>
    </div>
  </div>
</template>

<script setup>
defineOptions({
  name: 'MainHeader',
})
import { ref, computed } from 'vue'
import MSDropdown from '@/components/ms-dropdown/MSDropdown.vue'

//#region Props
/**
 * Mô tả các Props của component MainHeader
 * createdby: NXBac - 19.11.2025
 */
const props = defineProps({
  title: {
    type: String,
    default: 'Danh sách tài sản',
  },
  department: {
    type: String,
    default: 'Sở tài chính',
  },
  currentYear: {
    type: Number,
    default: 2021,
  },
})
//#endregion

//#region Emits
/**
 * Định nghĩa các Emits của component MainHeader
 * createdby: NXBac - 19.11.2025
 */
const emit = defineEmits(['year-change'])
//#endregion

//#region State
const selectedYear = ref(props.currentYear)
//#endregion

//#region Computed
/**
 * Computed danh sách options năm (từ currentYear - 5 đến currentYear + 5)
 * createdby: NXBac - 19.11.2025
 */
const yearOptions = computed(() => {
  const currentYear = new Date().getFullYear()
  const years = []
  // Tạo danh sách năm xung quanh năm hiện tại
  for (let i = currentYear - 5; i <= currentYear + 5; i++) {
    years.push({ label: String(i), value: i })
  }
  return years
})
//#endregion

//#region Methods
/**
 * Hàm xử lý thay đổi năm
 * @param {Number} year - Giá trị năm mới
 * createdby: NXBac - 19.11.2025
 */
const handleYearChange = (year) => {
  selectedYear.value = year
  emit('year-change', year)
}
//#endregion
</script>

<style scoped>
.header {
  background-color: #ffffff;
  border-bottom: 1px solid #e9ecef;
  display: flex;
  align-items: center;
  gap: 24px;
  padding-bottom: 10px;
  padding-top: 10px;
}

.header__left {
  flex: 1;
}

.header__info {
  display: flex;
  align-items: center;
  gap: 16px;
  margin-right: 10px;
}

.header__title {
  font-size: 20px;
  font-weight: 600;
  color: #212529;
  margin-left: 20px;
}

.header__department,
.header__year-label {
  font-size: 13px;
  color: #212529;
  margin-right: 20px;
}

.header__year-selector {
  display: flex;
  align-items: center;
  padding: 0 10px 0 10px;
  background-color: #cfe8f3;
  border-radius: 6px;
}
.header__year-dropdown {
  margin-right: 20px;
}

.header__year-dropdown :deep(.ms-dropdown) {
  width: auto;
}

.header__year-dropdown :deep(.ms-dropdown__trigger) {
  border: none;
  background: transparent;
  padding: 0;
}

.header__year-dropdown :deep(.ms-dropdown__selected) {
  font-weight: 700;
  font-size: 14px;
  color: #1b2937;
}

.header__year-dropdown :deep(.ms-dropdown__icon) {
  display: none;
}

.header__year-icon {
  width: 10px;
  height: 18px;
  background-color: #1b2937;
}

.header__actions {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-right: 35px;
}

.header__action-btn {
  background: none;
  border: none;
  cursor: pointer;
  padding: 8px;
  color: #6c757d;
  display: flex;
  align-items: center;
  justify-content: center;
  position: relative;
  transition: color 0.2s ease;
}

.header__action-btn:hover {
  color: #212529;
}

.header__user {
  display: flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
}

.header__user-avatar {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #ffffff;
  font-weight: 600;
}
</style>
