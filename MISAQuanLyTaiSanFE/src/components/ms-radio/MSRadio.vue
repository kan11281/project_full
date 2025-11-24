<template>
  <label :class="['ms-radio', { 'ms-radio--disabled': disabled }]">
    <input
      type="radio"
      :checked="isChecked"
      :disabled="disabled"
      :name="name"
      :value="value"
      class="ms-radio__input"
      @change="handleChange"
    />
    <span class="ms-radio__circle"></span>
    <span v-if="$slots.default || label" class="ms-radio__label">
      <slot>{{ label }}</slot>
    </span>
  </label>
</template>

<script setup>
import { computed } from 'vue'

//#region Props
/**
 * Mô tả các Props của component MSRadio
 * createdby: NXBac - 19.11.2025
 */
const props = defineProps({
  modelValue: {
    type: [String, Number, Boolean],
    default: null,
  },
  value: {
    type: [String, Number, Boolean],
    required: true,
  },
  label: {
    type: String,
    default: '',
  },
  name: {
    type: String,
    default: '',
  },
  disabled: {
    type: Boolean,
    default: false,
  },
})
//#endregion

//#region Emits
/**
 * Định nghĩa các Emits của component MSRadio
 * createdby: NXBac - 19.11.2025
 */
const emit = defineEmits(['update:modelValue', 'change'])
//#endregion

//#region Computed
/**
 * Computed kiểm tra radio button có được chọn không
 * createdby: NXBac - 19.11.2025
 */
const isChecked = computed(() => {
  return props.modelValue === props.value
})
//#endregion

//#region Methods
/**
 * Hàm xử lý thay đổi giá trị của radio button
 * @param {Event} event - Đối tượng sự kiện change
 * createdby: NXBac - 19.11.2025
 */
const handleChange = (event) => {
  if (event.target.checked) {
    emit('update:modelValue', props.value)
    emit('change', props.value)
  }
}
//#endregion
</script>

<style scoped>
.ms-radio {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
}

.ms-radio__input {
  display: none;
}

.ms-radio__circle {
  width: 18px;
  height: 18px;
  border: 2px solid #bbbbbb;
  border-radius: 50%;
  position: relative;
  transition: all 0.3s ease;
}

.ms-radio:hover:not(.ms-radio--disabled) .ms-radio__circle {
  border-color: #007bff;
}

.ms-radio__input:checked + .ms-radio__circle {
  border-color: #019160;
}

.ms-radio__input:checked + .ms-radio__circle:after {
  content: '';
  position: absolute;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  width: 8px;
  height: 8px;
  border-radius: 50%;
  background-color: #019160;
}

.ms-radio--disabled {
  cursor: not-allowed;
  opacity: 0.6;
}

.ms-radio--disabled .ms-radio__circle {
  border-color: #e5e5e5;
}

.ms-radio__label {
  font-size: 13px;
  color: #212529;
}
</style>
