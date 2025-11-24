<template>
  <div class="ms-dropdown" ref="dropdownRef">
    <label v-if="label" class="ms-input__label">
      {{ label }}
      <span v-if="required" class="ms-input__required">*</span>
    </label>
    <div
      :class="[
        'ms-dropdown__trigger',
        {
          'ms-dropdown__trigger--open': isOpen,
          'ms-dropdown__trigger--disabled': disabled,
          'ms-dropdown__trigger--with-prefix': prefixIcon,
        },
      ]"
      @click="toggleDropdown"
    >
      <i v-if="prefixIcon" :class="['ms-dropdown__icon-left', `icon-${prefixIcon}`]"></i>
      <span class="ms-dropdown__selected">
        {{ selectedText || placeholder }}
      </span>
      <i
        v-if="suffixIcon"
        :class="['ms-dropdown__icon', 'ms-dropdown__icon--custom', `icon-${suffixIcon}`]"
      ></i>
      <i v-else class="ms-dropdown__icon icon-arrow-down"></i>
    </div>
    <Transition name="dropdown">
      <div v-if="isOpen" class="ms-dropdown__menu">
        <div
          v-for="(option, index) in options"
          :key="index"
          :class="[
            'ms-dropdown__option',
            {
              'ms-dropdown__option--selected': isSelected(option),
              'ms-dropdown__option--multiple': multiple,
            },
          ]"
          @click="handleSelect(option)"
        >
          <input
            v-if="multiple"
            type="checkbox"
            :checked="isSelected(option)"
            class="ms-dropdown__checkbox"
            @click.stop
          />
          <!-- <i v-if="!multiple && isSelected(option)" class="ms-dropdown__check icon-check"></i> -->
          <span class="ms-dropdown__option-text">{{ getOptionText(option) }}</span>
        </div>
        <div v-if="options.length === 0" class="ms-dropdown__empty">Không có dữ liệu</div>
      </div>
    </Transition>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue'

//#region Props
/**
 * Mô tả các Props của component MSDropdown
 * createdby: NXBac - 19.11.2025
 */
const props = defineProps({
  modelValue: {
    type: [String, Number, Array, Object],
    default: null,
  },
  options: {
    type: Array,
    default: () => [],
  },
  placeholder: {
    type: String,
    default: 'Chọn...',
  },
  label: {
    type: String,
    default: '',
  },
  required: {
    type: Boolean,
    default: false,
  },
  disabled: {
    type: Boolean,
    default: false,
  },
  multiple: {
    type: Boolean,
    default: false,
  },
  optionLabel: {
    type: String,
    default: 'label',
  },
  optionValue: {
    type: String,
    default: 'value',
  },
  prefixIcon: {
    type: String,
    default: '',
  },
  suffixIcon: {
    type: String,
    default: '',
  },
})
//#endregion

//#region Emits
/**
 * Định nghĩa các Emits của component MSDropdown
 * createdby: NXBac - 19.11.2025
 */
const emit = defineEmits(['update:modelValue', 'change'])
//#endregion

//#region State
const isOpen = ref(false)
const dropdownRef = ref(null)
//#endregion

//#region Computed
/**
 * Computed text hiển thị trên dropdown
 * createdby: NXBac - 19.11.2025
 */
const selectedText = computed(() => {
  if (!props.modelValue) return ''
  if (props.multiple) {
    if (Array.isArray(props.modelValue) && props.modelValue.length > 0) {
      return `${props.modelValue.length} mục đã chọn`
    }
    return ''
  }
  const selected = props.options.find((opt) => {
    const value = typeof opt === 'object' ? opt[props.optionValue] : opt
    return value === props.modelValue
  })
  return selected ? (typeof selected === 'object' ? selected[props.optionLabel] : selected) : ''
})
//#endregion

//#region Methods
/**
 * Hàm mở/đóng dropdown
 * createdby: NXBac - 19.11.2025
 */
const toggleDropdown = () => {
  if (props.disabled) return
  isOpen.value = !isOpen.value
}

/**
 * Hàm kiểm tra option có được chọn không
 * @param {Object|String|Number} option - Option cần kiểm tra
 * @returns {Boolean} - Trạng thái đã chọn (true/false)
 * createdby: NXBac - 19.11.2025
 */
const isSelected = (option) => {
  const optionValue = typeof option === 'object' ? option[props.optionValue] : option
  if (props.multiple) {
    if (!Array.isArray(props.modelValue)) return false
    return props.modelValue.includes(optionValue)
  }
  return props.modelValue === optionValue
}

/**
 * Hàm lấy text của option
 * @param {Object|String|Number} option - Option
 * @returns {String} - Text hiển thị
 * createdby: NXBac - 19.11.2025
 */
