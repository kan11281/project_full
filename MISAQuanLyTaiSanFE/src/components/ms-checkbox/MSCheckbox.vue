<template>
  <label :class="['ms-checkbox', { 'ms-checkbox--disabled': disabled }]">
    <input
      type="checkbox"
      :checked="isChecked"
      :disabled="disabled"
      :indeterminate="indeterminate"
      class="ms-checkbox__input"
      @change="handleChange"
    />
    <span class="ms-checkbox__square"></span>
    <span v-if="$slots.default || label" class="ms-checkbox__label">
      <slot>{{ label }}</slot>
    </span>
  </label>
</template>

<script setup>
import { computed } from 'vue'

//#region Props
/**
 * Mô tả các Props của component MSCHeckBox
 * createdby: NXBac - 19.11.2025
 */
const props = defineProps({
  modelValue: {
    type: [Boolean, Array],
    default: false,
  },
  value: {
    type: [String, Number, Boolean],
    default: null,
  },
  label: {
    type: String,
    default: '',
  },
  disabled: {
    type: Boolean,
    default: false,
  },
  indeterminate: {
    type: Boolean,
    default: false,
  },
})
//#endregion

//#region Emits
/**
 * Định nghĩa các Emits của component MSCHeckBox
 * createdby: NXBac - 19.11.2025
 */
const emit = defineEmits(['update:modelValue', 'change'])
//#endregion

//#region Computed
/**
 * Computed kiểm tra trạng thái của checkbox
 * createdby: NXBac - 19.11.2025
 */
const isChecked = computed(() => {
  if (Array.isArray(props.modelValue)) {
    return props.modelValue.includes(props.value)
  }
  return !!props.modelValue
})
//#endregion

//#region Methods
/**
 * Hàm xử lý thay đổi giá trị của checkbox
 * @param {Event} event - Đối tượng sự kiện change
 * createdby: NXBac - 19.11.2025
 */
const handleChange = (event) => {
  if (Array.isArray(props.modelValue)) {
    const newValue = [...props.modelValue]
    if (event.target.checked) {
      if (!newValue.includes(props.value)) {
        newValue.push(props.value)
      }
    } else {
      const index = newValue.indexOf(props.value)
      if (index > -1) {
        newValue.splice(index, 1)
      }
    }
    emit('update:modelValue', newValue)
    emit('change', newValue)
  } else {
    emit('update:modelValue', event.target.checked)
    emit('change', event.target.checked)
  }
}
//#endregion
</script>

<style scoped>
.ms-checkbox {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
}

.ms-checkbox__input {
  display: none;
}

.ms-checkbox__square {
  width: 18px;
  height: 18px;
  border: 2px solid #bbbbbb;
  border-radius: 2px;
  position: relative;
  transition: all 0.3s ease;
  display: flex;
  align-items: center;
  justify-content: center;
}

.ms-checkbox:hover:not(.ms-checkbox--disabled) .ms-checkbox__square {
  border-color: #007bff;
}

.ms-checkbox__input:checked + .ms-checkbox__square {
  background-color: #019160;
  border-color: #019160;
}

.ms-checkbox__input:checked + .ms-checkbox__square:after {
  content: '✓';
  color: white;
  font-size: 12px;
  font-weight: bold;
}

.ms-checkbox__input:indeterminate + .ms-checkbox__square {
  background-color: #019160;
  border-color: #019160;
}

.ms-checkbox__input:indeterminate + .ms-checkbox__square:after {
  content: '-';
  color: white;
  font-size: 14px;
  font-weight: bold;
}

.ms-checkbox--disabled {
  cursor: not-allowed;
  opacity: 0.6;
}

.ms-checkbox--disabled .ms-checkbox__square {
  border-color: #e5e5e5;
  background-color: #f5f5f5;
}

.ms-checkbox__label {
  font-size: 13px;
  color: #212529;
}
</style>