const getOptionText = (option) => {
  return typeof option === 'object' ? option[props.optionLabel] : option
}

/**
 * Hàm xử lý chọn option
 * @param {Object|String|Number} option - Option được chọn
 * createdby: NXBac - 19.11.2025
 */
const handleSelect = (option) => {
  if (props.disabled) return
  const optionValue = typeof option === 'object' ? option[props.optionValue] : option
  if (props.multiple) {
    const currentValue = Array.isArray(props.modelValue) ? [...props.modelValue] : []
    const index = currentValue.indexOf(optionValue)
    if (index > -1) {
      currentValue.splice(index, 1)
    } else {
      currentValue.push(optionValue)
    }
    emit('update:modelValue', currentValue)
    emit('change', currentValue)
  } else {
    emit('update:modelValue', optionValue)
    emit('change', optionValue)
    isOpen.value = false
  }
}

/**
 * Hàm xử lý click bên ngoài component (để đóng dropdown)
 * @param {Event} event - Đối tượng sự kiện click
 * createdby: NXBac - 19.11.2025
 */
const handleClickOutside = (event) => {
  if (dropdownRef.value && !dropdownRef.value.contains(event.target)) {
    isOpen.value = false
  }
}
//#endregion

//#region Lifecycle
/**
 * Hook onMounted: Thêm sự kiện click outside
 * createdby: NXBac - 19.11.2025
 */
onMounted(() => {
  document.addEventListener('click', handleClickOutside)
})

/**
 * Hook onUnmounted: Gỡ bỏ sự kiện click outside
 * createdby: NXBac - 19.11.2025
 */
onUnmounted(() => {
  document.removeEventListener('click', handleClickOutside)
})
//#endregion
</script>

<style scoped>
.ms-dropdown {
  position: relative;
  display: inline-block;
}

.ms-input__label {
  display: block;
  margin-bottom: 8px;
  font-weight: 500;
  color: #212529;
}

.ms-input__required {
  color: #ff4747;
  margin-left: 4px;
}

.ms-dropdown__trigger {
  width: 100%;
  padding: 0 12px;
  border: 1px solid #ced4da;
  border-radius: 4px;
  background-color: #ffffff;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: space-between;
  transition:
    border-color 0.3s ease,
    box-shadow 0.2s ease;
  height: 35px;
  font-size: 13px;
  color: var(--ms-text);
}

.ms-dropdown__trigger:hover:not(.ms-dropdown__trigger--disabled) {
  border-color: var(--ms-primary);
  box-shadow: 0 0 0 2px rgba(1, 145, 96, 0.15);
}

.ms-dropdown__trigger--open {
  border-color: var(--ms-primary);
  box-shadow: 0 0 0 2px rgba(1, 145, 96, 0.15);
}

.ms-dropdown__trigger--disabled {
  background-color: #e9ecef;
  cursor: not-allowed;
  color: #6c757d;
}

.ms-dropdown__trigger--with-prefix {
  padding-left: 36px;
}

.ms-dropdown__selected {
  flex: 1;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.ms-dropdown__icon {
  margin-left: 8px;
  flex-shrink: 0;
  color: #6c757d;
  background-color: currentColor;
}

.ms-dropdown__icon--custom {
  background-color: currentColor;
}

.ms-dropdown__icon-left {
  position: absolute;
  left: 12px;
  width: 16px;
  height: 16px;
  color: #6c757d;
  background-color: currentColor;
}

.ms-dropdown__menu {
  position: absolute;
  top: 100%;
  left: 0;
  right: 0;
  margin-top: 4px;
  background-color: #ffffff;
  border: 1px solid #ced4da;
  border-radius: 4px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  z-index: 1000;
  max-height: 200px;
  overflow-y: auto;
}

.ms-dropdown__option {
  padding: 8px 12px;
  cursor: pointer;
  display: flex;
  align-items: center;
  gap: 8px;
  transition: background-color 0.2s ease;
}

.ms-dropdown__option:hover {
  background-color: #f8f9fa;
}

.ms-dropdown__option--selected {
  background-color: #e7f3ff;
  color: #007bff;
}

.ms-dropdown__checkbox {
  margin-right: 8px;
}

.ms-dropdown__check {
  color: #007bff;
  margin-right: 8px;
}

.ms-dropdown__option-text {
  flex: 1;
}

.ms-dropdown__empty {
  padding: 16px;
  text-align: center;
  color: #6c757d;
}

.dropdown-enter-active,
.dropdown-leave-active {
  transition: all 0.3s ease;
}

.dropdown-enter-from,
.dropdown-leave-to {
  opacity: 0;
  transform: translateY(-10px);
}
</style>
